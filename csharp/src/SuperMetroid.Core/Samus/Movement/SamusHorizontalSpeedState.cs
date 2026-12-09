using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// Samus's horizontal speeds, each to a fraction of a pixel.
/// </summary>
/// <remarks>
/// Every property is one value of Samus's state, and every operation below gives the speeds the game gives them. Room/enemy
/// collision consumes
/// the resulting displacement later; it is not guessed here.
/// </remarks>
public sealed partial class SamusHorizontalSpeedState
{
    /// <summary>Samus's base horizontal speed, whole and fraction.</summary>
    public UnsignedSixteenSixteen BaseSpeed { get; set; }

    /// <summary>The run-button/speed-booster addition to horizontal speed.</summary>
    public UnsignedSixteenSixteen ExtraRunSpeed { get; set; }

    /// <summary>
    /// Whether Samus has running momentum. Once dash begins, releasing Dash or leaving
    /// <see cref="SamusMovementType.Running"/> movement retains the accumulated extra component until a specific cancel
    /// (standing, turning, collision, etc.) clears it.
    /// </summary>
    public bool HasRunningMomentum { get; set; }

    /// <summary>
    /// Speed Booster progress: the boost stage and the countdown of runs that advances it. Stages zero through four are
    /// reached by running; No-Speed-Booster Dash keeps it zero. A run counted off an empty countdown takes the boost down
    /// a stage (<c>TryAdvanceSpeedBoosterAnimationStage</c>, <see cref="BoostRestartAfterEcho"/>).
    /// </summary>
    public SamusSpeedBoostCounter SpeedBoostCounter { get; set; }

    /// <summary>
    /// Whether the boost is at its full stage: Speed Booster blocks, boost contact damage, the echoes, the full-boost
    /// shade and lava cancellation test it.
    /// </summary>
    public bool IsActivelySpeedBoosting => SpeedBoostCounter.IsAtFullStage;

    /// <summary>
    /// The Speed Booster's and the Screw Attack's glow (#2387, #2447). The two share where it stands: each goes on from where
    /// the other left it (<c>AnimationPlayback&lt;TSegment&gt;.GoingOnIn</c>), so a Speed Booster glow following a Screw
    /// Attack spin starts at the spin's shade, or rests on its own brightest when the spin stood past its four, and a spin
    /// following a boosted run starts where the run's glow stood. A change of suit goes on alike. Starting or cancelling
    /// the boost's momentum, and the first frames of a spin, start it again. The player counts the Speed Booster's hold of
    /// its shown shade: the first boosted running frame moves it on, then each shade holds for its own beat; a Screw
    /// Attack spin moves the shared place on and leaves the hold where it stood.
    /// </summary>
    internal AnimationPlayer<SamusGlowSegment, PictureShade, NoAnimationCue> FullBodyGlow { get; } =
        SamusGlowPlay.Starting(FullBodyGlowStart);

    /// <summary>The glow the shared place starts in, before its first shade.</summary>
    private static SamusGlowSegment FullBodyGlowStart => SamusGlowSegment.In(SamusGlow.ScrewAttack, SamusSuit.Power);

    /// <summary>
    /// Which attack Samus's body is when an enemy touches her; her run's fourth boost stage makes it the Speed Booster's. It
    /// is her state from one movement phase to the next: each movement phase begins with none and its movers leave the
    /// attack they make, which the next update's enemies and her terrain, hazards and shots read.
    /// </summary>
    public SamusBodyAttack BodyAttack { get; set; }

    /// <summary>
    /// Whether cancelling a speed boost asked for the suit's shade back at once. Movement cancels the boost and the
    /// colour step, later in the same frame, shows the suit.
    /// </summary>
    internal SuitShadeAtColourStep SuitShade { get; } = new();

    /// <summary>
    /// What the speed echoes are doing. Ordinary active Speed Booster captures alternate between the first and second
    /// echoes; cancellation sends them departing while the two stored bodies travel back toward Samus.
    /// </summary>
    internal SpeedEchoPhase SpeedEchoPhase { get; set; }

    /// <summary>Whether the echoes are departing toward Samus, which only cancellation starts.</summary>
    public bool SpeedEchoesDeparting => SpeedEchoPhase == SpeedEchoPhase.Departing;

    /// <summary>The Speed Booster's two echoes, one per <see cref="SpeedEcho"/> (#2557).</summary>
    public IReadOnlyDictionary<SpeedEcho, SamusSpeedEcho> SpeedEchoes { get; } = new Dictionary<SpeedEcho, SamusSpeedEcho>
    {
        [SpeedEcho.First] = new(),
        [SpeedEcho.Second] = new(),
    };

    /// <summary>
    /// How slowed Samus is (#2286), 0 through <see cref="LargestSlowdownLevel"/>: total speed is halved this many times,
    /// capped at <c>SamusHorizontalSpeedDefinitions.LargestSpeedHalvings</c>, and the game's same level is her dry-ground animation delay. Each Draygon goop stuck to
    /// Samus adds one, one past the largest is refused, and the Baby Metroid's drain stores its own level, so the setter rejects any other value.
    /// </summary>
    public int SlowdownLevel
    {
        get;
        set => field = Ensure.BetweenInclusive(0, LargestSlowdownLevel, value);
    }

    /// <summary>The largest slowdown level: five Draygon goops stuck to Samus, the most the goop's attach step allows.</summary>
    public const int LargestSlowdownLevel = 5;

    /// <summary>
    /// Acceleration mode: accelerating speeds up, while turning and decelerating both slow her down.
    /// </summary>
    public SamusAccelerationMode AccelerationMode { get; set; }

    /// <summary>
    /// Defers restoring Samus's normal suit colours until just before this update's suit colourings run.
    /// The game's pose initialization performs this when leaving a Screw Attack spin family.
    /// </summary>
    public void ShowSuitShadeAtColourStep() => SuitShade.Show();

    /// <summary>
    /// Removes both echoes, stops their departure and points the next capture at the first echo: a shinespark's
    /// directional launch, its crash's start and its crash's end do this, and so does a room load.
    /// </summary>
    public void ClearSpeedEchoes()
    {
        SpeedEchoPhase = SpeedEchoPhase.CapturingFirst;
        foreach (SamusSpeedEcho echo in SpeedEchoes.Values)
            echo.Clear();
    }

    /// <summary>
    /// Cancels the speed boost, including the transition
    /// from alternating captured positions into the echoes' departure.
    /// </summary>
    /// <param name="facing">
    /// Current pose facing. The game treats exactly <see cref="SamusFacingDirection.Left"/> as facing left;
    /// every other facing uses the right-facing echo velocity.
    /// </param>
    public void CancelRunningMomentum(SamusFacingDirection facing)
    {
        if (HasRunningMomentum)
        {
            HasRunningMomentum = false;
            SpeedBoostCounter = SamusSpeedBoostCounter.NotBuilding;
            SamusGlowPlay.Restart(FullBodyGlow, FullBodyGlowStart);
            SuitShade.Show();
        }

        // Every movement can send the echoes departing, whether or not she has running momentum; later updates while
        // the echoes depart do not reset their velocities or restart the two bodies.
        if (!SpeedEchoesDeparting)
        {
            SpeedEchoPhase = SpeedEchoPhase.Departing;
            int speed = SamusMovementDefinitions.SpeedEchoDepartureSpeed.Toward(
                facing == SamusFacingDirection.Left ? HorizontalDirection.Left : HorizontalDirection.Right);
            foreach (SamusSpeedEcho echo in SpeedEchoes.Values)
                echo.DepartureSpeed = speed;
        }
    }
}

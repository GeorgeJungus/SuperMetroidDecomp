using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.Core.Samus.Abilities;

/// <summary>
/// State for stored Speed Booster shine and the shinespark that moves Samus (<c>SamusMovementOwner.Shinespark</c>).
/// </summary>
/// <remarks>
/// Its timers count whole updates and its movement keeps fractions of a pixel; the stored shine and the spark show
/// Samus's full-body cycle shades. Block collision uses the shared step; solid enemies stop a sideways spark through it,
/// and an upward spark tests them before its block move.
/// </remarks>
public sealed partial class SamusShinesparkState
{
    /// <summary>The update's audio requests the spark's sounds join as they are made: Samus's (#2057).</summary>
    internal GameplaySoundRequests AudioRequests { get; }

    /// <summary>
    /// The upward spark's acceleration in pixels per frame per frame: <see cref="ShinesparkDefinitions.WindupInitialVerticalAcceleration"/> when windup begins, raised by Samus's
    /// vertical acceleration on every update of a vertical or diagonal spark, and cleared when the crash finishes. A suit pickup
    /// during a suspended windup replaces it with the light beam's progress.
    /// </summary>
    private readonly SuitPickupSparkCarryover<SamusSuitPickupStage> _acceleration;

    /// <summary>The special suit colouring holding Samus's suit, which the stored shine and the shinespark take.</summary>
    private readonly SamusSpecialColouring _colouring;

    /// <summary>The special colouring timer: <see cref="ShinesparkDefinitions.StoredShineFrames"/> stored, <see cref="ShinesparkDefinitions.WindupShadeFrames"/> in windup, and <see cref="ShinesparkDefinitions.SparkShadeFrames"/> during active motion.</summary>
    public UpdateCountdown ShineTimer { get; private set; } = UpdateCountdown.Ended();

    /// <summary>
    /// Where the shine's glow stands (#2387): the stored shine's shades or the shinespark's, one each colouring
    /// update and over again, in the suit Samus shows. Every suit's glow runs its shades alike, so a change of suit goes on
    /// from where the glow stood; each start of the shine or the spark starts it again.
    /// </summary>
    internal AnimationPlayback<SamusGlowSegment> ShineGlow { get; set; } = ShineGlowStart;

    /// <summary>The shine's glow before its first shade.</summary>
    private static AnimationPlayback<SamusGlowSegment> ShineGlowStart => SamusGlowPlay.Before(SamusGlowSegment.In(SamusGlow.StoredShine, SamusSuit.Power));

    /// <summary>
    /// The updates the windup still waits for a direction: <see cref="ShinesparkDefinitions.WindupFrames"/> when it
    /// starts, launching her upward on the update it runs out.
    /// </summary>
    internal UpdateCountdown WindupCountdown { get; set; } = UpdateCountdown.Ended();

    /// <summary>The shinespark's phase: a stored shine, or the windup, flight or crash that moves Samus.</summary>
    public ShinesparkPhase Phase { get; internal set; }

    /// <summary>
    /// A crouch at the full boost stage stores a shinespark.
    /// </summary>
    public bool TryStoreFromSpeedBooster(SamusSpeedBoostCounter speedBoostCounter)
    {
        if (!speedBoostCounter.IsAtFullStage)
            return false;

        ShineTimer = UpdateCountdown.For(ShinesparkDefinitions.StoredShineFrames);
        _colouring.Take(SamusSpecialColouringKind.SpeedBoosterShine);
        ShineGlow = ShineGlowStart;
        Phase = ShinesparkPhase.Stored;
        return true;
    }

    /// <summary>
    /// Starts the shinespark windup from a live stored shine (<see cref="SamusInputSnapshot.HoldsShine"/>), whose pose
    /// handling then changes her to the windup's pose (<see cref="WindupPose"/>).
    /// </summary>
    /// <param name="samus">Samus, whose pose handling chose a normal jump that begins a shinespark from a stored shine.</param>
    internal void BeginWindup(SamusState samus) => InitializeWindup(Ensure.NotNull(samus));

    /// <summary>
    /// The windup's pose for a jump facing <paramref name="facing"/>: <see cref="SamusPoseId.ShinesparkWindupRightPose"/>
    /// facing right and <see cref="SamusPoseId.ShinesparkWindupLeftPose"/> otherwise.
    /// </summary>
    /// <param name="facing">The way the chosen jump faces.</param>
    internal static SamusPoseId WindupPose(SamusFacingDirection facing) =>
        facing == SamusFacingDirection.Right ? SamusPoseId.ShinesparkWindupRightPose : SamusPoseId.ShinesparkWindupLeftPose;

    /// <summary>The two shinespark demos start the windup without a stored shine.</summary>
    internal void BeginDemoLaunch(SamusState samus, ShinesparkLaunch launch)
    {
        InitializeWindup(samus);
        BeginDirectionalLaunch(samus, launch);
    }

    /// <summary>Cancels beam charge and installs the spark windup, shade and boost state.</summary>
    private void InitializeWindup(SamusState samus)
    {
        // The windup checks the charge counter before clearing it. A charge that has
        // reached the draw-time sound threshold first queues the charge-cancellation sound; shorter
        // charges are still torn down without a sound call.
        BeamChargeLevel cancelledCharge = samus.BeamCharge.Level;
        if (cancelledCharge.IsCharging)
        {
            samus.BeamCharge.ClearChargeAndFlare();
            if (cancelledCharge.HasCharged(BeamChargeDefinitions.ChargeSoundStartCounter))
                AudioRequests.QueueSound(SamusSoundStop.Any, SoundRequestPriority.High);
        }

        // The windup takes over Samus's movement and suit colouring. Flash's live
        // colouring timer can admit this launch even after its movement was interrupted.
        SamusMovementHandOver.ToShinespark(samus);
        samus.CrystalFlash.RelinquishSuitColouring();
        // A Reserve-Mode X-Ray cone effect survives, but directional spark setup replaces
        // X-ray's suit colouring with the shinespark's.
        samus.Xray.RelinquishSuitColouring();

        // The windup sets these whatever they held. The speed boost stays at its full stage through the windup
        // even though her base speed is zero and her extra speed becomes exactly the windup's run speed.
        samus.Kinematics.VerticalVelocity = SamusVerticalVelocity.Rising(UnsignedSixteenSixteen.Zero);
        samus.Knockback = SuperMetroid.Core.Samus.Movement.SamusKnockback.None;
        samus.HorizontalSpeed.SpeedBoostCounter = SamusSpeedBoostCounter.AtFullStage;
        samus.HorizontalSpeed.ExtraRunSpeed = ShinesparkDefinitions.WindupRunSpeed;
        samus.HorizontalSpeed.BaseSpeed = default;
        samus.BombJump = null;

        _acceleration.StartSpark(ShinesparkDefinitions.WindupInitialVerticalAcceleration);
        WindupCountdown = UpdateCountdown.For(ShinesparkDefinitions.WindupFrames);
        ShineTimer = UpdateCountdown.For(ShinesparkDefinitions.WindupShadeFrames);
        _colouring.Take(SamusSpecialColouringKind.Shinesparking);
        ShineGlow = ShineGlowStart;
        Phase = ShinesparkPhase.Windup;
        samus.HurtFlash.Clear();
    }

    /// <summary>Starts <paramref name="launch"/>'s horizontal, vertical or diagonal spark, taking its pose at once.</summary>
    public void BeginDirectionalLaunch(SamusState samus, ShinesparkLaunch launch)
    {
        Ensure.NotNull(launch);
        BeginLaunchAwaitingPose(samus, launch);
        ApplyDirectionalLaunchPose(samus, launch.Pose);
    }

    /// <summary>
    /// Starts <paramref name="launch"/>'s spark, leaving its pose for the frame's pose update
    /// (<see cref="ApplyDirectionalLaunchPose"/>).
    /// </summary>
    private void BeginLaunchAwaitingPose(SamusState samus, ShinesparkLaunch launch)
    {
        Ensure.NotNull(samus);
        // The launch takes Samus's movement from whoever holds it. A windup whose hold
        // her pose's movement took back (a knockback ending in a windup pose) keeps its
        // pose and the windup's speeds, and a direction still launches from it.
        Phase = launch.Phase;

        samus.InputSnapshot.ShinesparkPoseInputLocked = true;
        samus.InputSnapshot.AutoJump.Reinstate();
        samus.HorizontalSpeed.ClearSpeedEchoes();
        AudioRequests.QueueSound(RoomSound.Shinespark, SoundRequestPriority.High);
    }

    /// <summary>Commits the interrupted launch pose after the current frame's animation.</summary>
    internal static void ApplyDirectionalLaunchPose(SamusState samus, SamusPoseId pose)
    {
        samus.ChangePose(pose);
        SamusPoseMetadata.RefreshCollisionRadii(samus);
    }
}

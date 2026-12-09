namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// What only the late fight keeps (the brain's fall, the beam's sound, the health colours, the corpse and the Baby's
/// arrival), over the encounter whose body, brain, phase, neck and flags every late-fight phase reads and writes in place
/// (#2209): the encounter is their one owner, so nothing is copied in before a step or published after it.
/// </summary>
internal sealed partial class MotherBrainLateFightState
{
    /// <summary>The encounter the late fight runs: her body, her brain and the state they share.</summary>
    internal MotherBrainEnemyState Encounter { get; }

    /// <summary>
    /// The stage the late fight runs her body in (#2208), which names the type of the phase it runs on its next AI turn;
    /// setting a stage's phase enters that stage. The fight begins with her rainbow beam.
    /// </summary>
    public MotherBrainLateFightStage Stage { get; private set; }

    /// <summary>The phase of the <see cref="MotherBrainLateFightStage.Dying"/> stage the late fight runs; setting it enters that stage.</summary>
    /// <exception cref="InvalidOperationException">The late fight is in another stage.</exception>
    public MotherBrainDeathPhase DeathPhase
    {
        get => Stage == MotherBrainLateFightStage.Dying ? field : throw NotIn(MotherBrainLateFightStage.Dying);
        internal set
        {
            field = value;
            Stage = MotherBrainLateFightStage.Dying;
        }
    }

    /// <summary>The failure of reading a stage's phase while the late fight is in another.</summary>
    private InvalidOperationException NotIn(MotherBrainLateFightStage stage) =>
        new($"Mother Brain's late fight is in its {Stage} stage, not {stage}.");

    /// <summary>Where her brain lies in the room.</summary>
    internal Position16<RoomPixels> BrainPosition => Encounter.Head.Position.Whole;

    /// <summary>Moves her brain to <paramref name="position"/>, keeping the fractions of a pixel it holds.</summary>
    internal void MoveBrainTo(Position16<RoomPixels> position) =>
        Encounter.Head.Position = Encounter.Head.Position.WithWhole(position);

    /// <summary>
    /// The speed her severed brain falls at once she has realized her decapitation (#1890, #2016): none as it starts to
    /// fall, gaining <see cref="MotherBrainDeathDefinitions.BrainFallAcceleration"/> an update.
    /// </summary>
    public SignedEightEight BrainFallSpeed { get; internal set; }

    /// <summary>
    /// Whether Mother Brain's whole body shows her health band's colours. Revival enables it only after
    /// the walk up to the Baby (<c>MotherBrainLateFightDefinitions.BabyWalkUpX</c>) has really completed, and disabling her brain's effects as she dies ends it.
    /// </summary>
    public bool HealthColoursEnabled { get; internal set; }

    /// <summary>Restarts her brain on <paramref name="segment"/>, with its timer; unlike an ordinary enemy animation it keeps no loop count.</summary>
    internal void SetHeadAnimation(MotherBrainHeadSegment segment) =>
        MotherBrainEncounterAccess.SetMotherBrainBrainAnimation(Encounter, segment);

    /// <summary>Walks her body forwards toward <paramref name="targetX"/> at <paramref name="speed"/> (<see cref="MotherBrainWalks.Forwards"/>).</summary>
    /// <returns>Whether she has reached the walk's target or the arena's front limit.</returns>
    internal bool RequestWalkForward(int targetX, MotherBrainWalkSpeed speed) =>
        MotherBrainWalks.Forwards(Encounter, targetX, speed);

    /// <summary>Walks her body backwards toward <paramref name="targetX"/> at <paramref name="speed"/> (<see cref="MotherBrainWalks.Backwards"/>).</summary>
    /// <returns>Whether she has reached the walk's target or the arena's back limit.</returns>
    internal bool RequestWalkBackward(int targetX, MotherBrainWalkSpeed speed) =>
        MotherBrainWalks.Backwards(Encounter, targetX, speed);
}

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// Samus's Speed Booster progress (#1470): the boost stage, zero through <see cref="FullStage"/>, and the countdown of
/// runs, one per run the running animation completes, to the next stage. How a run counted off an empty countdown takes
/// the boost down a stage is <see cref="BoostRestartAfterEcho"/>'s.
/// </summary>
public readonly partial record struct SamusSpeedBoostCounter
{
    /// <summary>The full boost stage: active boosting for blocks, contact and the echo, and enough to store a shinespark.</summary>
    internal const int FullStage = 4;

    /// <summary>The authored boost stages, zero through <see cref="FullStage"/>.</summary>
    public const int AuthoredStages = FullStage + 1;

    /// <summary>
    /// Holds <paramref name="stage"/>, zero through <see cref="FullStage"/>, and <paramref name="countdown"/>, zero through
    /// <see cref="BoostRestartAfterEcho.CountdownAfterBorrow"/>.
    /// </summary>
    public SamusSpeedBoostCounter(int stage, int countdown)
    {
        Stage = Ensure.BetweenInclusive(0, FullStage, stage);
        Countdown = Ensure.BetweenInclusive(0, BoostRestartAfterEcho.CountdownAfterBorrow, countdown);
    }

    /// <summary>The full boost stage with no cadence left, as a shinespark windup publishes it.</summary>
    public static SamusSpeedBoostCounter AtFullStage => new(FullStage, 0);

    /// <summary>No boost building: the counter a run starts from, and the one every boost cancellation leaves.</summary>
    public static SamusSpeedBoostCounter NotBuilding => default;

    /// <summary>The boost stage, zero through <see cref="FullStage"/>.</summary>
    public int Stage { get; }

    /// <summary>Runs the running animation completes before the next stage.</summary>
    internal int Countdown { get; }

    /// <summary>Whether the boost is at its full stage.</summary>
    public bool IsAtFullStage => Stage == FullStage;
}

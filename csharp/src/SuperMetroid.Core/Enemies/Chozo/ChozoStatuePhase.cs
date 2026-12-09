namespace SuperMetroid.Core.Enemies.Chozo;

/// <summary>
/// Where a Chozo statue stands in its wait for Samus at its hand (#2476). Its idle animation's first beat starts the wait,
/// Samus's arrival at the hand advances it, and the statue's next update starts its activation. Lower Norfair's hand admits
/// Samus once she has Space Jump, the Wrecked Ship's once Phantoon is defeated, so an admitted hand always wakes its statue.
/// </summary>
/// <remarks>
/// The five phases are the only ones (#2554), and each names its successor for the hand's trigger and for the start of the
/// wait: the hand's trigger is never undone, and the wait's start makes the statue wait for its hand whatever it did before.
/// </remarks>
public abstract partial class ChozoStatuePhase
{
    /// <summary>Placed, before its idle animation's first beat starts its wait.</summary>
    public static ChozoStatuePhase Placed { get; } = new PlacedPhase();

    /// <summary>Placed, with Samus already at its hand: its idle animation's first beat moves it on to <c>HandTriggered</c>.</summary>
    private static ChozoStatuePhase HandTriggeredBeforeWaiting { get; } = new TriggeredBeforeWaitingPhase();

    /// <summary>
    /// The phase once Samus triggers the hand: a statue not yet woken records the trigger, waiting or not; a woken one
    /// keeps on with its wake.
    /// </summary>
    internal abstract ChozoStatuePhase AfterHandTriggered { get; }

    /// <summary>The placed statue.</summary>
    private sealed partial class PlacedPhase : ChozoStatuePhase
    {
        /// <inheritdoc/>
        internal override ChozoStatuePhase AfterHandTriggered => HandTriggeredBeforeWaiting;
    }

    /// <summary>The placed statue whose hand Samus has already triggered.</summary>
    private sealed partial class TriggeredBeforeWaitingPhase : ChozoStatuePhase
    {
        /// <inheritdoc/>
        internal override ChozoStatuePhase AfterHandTriggered => this;
    }
}

namespace SuperMetroid.Core.Areas.Tourian;

/// <summary>
/// The Tourian statue room's shared animation state (#1549), which it alone changes through named steps (#2545): which
/// boss statues are still animating, where the releases stand (<see cref="TourianStatueReleasePhase"/>) and whether the
/// entrance statue has finished sinking. The statue animations' cues, the descent and the entrance statue's base
/// decoration take the steps; how far the statue has sunk is the descent's own (<c>ITourianStatueRoom.StatueOffset</c>,
/// #2033). The statue room holds it (<c>ITourianStatueRoom.Animation</c>, #2486).
/// </summary>
/// <remarks>
/// The sinking's end is a latch of its own beside the releases: the base decoration marks it once the statues rest, and a
/// room entered after the descent has unlocked Tourian marks it on every update while its releases never begin.
/// </remarks>
public sealed partial class TourianStatueAnimation
{
    /// <summary>The statues running their idle or release animation.</summary>
    private readonly HashSet<TourianStatue> animating = [];

    /// <summary>Where the releases stand: none, one playing, or all four released with or without the last still playing.</summary>
    public TourianStatueReleasePhase Release { get; private set; }

    /// <summary>
    /// Whether one statue is playing its release; the others keep idling until it finishes, so releases play one at a
    /// time.
    /// </summary>
    public bool ReleaseInProgress =>
        Release is TourianStatueReleasePhase.OneReleasing or TourianStatueReleasePhase.AllReleasedWhileLastReleases;

    /// <summary>Whether the descent has latched that all four grey-statue events exist, before it waits for the last release.</summary>
    public bool AllReleased =>
        Release is TourianStatueReleasePhase.AllReleasedWhileLastReleases or TourianStatueReleasePhase.AllReleased;

    /// <summary><paramref name="statue"/> starts running its idle or release animation.</summary>
    internal void MarkAnimating(TourianStatue statue) => _ = animating.Add(statue);

    /// <summary><paramref name="statue"/> stops running its animation.</summary>
    internal void StopAnimating(TourianStatue statue) => _ = animating.Remove(statue);

    /// <summary>A statue claims the room's one release, which the others wait their turn behind.</summary>
    internal void ClaimRelease() => Release = AllReleased
        ? TourianStatueReleasePhase.AllReleasedWhileLastReleases
        : TourianStatueReleasePhase.OneReleasing;

    /// <summary><paramref name="statue"/> finishes its release and stops animating.</summary>
    internal void FinishRelease(TourianStatue statue)
    {
        Release = AllReleased ? TourianStatueReleasePhase.AllReleased : TourianStatueReleasePhase.NoneReleasing;
        StopAnimating(statue);
    }
}

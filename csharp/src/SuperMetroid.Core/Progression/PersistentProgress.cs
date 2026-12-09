namespace SuperMetroid.Core.Progression;

/// <summary>
/// The progress a save keeps (#1475): the story events that have happened, how many Zebetites have been destroyed, each
/// area's defeated bosses, the item locations collected, the doors opened for good, the
/// save stations and elevators used, the area maps acquired and each area's explored map cells. Each set is keyed by its
/// own identity, and the Zebetite count is a count (#1527). Lifetime: the
/// session's <see cref="SharedGameState"/> owns the live progress; every save slot and save snapshot owns a detached copy.
/// </summary>
public sealed partial class PersistentProgress
{
    /// <summary>Each area's defeated bosses.</summary>
    private readonly Dictionary<AreaId, DefeatedBosses> _defeatedBosses = AreaIds.All.ToDictionary(area => area, _ => DefeatedBosses.None);

    /// <summary>Whether each area's map has been acquired.</summary>
    private readonly Dictionary<AreaId, bool> _acquiredMaps = AreaIds.All.ToDictionary(area => area, _ => false);

    /// <summary>Every story event; a save lists them in its own written-out order (<see cref="StoryEventKeys.SavedOrder"/>).</summary>
    private static readonly StoryEvent[] StoryEvents = [.. Ensure.EveryMemberOnce(StoryEventKeys.SavedOrder)];

    /// <summary>The story events that have happened.</summary>
    public ProgressSet<StoryEvent> Events { get; } = new(StoryEvents);

    /// <summary>Whether <paramref name="storyEvent"/> has happened.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="storyEvent"/> is not a defined story event.</exception>
    public bool HasEvent(StoryEvent storyEvent) => Events.Contains(storyEvent);

    /// <summary>Records that <paramref name="storyEvent"/> has happened.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="storyEvent"/> is not a defined story event.</exception>
    public void SetEvent(StoryEvent storyEvent) => Events.Add(storyEvent);

    /// <summary>The bosses defeated in <paramref name="area"/>.</summary>
    public DefeatedBosses BossesDefeatedIn(AreaId area) => _defeatedBosses[area];

    /// <summary>Records whether <paramref name="area"/>'s map has been acquired.</summary>
    /// <param name="area">The area.</param>
    /// <param name="acquired">Whether its map has been acquired.</param>
    public void SetAreaMap(AreaId area, bool acquired) => _acquiredMaps[area] = acquired;
}

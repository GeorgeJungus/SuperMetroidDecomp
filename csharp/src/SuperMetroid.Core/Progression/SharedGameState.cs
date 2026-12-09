namespace SuperMetroid.Core.Progression;

/// <summary>
/// The game state every part of a session shares: the persistent progress a save slot carries
/// (<see cref="PersistentProgress"/>), the saved startup route, the session's shared random-number
/// generator and the earthquake rumble's power-on delay.
/// Lifetime: the session.
/// </summary>
public sealed partial class SharedGameState
{
    /// <summary>The session's persistent progress: events, bosses, items, doors, stations, maps and exploration.</summary>
    public PersistentProgress Progress { get; } = new();

    /// <summary>Whether any of <paramref name="bosses"/> is defeated in <paramref name="area"/>.</summary>
    public bool HasDefeatedAnyOf(AreaId area, DefeatedBosses bosses) =>
        (Progress.BossesDefeatedIn(area) & bosses) != DefeatedBosses.None;

    /// <summary>Marks <paramref name="storyEvent"/> as having happened.</summary>
    public void SetEvent(StoryEvent storyEvent) => Progress.SetEvent(storyEvent);

    /// <summary>Whether <paramref name="storyEvent"/> has happened.</summary>
    public bool HasEvent(StoryEvent storyEvent) => Progress.HasEvent(storyEvent);

    /// <summary>Marks <paramref name="area"/>'s map as acquired.</summary>
    public void SetAreaMapAcquired(AreaId area) => Progress.SetAreaMap(area, acquired: true);
}

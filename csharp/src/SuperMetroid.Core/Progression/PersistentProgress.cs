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

    /// <summary>The bosses defeated in <paramref name="area"/>.</summary>
    public DefeatedBosses BossesDefeatedIn(AreaId area) => _defeatedBosses[area];
}

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// The history of a place an enemy has been spawned in (#2558): who holds it now, or that its last occupant left it, and
/// the population entry its latest occupant was spawned from. The place keeps this one history from its first spawn for
/// the rest of its room, as the game keeps a place's spawn entry until the place is populated again, so a death
/// explosion's respawn cue rebuilds whatever entry the place keeps when the cue runs (#1542), double deaths included.
/// </summary>
public sealed partial class PopulatedEnemyPlace : EnemyPlaceHistory
{
    /// <summary>The place whose history this is.</summary>
    public RoomEnemyPlace Place { get; }
}

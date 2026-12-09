namespace SuperMetroid.Core.Enemies;

/// <summary>
/// The enemy holding a room enemy place (#2558): its identity, the population entry it was spawned from and the history
/// of the place it was spawned in, which creates it. A place holds its occupant from the binding that installs it until
/// the occupant leaves; a place that holds no enemy holds no occupant, so no identity and no population entry stands for
/// an empty place. Only an occupant is killed, so a kill always names the enemy it acts on.
/// </summary>
public sealed partial class RoomEnemyOccupant
{
    /// <summary>The history of the place the occupant was spawned in, which keeps it as the place's latest occupant.</summary>
    public PopulatedEnemyPlace History { get; }

    /// <summary>The place the occupant was spawned in.</summary>
    public RoomEnemyPlace Place => History.Place;
}

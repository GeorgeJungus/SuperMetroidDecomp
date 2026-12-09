using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Rooms.Doors;

/// <summary>
/// The room's doors as room objects: the coloured caps' setup, the blue cap a shot opens, the record of a door opened for
/// good, and the closing behind Samus after a door transition.
/// </summary>
internal sealed partial class DoorObjects
{
    /// <summary>
    /// The setup that makes a room object's block passable: a solid block stays solid and any other block becomes air. Only
    /// its collision kind changes, so it keeps its picture and what it shows (#2502). The room object keeps its place.
    /// </summary>
    internal static void SetupPassableBlock(RoomLevelData level, RoomObjectPlace place) => level.Deactivate(place.Block);
}

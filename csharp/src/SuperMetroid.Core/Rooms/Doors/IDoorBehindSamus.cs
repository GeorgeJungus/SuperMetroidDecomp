using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Rooms.Doors;

/// <summary>
/// A room object standing in a door, which Samus's arrival through that door asks to stay open or close behind her
/// (#1554, #2091, #2493): a coloured or grey cap, a blue cap a shot opened or another door turned into, an eye door's body,
/// or the gate Mother Brain's escape room shuts. Its owner places it as a door (<c>RoomObjectPlace.BecomeDoor&lt;TDoor&gt;</c>),
/// and the door transition's search for the first door at the door's block, in the room's update order, reads only such
/// objects (<c>DoorObjects.SpawnDoorClosingObject</c>).
/// </summary>
/// <remarks>
/// The search asks <c>StaysOpenBehindSamus</c> first and asks only a door that does not stay open to close: the
/// door it finds starts the closing of its own kind. Only the doors above close; an eye door's eye and bottom, the blue
/// cap and escape gate a door's closing places, and every object that is no door have no closing, so none of those stands
/// in a door.
/// </remarks>
internal interface IDoorBehindSamus
{
}

using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Enemies.Chozo;

/// <summary>
/// The Lower Norfair Chozo statue's hand (#1554). On its first update it checks whether the statue has already lowered
/// the acid: if so it lowers the acid to its resting height, draws the cleared hand and leaves the room on its second
/// update; otherwise, from its second update on, it waits until the Power Bomb block at the hand's trigger block has
/// broken open, makes that block the hand's special block and leaves the room on that update.
/// </summary>
/// <param name="statue">The room's Chozo statue objects, which hold the acid and the lowered-acid event.</param>
internal sealed partial class LowerNorfairChozoHandObject(ChozoStatueObjects statue) : RoomObjectBehaviour
{
}

using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Backgrounds;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// The picture each block and collectible picture a room's planes use shows at one moment (#1392, #1431, #1466, #1764): the
/// block for the values its appearance inputs take, and the collectible's own picture (#1538), as its part behind the actors
/// passing in front of the room's back tiles and its part in front of them (#1634). Immutable; the room resolves a new table
/// when a picture it shows or an input it reads changes.
/// </summary>
public sealed partial class RoomBlockPictureTable
{
}

using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Backgrounds;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// Resolves the picture each block and collectible picture a room's planes use shows (#1392, #1431, #1466, #1764): a
/// block, by its index among the tileset's installed blocks (#2100), for the values the appearance inputs the sheet records
/// it depends on take now, and a collectible's own picture (#1538); a cell that shows nothing needs no picture. A block is
/// resolved again only when one of its inputs changes, so a frame whose inputs stand still reuses its table.
/// </summary>
/// <param name="sheet">The room tileset's block sheet.</param>
public sealed partial class RoomBlockPictureResolver(RoomBlockSheet sheet)
{
}

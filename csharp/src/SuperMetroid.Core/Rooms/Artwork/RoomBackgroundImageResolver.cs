using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Backgrounds;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// Resolves what a room's background image shows (#1392, #1466): the image, and for each block-sized cell whose appearance
/// inputs no longer all show the room's load, that cell's picture in the block sheet for their values now.
/// </summary>
/// <param name="image">The background's image.</param>
/// <param name="sheet">The room tileset's block sheet, which holds the cells' pictures.</param>
public sealed partial class RoomBackgroundImageResolver(RoomBackgroundImage image, RoomBlockSheet sheet)
{
}

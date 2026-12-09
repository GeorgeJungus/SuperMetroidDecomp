using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.Core.Rooms.Artwork;

/// <summary>
/// The installed pre-coloured room artwork (#1392, #1466): the block sheet of each tileset a room can load with the
/// appearance inputs its blocks depend on, the image of each library background a room state loads, the sheets of the
/// pictures encounters write over the rooms' layers, the sheets of the effect overlay's pictures (each room effect's liquid
/// or atmosphere), the sheets of the HUD's pictures (#1731), each tileset's message boxes, and the turning floor of each
/// tileset whose rooms show one (#1467, #1649).
/// </summary>
public sealed partial class InstalledRoomArtwork
{
    /// <summary>The sheets by tileset.</summary>
    public IReadOnlyDictionary<TilesetDefinition, RoomBlockSheet> Sheets { get; }

    /// <summary>The block sheet of <paramref name="tileset"/>.</summary>
    /// <exception cref="InvalidDataException">No sheet is installed for the tileset.</exception>
    public RoomBlockSheet Get(TilesetDefinition tileset) =>
        Sheets.TryGetValue(tileset, out RoomBlockSheet? sheet) ? sheet : throw new InvalidDataException($"No block sheet is installed for {tileset}.");
}

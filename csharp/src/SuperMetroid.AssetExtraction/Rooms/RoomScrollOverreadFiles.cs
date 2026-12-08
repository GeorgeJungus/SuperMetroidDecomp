using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Extracts what each explicit room scroll layout's load writes over the kept scroll cells past the room's screens,
/// decoded from the player's cartridge (#2356), and loads it as the <see cref="ScrollCellsPastRoomScreens{TCell}"/> service.
/// </summary>
/// <remarks>
/// The original loader copies every kept cell from the layout's table, so the cells past a room's screens are the table's
/// bytes after them, and past a table that holds only the room's screens the data stored after it. Each byte reads as the
/// camera reads a cell: zero closed, one open with the camera aligned to the screen's top, and any other value open.
/// </remarks>
public static partial class RoomScrollOverreadFiles
{

    /// <summary>Each explicit layout's cells past its screens, read from the cartridge's scroll tables.</summary>
    internal static Dictionary<string, IReadOnlyList<RoomScrollState>> Cells(ISnesAddressSpace bus)
    {
        IImportCartridgeSource cartridge = bus;
        var cells = new Dictionary<string, IReadOnlyList<RoomScrollState>>();
        foreach (RoomScrollDefinition.ExplicitLayout layout in RoomScrollDefinitions.Explicit)
        {
            int table = Ensure.Listed(RoomScrollTableSourceDefinitions.Tables, layout);
            var past = new RoomScrollState[RoomScrollGrid.KeptCellCount - layout.Cells.Count];
            for (int cell = 0; cell < past.Length; cell++)
                past[cell] = CellOf(cartridge.ReadCartridgeByte(table + layout.Cells.Count + cell));
            cells.Add(layout.Name, past);
        }
        return cells;
    }

    /// <summary>The state the camera reads a stored scroll byte as.</summary>
    private static RoomScrollState CellOf(byte stored) => stored switch
    {
        0 => RoomScrollState.Closed,
        1 => RoomScrollState.OpenAlignedToTop,
        _ => RoomScrollState.Open,
    };
}

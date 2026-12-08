using SuperMetroid.Core;
using System.Buffers.Binary;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Exports compressed library-background tilemaps as editable ordered tile references.</summary>
public static partial class RoomBackgroundTilemapExtractor
{
    /// <summary>Converts one or two native 32x32 tilemap pages without interpreting their room geometry.</summary>
    internal static RoomBackgroundTilemapDocument Document(ReadOnlySpan<byte> native)
    {
        int pageCount = RoomBackgroundTilemapFormat.ValidatePageCount(native.Length);
        var pages = new RoomBackgroundTilemapPage[pageCount];
        for (int page = 0; page < pageCount; page++)
        {
            var cells = new RoomBackgroundTilemapCell[RoomBackgroundTilemapFormat.CellsPerPage];
            for (int cell = 0; cell < cells.Length; cell++)
            {
                int offset = (page * cells.Length + cell) * sizeof(ushort);
                cells[cell] = RoomBackgroundTilemapCell.Of(BinaryPrimitives.ReadUInt16LittleEndian(native[offset..]));
            }
            pages[page] = new RoomBackgroundTilemapPage { Cells = cells };
        }
        return new RoomBackgroundTilemapDocument
        {
            Version = RoomBackgroundTilemapFormat.Version,
            Pages = pages,
        };
    }

    /// <summary>The tilemap's document, as the installation files it.</summary>
    public static byte[] Encode(ReadOnlySpan<byte> native)
    {
        using var json = new MemoryStream();
        RoomBackgroundTilemapAtlas.Write(json, Document(native));
        return json.ToArray();
    }

    /// <summary>The tilemap, decoded in memory.</summary>
    internal static RoomBackgroundTilemapAtlas Decode(ReadOnlySpan<byte> native) =>
        RoomBackgroundTilemapAtlas.Compile(Document(native), native.Length);
}

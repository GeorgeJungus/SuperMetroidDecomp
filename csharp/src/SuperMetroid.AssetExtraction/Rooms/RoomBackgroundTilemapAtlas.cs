using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Editable room background tile placements, preserving each 32x32 page's cell order.</summary>
public sealed partial class RoomBackgroundTilemapAtlas
{
    /// <summary>The placed tiles in page order, row-major inside each 32-by-32 page.</summary>
    private readonly BackgroundTile[] tiles;
    /// <summary>Retains a validated one- or two-page tilemap independent of JSON arrays.</summary>
    internal RoomBackgroundTilemapAtlas(BackgroundTile[] tiles) => this.tiles = tiles;

    /// <summary>The placed tiles in page order, row-major inside each 32-by-32 page.</summary>
    public ReadOnlyMemory<BackgroundTile> Tiles => tiles;

    /// <summary>Checks <paramref name="document"/> and compiles what it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static RoomBackgroundTilemapAtlas Compile(RoomBackgroundTilemapDocument document, int expectedByteCount)
    {
        int pageCount = RoomBackgroundTilemapFormat.ValidatePageCount(expectedByteCount);
        if (document.Version != RoomBackgroundTilemapFormat.Version ||
            document.Pages is null || document.Pages.Length != pageCount)
            throw new InvalidDataException(
                $"Room background tilemap requires version {RoomBackgroundTilemapFormat.Version} " +
                $"and {pageCount} ordered 32x32 pages.");

        var tiles = new BackgroundTile[expectedByteCount / sizeof(ushort)];
        for (int page = 0; page < pageCount; page++)
        {
            RoomBackgroundTilemapCell[]? cells = document.Pages[page]?.Cells;
            if (cells is null || cells.Length != RoomBackgroundTilemapFormat.CellsPerPage)
                throw new InvalidDataException(
                    $"Room background page {page} must contain exactly " +
                    $"{RoomBackgroundTilemapFormat.CellsPerPage} ordered cells.");
            for (int cell = 0; cell < cells.Length; cell++)
            {
                tiles[page * RoomBackgroundTilemapFormat.CellsPerPage + cell] = cells[cell].Placement($"Room background page {page} cell {cell}");
            }
        }
        return new RoomBackgroundTilemapAtlas(tiles);
    }

    /// <summary>Accepts casing variations but rejects unknown or duplicate tilemap properties.</summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };
}

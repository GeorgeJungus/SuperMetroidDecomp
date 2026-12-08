using SuperMetroid.AssetExtraction.Artwork;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.AssetExtraction.Rooms;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Writes one of Kraid's cartridge head frames as its editable head-tilemap document.</summary>
internal static partial class KraidHeadTilemapFiles
{
    /// <summary>Converts one native head frame to indented camel-case UTF-8 JSON.</summary>
    /// <param name="tilemap">Exactly 704 bytes containing 352 little-endian cartridge tilemap entries in 32-column row-major order.</param>
    /// <returns>A new JSON byte array expressing character coordinates, palette, priority, and horizontal/vertical flips for every cell.</returns>
    /// <exception cref="InvalidDataException">The source length is incorrect.</exception>
    internal static KraidHeadTilemapDocument Document(ReadOnlySpan<byte> tilemap)
    {
        if (tilemap.Length != KraidWorkingMapDefinitions.HeadImageCells * sizeof(ushort))
            throw new InvalidDataException("Kraid head tilemap source has wrong length.");
        BackgroundTile[] tiles = BackgroundTileWords.ToTiles(tilemap);
        return new KraidHeadTilemapDocument
        {
            Version = KraidHeadTilemapFormat.Version,
            Width = KraidHeadTilemapFormat.Width,
            Height = KraidHeadTilemapFormat.Height,
            Cells = [.. tiles.Select(tile => RoomBackgroundTilemapCell.Of(tile))],
        };
    }

    /// <summary>The head's document, as the installation files it.</summary>
    internal static byte[] Encode(ReadOnlySpan<byte> tilemap) =>
        JsonSerializer.SerializeToUtf8Bytes(Document(tilemap), global::SuperMetroid.AssetExtraction.AssetExtractionJson.Info<global::SuperMetroid.AssetExtraction.Bosses.KraidHeadTilemapDocument>(JsonOptions));

    /// <summary>The head's tilemap, decoded in memory.</summary>
    internal static KraidHeadTilemapAtlas Decode(ReadOnlySpan<byte> tilemap) => KraidHeadTilemapAtlas.Compile(Document(tilemap));

    /// <summary>The head-tilemap document's camel-case, indented schema settings.</summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };
}

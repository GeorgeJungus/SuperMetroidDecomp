using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Tooling;
using System.Buffers.Binary;
using System.Text;
using System.Text.Json.Nodes;
using SuperMetroid.Core.Hardware;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.AssetExtraction.Rooms;
namespace SuperMetroid.Verification.Rooms;
using SuperMetroid.Verification.Harness;

/// <summary>Builds tilemap words, cells and mutated JSON documents for the checks that author them.</summary>
internal static class TilemapJsonContractsVerification
{
    /// <summary>Builds deterministic native tilemap words covering tile, palette, priority, and flip bits.</summary>
    internal static byte[] TilemapContractWords(int count)
    {
        var bytes = new byte[count * sizeof(ushort)];
        for (int word = 0; word < count; word++)
            BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(word * 2), unchecked((ushort)(word * 197 + 23)));
        return bytes;
    }

    /// <summary>Decodes a native BG word into the editable room tilemap cell fields.</summary>
    internal static RoomBackgroundTilemapCell TilemapContractCell(ushort word)
    {
        var fields = new SnesBgTilemapWord(word);
        return new()
        {
            TileColumn = fields.CharacterIndex % RoomBackgroundTilemapFormat.TileColumns,
            TileRow = fields.CharacterIndex / RoomBackgroundTilemapFormat.TileColumns,
            Palette = fields.PaletteIndex, Priority = fields.HasPriority,
            FlipX = fields.FlipHorizontally, FlipY = fields.FlipVertically,
        };
    }

    /// <summary>Applies one JSON mutation to a parsed tilemap document.</summary>
    internal static string TilemapContractMutate(string json, Action<JsonObject> mutate)
    {
        var root = (JsonObject)RequiredJson.Parse(json);
        mutate(root);
        return root.ToJsonString();
    }
}

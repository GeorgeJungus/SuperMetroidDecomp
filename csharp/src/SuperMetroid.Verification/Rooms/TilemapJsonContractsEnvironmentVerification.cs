using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.Core.Assets;
using SuperMetroid.Tooling;
using System.Buffers.Binary;
using System.Text;
using System.Text.Json.Nodes;
using static SuperMetroid.Verification.Rooms.TilemapJsonContractsVerification;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

namespace SuperMetroid.Verification.Rooms;

/// <summary>
/// Exercises the environmental, intro, and room-metatile JSON compilers with constructed
/// documents to verify their shared version, shape, and word-order contracts.
/// </summary>
internal static class TilemapJsonContractsEnvironmentVerification
{
    /// <summary>
    /// The source audit identified five related tilemap loaders that bypassed the
    /// shared JSON contract. These constructed documents exercise their real
    /// compilers, not gameplay or a search for cartridge accesses.
    /// </summary>
    internal static void VerifyEnvironmentalTilemapJsonContracts()
    {
        var accepted = new List<string>();
        int rejected = 0;
        var fxWords = RoomFxLayer3TilemapFormat.Types.ToDictionary(type => type,
            _ => TilemapContractWords(RoomFxLayer3TilemapFormat.CellsPerPage));
        var fx = new RoomFxLayer3TilemapDocument { Version = RoomFxLayer3TilemapFormat.Version,
            Pages = fxWords.ToDictionary(pair => pair.Key.ToString(), pair => Enumerable.Range(0, pair.Value.Length / 2)
                .Select(index => TilemapContractCell(BinaryPrimitives.ReadUInt16LittleEndian(pair.Value.AsSpan(index * 2)))).ToArray()) };
        using var fxEncoded = new MemoryStream();
        RoomFxLayer3Pages.Write(fxEncoded, fx);
        string fxJson = Encoding.UTF8.GetString(fxEncoded.ToArray());
        void LoadFx(string text)
        {
            RoomFxLayer3Pages catalog = RoomFxLayer3Pages.Load(TilemapContractStream(text));
            foreach (var pair in fxWords) AssertTrue(catalog.ResolveBytes(pair.Key).AsSpan().SequenceEqual(pair.Value),
                "all six BG3 effect pages retain every compiled word");
        }
        LoadFx(fxJson); LoadFx(TilemapContractHistoricalCasing(fxJson));
        foreach (string corrupt in TilemapContractCorruptions(fxJson, root => (JsonObject)root.Required("pages").Required("Lava").Required(0))
            .Concat(new[] { fxJson.Replace("\"Lava\":", "\"Lava\":[],\"Lava\":", StringComparison.Ordinal),
                TilemapContractMutate(fxJson, root => root.Required("pages")["Rain"] = new JsonArray()) }))
            Reject("room FX BG3", corrupt, text => RoomFxLayer3Pages.Load(TilemapContractStream(text)));


        var overlayWords = CeresEscapeOverlayPages.All.ToDictionary(page => page.Name,
            page => Enumerable.Range(0, page.WordCount).Select(index => unchecked((ushort)(index * 197 + 23))).ToArray());
        string overlayJson = Encoding.UTF8.GetString(CeresEscapeOverlays.Write(new()
            { Version = CeresWarningGlyphDefinitions.Version, Pages = overlayWords.ToDictionary(page => page.Key, page => BackgroundTileWordBytes.Tiles(page.Value)) }));
        var overlay = CeresEscapeOverlays.Load(TilemapContractStream(overlayJson));
        foreach (var page in CeresEscapeOverlayPages.All)
        {
            AssertTrue(overlay.TryResolve(page, out var actual), "every Ceres warning page resolves");
            for (int index = 0; index < page.WordCount; index++) AssertEqual(overlayWords[page.Name][index],
                actual.Span[index].PackedWord, "warning words retain exact order");
        }
        foreach (string corrupt in new[] { "{\"version\":1," + overlayJson[1..],
            TilemapContractMutate(overlayJson, root => root["duration"] = 7),
            overlayJson.Replace("\"emergency\":", "\"emergency\":[],\"emergency\":", StringComparison.Ordinal),
            TilemapContractMutate(overlayJson, root => root.Required("pages").AsObject().Remove("emergency")),
            TilemapContractMutate(overlayJson, root => root.Required("pages")["japanese_self_destruct"] = new JsonArray()) })
            Reject("Ceres warning", corrupt, text => CeresEscapeOverlays.Load(TilemapContractStream(text)));

        AssertEqual(0, accepted.Count, "tilemap loaders must reject ambiguous/unknown content:\n" + string.Join('\n', accepted));
        Console.WriteLine($"PASS environmental/intro/metatile JSON contracts: five compilers, {rejected} invalid documents, " +
            "exact all-word roundtrips and historical casing where supported.");

        void Reject(string name, string corrupt, Action<string> load)
        {
            try { load(corrupt); }
            catch (InvalidDataException) { rejected++; return; }
            accepted.Add(name + ": " + corrupt[..Math.Min(110, corrupt.Length)]);
        }
    }
}

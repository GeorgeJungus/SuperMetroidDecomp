using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Import-only conversion of the four bounded enemy color animations.</summary>
public static partial class EnemyAuxiliaryColorFiles
{
    /// <summary>Imports the face-block glow, drained sidehopper, and Golden Torizo body and belly palette rows.</summary>
    /// <param name="source">Cartridge-import-capable address space supplying the four native color tables.</param>
    /// <returns>New UTF-8 JSON bytes containing the fixed row dimensions with red, green, and blue channels masked to 0..31.</returns>
    /// <remarks>Reads each family's native row stride, including the sidehopper's fifteen supplied colors per sixteen-word row. Runtime AI retains frame selection and cadence.</remarks>
    internal static EnemyAuxiliaryColorDocument Document(ISnesAddressSpace source)
    {
        var palettes = new Dictionary<EnemyAuxiliaryPalette, PaletteRgb5[][]>();
        IImportCartridgeSource cartridge = source;
        foreach (EnemyAuxiliaryPaletteDefinition definition in EnemyAuxiliaryColorDefinitions.All)
        {
            EnemyAuxiliaryPaletteSource stored = EnemySourceDefinitions.AuxiliaryPalettes[definition.Id];
            var rows = new PaletteRgb5[definition.FrameCount][];
            for (int frame = 0; frame < rows.Length; frame++)
            {
                rows[frame] = new PaletteRgb5[definition.ColorCount];
                for (int color = 0; color < rows[frame].Length; color++)
                {
                    int word = RomDataReader.ReadWordFixedBank(cartridge, stored.FirstRow.Value +
                        (frame * stored.RowStrideColors + color) * sizeof(ushort));
                    rows[frame][color] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(word));
                }
            }
            palettes.Add(definition.Id, rows);
        }
        return new EnemyAuxiliaryColorDocument
        {
            Version = EnemyAuxiliaryColorFormat.Version, Palettes = palettes,
        };
    }

    /// <summary>The colours, decoded in memory.</summary>
    internal static EnemyAuxiliaryColorCatalog Decode(ISnesAddressSpace cartridge) => Compile(Document(cartridge));

    /// <summary>Checks <paramref name="document"/> and compiles what it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static EnemyAuxiliaryColorCatalog Compile(EnemyAuxiliaryColorDocument document)
    {
        if (document.Version != EnemyAuxiliaryColorFormat.Version || document.Palettes is null ||
            document.Palettes.Count != EnemyAuxiliaryColorDefinitions.All.Length)
            throw new InvalidDataException("Enemy auxiliary colors require version one and all four named palettes.");
        var result = new Dictionary<EnemyAuxiliaryPalette, InstalledColourRows>();
        foreach (EnemyAuxiliaryPaletteDefinition definition in EnemyAuxiliaryColorDefinitions.All)
        {
            if (!document.Palettes.TryGetValue(definition.Id, out PaletteRgb5[][]? rows) ||
                rows is null || rows.Length != definition.FrameCount)
                throw new InvalidDataException($"Palette {definition.Id} requires {definition.FrameCount} frames.");
            var compiled = new RgbColor[rows.Length][];
            for (int frame = 0; frame < rows.Length; frame++)
            {
                PaletteRgb5[]? row = rows[frame];
                if (row is null || row.Length != definition.ColorCount)
                    throw new InvalidDataException($"Palette {definition.Id} frame {frame} requires {definition.ColorCount} colors.");
                compiled[frame] = new RgbColor[row.Length];
                for (int color = 0; color < row.Length; color++)
                {
                    PaletteRgb5? rgb = row[color];
                    if (rgb is null || (uint)rgb.Red > 31 || (uint)rgb.Green > 31 || (uint)rgb.Blue > 31)
                        throw new InvalidDataException($"Palette {definition.Id} frame {frame} color {color} requires RGB5 channels 0..31.");
                    compiled[frame][color] = rgb.ToRgbColor();
                }
            }
            result.Add(definition.Id, new InstalledColourRows(compiled, definition.FrameCount, definition.ColorCount, $"Palette {definition.Id}"));
        }
        return new EnemyAuxiliaryColorCatalog(result);
    }

    /// <summary>Rejects case-insensitive duplicate JSON keys before deserialization can discard an earlier color edit.</summary>
    private static void RejectDuplicates(JsonElement value) =>
        JsonAssetDocument.RejectDuplicateProperties(value, StringComparer.OrdinalIgnoreCase,
            name => new InvalidDataException($"Duplicate auxiliary palette property {name}."));

    /// <summary>Uses strict camel-case JSON with named palette identities and no unmapped properties.</summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
        Converters = { new EnemyAuxiliaryPaletteJsonConverter() },
    };
}

using SuperMetroid.Core;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Kraid.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Kraid;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Reads and writes the installed Kraid colour document.</summary>
public static partial class KraidColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles what it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static KraidColorCatalog Compile(KraidColorDocument document)
    {
        if (document.Version != KraidColorFormat.Version)
            throw new InvalidDataException("Kraid colors require the supported version.");
        return new(new Dictionary<KraidPaletteSource, RgbColor[]>
        {
            [KraidPaletteSource.RoomBackdrop] = Compile(document.RoomBackdrop, KraidPaletteSource.RoomBackdrop),
            [KraidPaletteSource.InitialTarget] = Compile(document.InitialTarget, KraidPaletteSource.InitialTarget),
            [KraidPaletteSource.Health] = Compile(document.Health, KraidPaletteSource.Health),
            [KraidPaletteSource.Secondary] = Compile(document.Secondary, KraidPaletteSource.Secondary),
            [KraidPaletteSource.DeathArm] = Compile(document.DeathArm, KraidPaletteSource.DeathArm),
        });
    }

    /// <summary>Validates one source's native length and RGB5 channels before packing its colors.</summary>
    private static RgbColor[] Compile(PaletteRgb5[]? source, KraidPaletteSource kind)
    {
        int expected = KraidPalettes.ColorCount(kind);
        if (source is null || source.Length != expected)
            throw new InvalidDataException($"Kraid {kind} requires {expected} colors.");
        var result = new RgbColor[expected];
        for (int index = 0; index < expected; index++)
        {
            PaletteRgb5? rgb = source[index];
            if (rgb is null || (uint)rgb.Red > 31 || (uint)rgb.Green > 31 ||
                (uint)rgb.Blue > 31)
                throw new InvalidDataException(
                    $"Kraid {kind} color {index} requires RGB5 channels 0..31.");
            result[index] = rgb.ToRgbColor();
        }
        return result;
    }

    /// <summary>Writes indented camel-case JSON while accepting case-insensitive property names and rejecting unknown fields.</summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };
}

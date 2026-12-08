using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.AssetExtraction.Bosses.Phantoon.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Reads and writes the installed Phantoon colour document.</summary>
public static partial class PhantoonColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static PhantoonColorCatalog Compile(PhantoonColorDocument document)
    {
        if (document.Version != PhantoonColorFormat.Version)
            throw new InvalidDataException("Phantoon colors require the supported version.");
        if (document.HealthBands is null ||
            document.HealthBands.Count != PhantoonColorDefinitions.HealthBandCount)
            throw new InvalidDataException("Phantoon colors require eight health palettes.");
        if (document.PowerOn is null || document.PowerOn.Count != PhantoonColorFormat.PoweredPartKeys.Count)
            throw new InvalidDataException("Phantoon colors require the colours of every part the power-on fades.");
        return new(
            PhantoonHealthBandDefinitions.HighestFirst.ToDictionary(band => band, band =>
                Compile(document.HealthBands.TryGetValue(band.Key, out PaletteRgb5[]? colours) ? colours : null,
                    PhantoonColorFormat.HealthBandColorCount, $"{band} health palette")),
            Compile(document.FadeOut, PhantoonColorFormat.FadeOutCount, "fade-out"),
            PhantoonColorFormat.PoweredPartKeys.ToDictionary(part => part.Key, part =>
                Compile(document.PowerOn.TryGetValue(part.Value, out PaletteRgb5[]? colours) ? colours : null,
                    PhantoonColorFormat.PoweredPartColourCount, $"power-on {part.Value}")));
    }

    /// <summary>Checks a palette row's length and five-bit channels before converting it to hardware color words.</summary>
    private static RgbColor[] Compile(PaletteRgb5[]? source, int count, string name) =>
        Rgb5Rows.Compile(source, count, $"Phantoon {name}");
}

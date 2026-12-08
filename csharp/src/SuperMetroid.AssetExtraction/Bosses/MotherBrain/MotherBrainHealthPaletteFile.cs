using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Reads and writes the installed Mother Brain health palette document.</summary>
public static partial class MotherBrainHealthPaletteFile
{
    /// <summary>Supported schema version: 2 keys each health band's body and rear-leg colours by the band (#2565).</summary>
    public const int Version = 2;

    /// <summary>Reads the installed RGB5 health-state artwork, keeping every colour as installed.</summary>
    /// <param name="document">The document.</param>
    /// <returns>Compiled body and rear-leg palette state independent of the source document's mutable arrays.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
    /// <exception cref="InvalidDataException">The JSON is malformed, null, has duplicate properties, uses an unsupported version, or lacks four fifteen-color rows in each palette with RGB5 channels from zero through 31.</exception>
    internal static MotherBrainHealthPalettePresentation Compile(MotherBrainHealthPaletteDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != Version)
            throw new InvalidDataException("Unsupported Mother Brain health palette version.");
        IReadOnlyList<MotherBrainHealthBand> bands = MotherBrainHealthBandDefinitions.HighestFirst;
        if (document.HealthBands is not { } installed || installed.Count != bands.Count)
            throw new InvalidDataException($"Mother Brain health palette requires {bands.Count} damage states, each keyed by its band.");
        Dictionary<MotherBrainHealthBand, MotherBrainBodyColoursDocument> byBand = bands.ToDictionary(band => band, band =>
            installed.TryGetValue(band.Key, out MotherBrainBodyColoursDocument? colours) && colours is not null
                ? colours
                : throw new InvalidDataException($"Mother Brain health palette holds no colours for her {band} band."));
        return new MotherBrainHealthPalettePresentation(
            Rows(byBand.ToDictionary(entry => entry.Key, entry => Rgb5Rows.Compile(entry.Value.Body, MotherBrainRainbowPaletteGeometry.ColorCount,
                $"Mother Brain {entry.Key} body")), "body"),
            Rows(byBand.ToDictionary(entry => entry.Key, entry => Rgb5Rows.Compile(entry.Value.BackLegs, MotherBrainRainbowPaletteGeometry.ColorCount,
                $"Mother Brain {entry.Key} rear legs")), "rear legs"));

        InstalledKeyedColourRows<MotherBrainHealthBand> Rows(Dictionary<MotherBrainHealthBand, RgbColor[]> colours, string name) =>
            new(colours, bands, MotherBrainRainbowPaletteGeometry.ColorCount, $"Mother Brain {name}");
    }
}

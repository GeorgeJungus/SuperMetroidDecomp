using System.Text.Json;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Assets;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley;

/// <summary>Reads and writes the installed Ceres Ridley Mode 7 colour document.</summary>
public static partial class CeresRidleyMode7ColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static CeresRidleyFloorColorCatalog Compile(CeresRidleyMode7ColorDocument document)
    {
        FixedGridShape zoomShape = new(CeresRidleyShadeDefinitions.GetawayZoomStepCount,
            CeresRidleyColorFormat.GetawayZoomColorCount);
        if (document.Version != CeresRidleyFloorColorFormat.Version ||
            !zoomShape.HasRows(document.ZoomRows))
            throw new InvalidDataException("Ceres Ridley Mode-7 colors require version one and nine zoom rows.");
        var rows = new RgbColor[CeresRidleyShadeDefinitions.GetawayZoomStepCount][];
        for (int row = 0; row < rows.Length; row++)
        {
            PaletteRgb5[]? colors = document.ZoomRows[row];
            if (!zoomShape.HasColumns(colors))
                throw new InvalidDataException($"Ceres Ridley zoom row {row} requires fifteen colors.");
            rows[row] = new RgbColor[colors.Length];
            for (int color = 0; color < colors.Length; color++)
            {
                PaletteRgb5? rgb = colors[color];
                if (rgb is null || (uint)rgb.Red > 31 || (uint)rgb.Green > 31 ||
                    (uint)rgb.Blue > 31)
                    throw new InvalidDataException($"Ceres Ridley zoom row {row} color {color} requires RGB5 channels 0..31.");
                rows[row][color] = rgb.ToRgbColor();
            }
        }
        return new(rows);
    }
}

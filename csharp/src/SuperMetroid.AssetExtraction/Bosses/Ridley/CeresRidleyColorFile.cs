using System.Text.Json;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley;

/// <summary>Reads and writes the installed Ceres Ridley colour document.</summary>
public static partial class CeresRidleyColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static CeresRidleyColorCatalog Compile(CeresRidleyColorDocument document)
    {
        if (document.Version != CeresRidleyColorFormat.Version)
            throw new InvalidDataException("Ceres Ridley colors require the supported version.");
        RgbColor[][] bodyFade = CompileRows(document.BodyFade, RidleyShadeDefinitions.BodyFadeShadeCount,
            CeresRidleyColorFormat.BodyFadeColorCount, "body fade");
        RgbColor[] start = Compile(document.Start, CeresRidleyColorFormat.StartColorCount, "start");
        RgbColor[][] eyeFade = CompileRows(document.EyeFade, CeresRidleyColorFormat.EyeFadeShadeCount,
            CeresRidleyColorFormat.EyeFadeColorCount, "eye fade");
        Dictionary<SuperMetroid.Core.Bosses.Ridley.RidleyHealthShade, RgbColor[]> health = Rgb5Rows.CompileKeyed(document.Health,
            SuperMetroid.Core.Bosses.Ridley.RidleyHealthShadeDefinitions.LeastHurtFirst, band => band.Key,
            CeresRidleyColorFormat.HealthColorCount, "Ceres Ridley health");
        RgbColor[][] alarm = CompileRows(document.Alarm, CeresRidleyColorFormat.AlarmStepCount,
            CeresRidleyColorFormat.AlarmColorCount, "alarm");
        var retreat = new CeresRidleyRetreatColours
        {
            Background = Compile(document.RetreatBg, CeresRidleyColorFormat.RetreatBgColorCount, "retreat BG"),
            Shared = Compile(document.RetreatShared, CeresRidleyColorFormat.RetreatSharedColorCount, "retreat shared"),
        };
        CeresBabyShadeColours baby = CompileShades(document.BabyShades);
        return new CeresRidleyColorCatalog(start, eyeFade, bodyFade, health, alarm, retreat, baby);
    }

    /// <summary>Requires the palette family's exact row count and validates every row with its expected color width.</summary>
    private static RgbColor[][] CompileRows(PaletteRgb5[][]? rows, int count,
        int colorsPerRow, string name)
    {
        if (rows is null || rows.Length != count)
            throw new InvalidDataException($"Ceres Ridley {name} requires {count} rows.");
        var compiled = new RgbColor[count][];
        for (int row = 0; row < count; row++)
            compiled[row] = Compile(rows[row], colorsPerRow, $"{name} row {row}");
        return compiled;
    }

    /// <summary>Validates each Baby shade's fifteen colours.</summary>
    private static CeresBabyShadeColours CompileShades(CeresBabyShadeColorsDocument shades) => new()
    {
        Resting = CompileShade(shades, CeresBabyShade.Resting),
        HorizontalSquish = CompileShade(shades, CeresBabyShade.HorizontalSquish),
        Round = CompileShade(shades, CeresBabyShade.Round),
        VerticalSquish = CompileShade(shades, CeresBabyShade.VerticalSquish),
    };

    /// <summary>Validates one Baby shade's fifteen colours.</summary>
    private static RgbColor[] CompileShade(CeresBabyShadeColorsDocument shades, CeresBabyShade shade) =>
        Compile(shades.Of(shade), CeresRidleyColorFormat.BabyColorCount, $"Baby {shade}");

    /// <summary>Converts an exact-width RGB5 row to BGR555 after rejecting missing colors and channels outside five-bit range.</summary>
    private static RgbColor[] Compile(PaletteRgb5[]? colors, int count, string name) =>
        Rgb5Rows.Compile(colors, count, $"Ceres Ridley {name}");
}

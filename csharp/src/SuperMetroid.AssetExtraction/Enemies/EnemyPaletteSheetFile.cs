using System.Text.Json;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Reads and writes an enemy's colour document, import data only the import pre-colours the enemy's sheet from (#1637).</summary>
public static partial class EnemyPaletteSheetFile
{
    /// <summary>The colours of the cartridge's enemy palette the import decodes: a complete four-bit OBJ palette, colour zero included.</summary>
    public const int ColorCount = 16;

    /// <summary>Checks <paramref name="document"/> and compiles what it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static EnemyPaletteSheet Compile(EnemyPaletteSheetDocument document)
    {
        if (document.Version != 1 || document.Colors is null || document.Colors.Length != EnemyPaletteSheetFile.ColorCount)
            throw new InvalidDataException("Enemy palette requires version 1 and exactly sixteen RGB5 colors.");
        var compiled = new RgbColor[EnemyPaletteSheetFile.ColorCount];
        for (int i = 0; i < EnemyPaletteSheetFile.ColorCount; i++)
        {
            PaletteRgb5? color = document.Colors[i];
            if (color is null || (uint)color.Red > 31 || (uint)color.Green > 31 ||
                (uint)color.Blue > 31)
                throw new InvalidDataException($"Enemy palette color {i} requires RGB channels in 0..31.");
            compiled[i] = color.ToRgbColor();
        }
        return new EnemyPaletteSheet(compiled);
    }

    /// <summary>Requires case-insensitive known property names and writes indented camel-case JSON.</summary>
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };
}

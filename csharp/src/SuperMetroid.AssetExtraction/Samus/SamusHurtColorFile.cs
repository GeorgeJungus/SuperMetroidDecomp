using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed Samus hurt colour document.</summary>
public static partial class SamusHurtColorFile
{
    /// <summary>Supported schema version, requiring both complete sixteen-color RGB5 arrays.</summary>
    public const int Version = 1;

    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static InstalledSamusHurtColors Compile(SamusHurtColorDocument document)
    {
        if (document.Version != Version)
            throw new InvalidDataException("Samus hurt colors require the supported version.");
        return new InstalledSamusHurtColors(Compile(document.Hurt, "hurt"), Compile(document.Intro, "intro"));
    }

    /// <summary>Checks one complete sixteen-color RGB5 document array and converts it to packed colors.</summary>
    private static RgbColor[] Compile(PaletteRgb5[]? source, string name)
    {
        if (source is null || source.Length != SamusHurtColorFormat.ColorsPerPalette)
            throw new InvalidDataException($"Samus {name} palette requires sixteen RGB5 colors.");
        var colors = new RgbColor[source.Length];
        for (int index = 0; index < colors.Length; index++)
        {
            PaletteRgb5? color = source[index];
            if (color is null || (uint)color.Red > 31 ||
                (uint)color.Green > 31 || (uint)color.Blue > 31)
                throw new InvalidDataException($"Samus {name} color {index} requires RGB components from zero through 31.");
            colors[index] = color.ToRgbColor();
        }
        return colors;
    }
}

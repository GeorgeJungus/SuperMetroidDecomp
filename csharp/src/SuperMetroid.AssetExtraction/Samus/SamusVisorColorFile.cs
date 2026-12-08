using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed Samus visor colour document.</summary>
public static partial class SamusVisorColorFile
{
    /// <summary>Supported schema revision, one, requiring exactly the six authored visor words.</summary>
    public const int Version = 1;

    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static InstalledSamusVisorColors Compile(SamusVisorColorDocument document)
    {
        if (document.Version != Version || document.Widening is null || document.Cycle is null ||
            document.Widening.Length + document.Cycle.Length != SamusVisorColorFormat.ColorCount || document.Widening.Length != document.Cycle.Length)
            throw new InvalidDataException("Samus visor colors require the supported version, three widening and three cycle RGB5 colors.");

        PaletteRgb5[] colours = document.InReaderOrder();
        var compiled = new RgbColor[colours.Length];
        for (int index = 0; index < colours.Length; index++)
        {
            PaletteRgb5? color = colours[index];
            if (color is null || (uint)color.Red > 31 ||
                (uint)color.Green > 31 || (uint)color.Blue > 31)
                throw new InvalidDataException($"Samus visor color {index} requires RGB components from zero through 31.");
            compiled[index] = color.ToRgbColor();
        }
        return new(compiled);
    }
}

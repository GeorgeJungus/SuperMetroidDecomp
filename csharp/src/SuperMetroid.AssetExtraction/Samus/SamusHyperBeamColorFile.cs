using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed Samus Hyper Beam colour document.</summary>
public static partial class SamusHyperBeamColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static InstalledSamusHyperBeamColors Compile(SamusHyperBeamColorDocument document)
    {
        if (document.Version != SamusHyperBeamColorFormat.Version)
            throw new InvalidDataException("Samus Hyper Beam colors require the supported version.");
        return FromFrames(document.Frames);
    }

    /// <summary>Validates independently supplied rows for either native view of the Hyper Beam palette.</summary>
    internal static InstalledSamusHyperBeamColors FromFrames(PaletteRgb5[][]? frames)
    {
        if (!SamusHyperBeamColorFormat.Shape.HasRows(frames))
            throw new InvalidDataException("Samus Hyper Beam colors require ten frames.");
        var compiled = new RgbColor[frames.Length][];
        for (int frame = 0; frame < compiled.Length; frame++)
        {
            PaletteRgb5[]? source = frames[frame];
            if (!SamusHyperBeamColorFormat.Shape.HasColumns(source))
                throw new InvalidDataException($"Samus Hyper Beam frame {frame} requires sixteen RGB5 colors.");
            compiled[frame] = new RgbColor[source.Length];
            for (int colorIndex = 0; colorIndex < source.Length; colorIndex++)
            {
                PaletteRgb5? color = source[colorIndex];
                if (color is null || (uint)color.Red > 31 ||
                    (uint)color.Green > 31 || (uint)color.Blue > 31)
                    throw new InvalidDataException($"Samus Hyper Beam frame {frame} color {colorIndex} requires RGB components from zero through 31.");
                compiled[frame][colorIndex] = color.ToRgbColor();
            }
        }
        return new(compiled);
    }
}

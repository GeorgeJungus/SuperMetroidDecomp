using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed Hyper Beam effect colour document.</summary>
public static partial class HyperBeamFxColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static InstalledHyperBeamFxColors Compile(HyperBeamFxColorDocument document)
    {
        if (document.Version != HyperBeamFxColorFormat.Version ||
            !HyperBeamFxColorFormat.Shape.HasRows(document.Frames))
            throw new InvalidDataException("Hyper Beam FX colors require ten frames at the supported version.");

        var compiled = new RgbColor[document.Frames.Length][];
        for (int frame = 0; frame < compiled.Length; frame++)
        {
            PaletteRgb5[]? colors = document.Frames[frame];
            if (!HyperBeamFxColorFormat.Shape.HasColumns(colors))
                throw new InvalidDataException($"Hyper Beam FX frame {frame} requires eight colors.");
            compiled[frame] = new RgbColor[colors.Length];
            for (int color = 0; color < colors.Length; color++)
            {
                PaletteRgb5? rgb = colors[color];
                if (rgb is null || (uint)rgb.Red > 31 || (uint)rgb.Green > 31 || (uint)rgb.Blue > 31)
                    throw new InvalidDataException($"Hyper Beam FX frame {frame}, color {color} requires RGB5 components.");
                compiled[frame][color] = rgb.ToRgbColor();
            }
        }
        return new(compiled);
    }
}

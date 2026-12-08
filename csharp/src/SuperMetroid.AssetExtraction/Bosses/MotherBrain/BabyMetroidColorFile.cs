using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Reads and writes the installed Baby Metroid colour document.</summary>
public static partial class BabyMetroidColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static BabyMetroidColorCatalog Compile(BabyMetroidColorDocument document)
    {
        if (document.Version != BabyMetroidColorFormat.Version)
            throw new InvalidDataException("Shitroid colors require the supported version.");
        if (document.Normal is null ||
            document.Normal.Length != BabyMetroidColorDefinitions.NormalFrameCount)
            throw new InvalidDataException("Shitroid normal cycle requires eight frames.");
        return new(document.Normal.Select((frame, index) =>
                Compile(frame, BabyMetroidColorDefinitions.NormalColorsPerFrame,
                    $"normal frame {index}")).ToArray(),
            Compile(document.Sidehopper, BabyMetroidColorDefinitions.TargetColorCount, "sidehopper"),
            Compile(document.BabyMetroid, BabyMetroidColorDefinitions.TargetColorCount, "Shitroid"),
            Compile(document.DeadSidehopper, BabyMetroidColorDefinitions.TargetColorCount,
                "dead sidehopper"));
    }

    /// <summary>Checks one authored color row for its required length and RGB5 channel range before packing it.</summary>
    private static RgbColor[] Compile(PaletteRgb5[]? source, int required, string name) =>
        Rgb5Rows.Compile(source, required, $"Shitroid {name}");
}

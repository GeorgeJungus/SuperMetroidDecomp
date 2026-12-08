using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Reads and writes the installed cutscene Baby Metroid colour document.</summary>
public static partial class BabyMetroidCutsceneColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static BabyMetroidCutsceneColorCatalog Compile(BabyMetroidCutsceneColorDocument document)
    {
        if (document.Version != BabyMetroidCutsceneColorFormat.Version)
            throw new InvalidDataException("Cutscene Baby colors require the supported version.");
        if (document.Fade is null ||
            document.Fade.Length != BabyMetroidCutsceneColorDefinitions.FadeFrameCount)
            throw new InvalidDataException("Cutscene Baby fade requires six displayed frames.");
        return new(Compile(document.Initial,
                BabyMetroidCutsceneColorFormat.InitialColorCount, "initial"),
            document.Fade.Select((frame, index) => Compile(frame,
                BabyMetroidCutsceneColorFormat.FadeColorCount,
                $"fade frame {index + 1}")).ToArray());
    }

    /// <summary>Validates an RGB5 row's length and channels before copying it to packed colors.</summary>
    private static RgbColor[] Compile(PaletteRgb5[]? source, int required, string name) =>
        Rgb5Rows.Compile(source, required, $"Cutscene Baby {name}");
}

using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley;

/// <summary>Reads and writes the installed Norfair Ridley colour document.</summary>
public static partial class NorfairRidleyColorFile
{
    /// <summary>Uses stable camel-case JSON and rejects unknown authoring properties.</summary>
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };

    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static NorfairRidleyColorCatalog Compile(NorfairRidleyColorDocument document)
    {
        if (document.Version != NorfairRidleyColorFormat.Version ||
            document.Initial is null ||
            document.Initial.Length != NorfairRidleyColorFormat.InitialColorCount ||
            document.Reveal is null ||
            document.Reveal.Length != NorfairRidleyRevealDefinitions.RevealStepCount)
            throw new InvalidDataException("Norfair Ridley colors require the initial palette and all reveal rows.");

        RgbColor[] initial = Compile(document.Initial, "initial");
        var reveal = new RgbColor[document.Reveal.Length][];
        for (int row = 0; row < reveal.Length; row++)
        {
            if (document.Reveal[row] is null ||
                document.Reveal[row].Length != NorfairRidleyColorFormat.RevealColorCount)
                throw new InvalidDataException($"Norfair Ridley reveal row {row} requires fourteen colors.");
            reveal[row] = Compile(document.Reveal[row], $"reveal row {row}");
        }
        return new(initial, reveal);
    }

    /// <summary>Validates each RGB5 channel and packs one authored row into SNES color words.</summary>
    private static RgbColor[] Compile(PaletteRgb5[] colors, string label)
    {
        var words = new RgbColor[colors.Length];
        for (int color = 0; color < words.Length; color++)
        {
            PaletteRgb5? rgb = colors[color];
            if (rgb is null || (uint)rgb.Red > 31 ||
                (uint)rgb.Green > 31 || (uint)rgb.Blue > 31)
                throw new InvalidDataException($"Norfair Ridley {label} color {color} requires RGB5 channels.");
            words[color] = rgb.ToRgbColor();
        }
        return words;
    }
}

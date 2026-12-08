using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Assets;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Reads and writes the installed Zebetite colour document.</summary>
public static partial class ZebetiteColorFile
{
    /// <summary>Supported revision of the eight-row, two-color RGB5 JSON schema.</summary>
    public const int Version = 1;

    /// <summary>Required frame-by-color dimensions of the editable document.</summary>
    internal static FixedGridShape Shape => new(ZebetiteColorFormat.FrameCount, ZebetiteColorFormat.ColorsPerFrame);

    /// <summary>Strict camel-case JSON options shared by load and write.</summary>
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };

    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static ZebetiteColorCatalog Compile(ZebetiteColorDocument document)
    {
        if (document.Version != Version ||
            !Shape.HasRows(document.Frames))
            throw new InvalidDataException("Zebetite colors require all eight frames at the supported version.");

        var frames = new RgbColor[document.Frames.Length][];
        for (int frame = 0; frame < document.Frames.Length; frame++)
        {
            PaletteRgb5[]? colors = document.Frames[frame];
            if (!Shape.HasColumns(colors))
                throw new InvalidDataException($"Zebetite frame {frame} requires two RGB5 colors.");
            frames[frame] = new RgbColor[colors.Length];
            for (int color = 0; color < colors.Length; color++)
            {
                PaletteRgb5? rgb = colors[color];
                if (rgb is null || (uint)rgb.Red > 31 || (uint)rgb.Green > 31 || (uint)rgb.Blue > 31)
                    throw new InvalidDataException($"Zebetite frame {frame}, color {color} requires RGB5 channels.");
                frames[frame][color] = rgb.ToRgbColor();
            }
        }
        return new(frames);
    }

    /// <summary>Rejects repeated property names before deserialization can overwrite an earlier value.</summary>
    private static void RejectDuplicates(JsonElement value) =>
        JsonAssetDocument.RejectDuplicateProperties(value, StringComparer.Ordinal,
            name => new InvalidDataException("Duplicate Zebetite color property."));
}

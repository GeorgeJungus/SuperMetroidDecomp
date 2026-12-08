using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.AssetExtraction.Fx.Artwork;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>Reads and writes the import's room-FX blend colour document.</summary>
public static partial class RoomFxPaletteBlendFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static RoomFxBlendInks Compile(RoomFxPaletteBlendDocument document)
    {
        if (document.Version != RoomFxPaletteBlendDefinitions.Version ||
            document.Blends is null || document.Blends.Count != RoomFxPaletteBlendDocumentRules.Ids.Count())
            throw new InvalidDataException("Room-FX blend palettes require the supported version and all eight selections.");

        return new(RoomFxPaletteBlendDocumentRules.Ids.ToDictionary(id => id, Compile));

        RgbColor[] Compile(RoomEffectTint id)
        {
            if (!document.Blends.TryGetValue(RoomFxPaletteBlendDocumentRules.Key(id), out PaletteRgb5[]? colors) ||
                colors is null || colors.Length != RoomFxPaletteBlendDefinitions.ColorCount)
                throw new InvalidDataException($"Room-FX blend {id} requires three colors.");
            var words = new RgbColor[colors.Length];
            for (int index = 0; index < colors.Length; index++)
            {
                PaletteRgb5? color = colors[index];
                if (color is null || (uint)color.Red > 31 ||
                    (uint)color.Green > 31 || (uint)color.Blue > 31)
                    throw new InvalidDataException($"Room-FX blend {id} color {index} requires RGB components from zero through 31.");
                words[index] = color.ToRgbColor();
            }
            return words;
        }
    }
}

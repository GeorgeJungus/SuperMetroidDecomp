using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.AssetExtraction.Fx.PaletteFx;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>Decodes the room palette effects' colour frames.</summary>
internal static partial class RoomPaletteFxPresentationExtractor
{
    /// <summary>Reads compiled room and cinematic palette-FX source colors and writes their RGB5 presentation document.</summary>
    internal static RoomPaletteFxPresentationDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new RoomPaletteFxPresentationDocument
        {
            Version = RoomPaletteFxPresentationFormat.Version,
            Programs = RoomPaletteFxPrograms.All.ToDictionary(program => program.Key, program => ExtractFrames(program.Runs[0].Frames), StringComparer.Ordinal),
        };

        PaletteRgb5[][] ExtractFrames(PaletteFxColorFrames colorFrames) => PaletteFxColorExtraction.ReadFrames(bus, colorFrames);
    }
}

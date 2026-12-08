using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;

using SuperMetroid.AssetExtraction.Video;
namespace SuperMetroid.AssetExtraction.Frontend.Title;

/// <summary>Decodes the title screen's colours and its animated colour frames.</summary>
internal static partial class TitlePaletteExtractor
{
    /// <summary>Exports the full title CGRAM image, both ambient palette-FX timelines, and copyright skip colors to the versioned presentation catalog.</summary>
    internal static TitlePaletteDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var source = new SnesCgram();
        CartridgePaletteImporter.LoadToCgram(source, bus, TitleSourceDefinitions.Palette);
        PaletteRgb5[] colors = new CgramPalettes(source).Image.SelectToArray(PaletteRgb5.From);
        return new TitlePaletteDocument
        {
            Version = TitlePaletteFormat.Version,
            Colors = colors,
            BabyMetroidTubeLight = PaletteFxColorExtraction.ReadFrames(bus, TitleScreenAmbientPaletteFxColorDefinitions.TubeLight.ColorFrames),
            FlickeringDisplays = PaletteFxColorExtraction.ReadFrames(bus, TitleScreenAmbientPaletteFxColorDefinitions.Displays.ColorFrames),
            SkipCopyrightWhite = PaletteRgb5.From(TitleSkipCopyrightColours.White),
            SkipCopyrightTint = PaletteRgb5.From(TitleSkipCopyrightColours.Tint),
        };
    }
}

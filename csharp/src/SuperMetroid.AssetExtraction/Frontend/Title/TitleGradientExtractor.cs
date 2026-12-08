using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rendering;

namespace SuperMetroid.AssetExtraction.Frontend.Title;

/// <summary>Decodes the title screen's gradient.</summary>
internal static partial class TitleGradientExtractor
{
    /// <summary>Decodes the title HDMA gradient for every zoom range and
    /// writes each gradient's stops as presentation data.</summary>
    internal static TitleGradientDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var variants = new TitleGradientVariant[TitleGradientFormat.VariantCount];
        for (int variant = 0; variant < variants.Length; variant++)
        {
            ScreenGradient decoded = TitleGradientDecoder.Decode(
                bus, checked((ushort)(variant * TitleGradientFormat.ZoomRangeWidth.TwoHundredFiftySixths)));
            variants[variant] = new TitleGradientVariant
            {
                Stops = [.. decoded.Stops.Select(TitleGradientFile.Author)],
            };
        }

        return new TitleGradientDocument
        {
            Version = TitleGradientFile.Version,
            Variants = variants,
        };
    }
}

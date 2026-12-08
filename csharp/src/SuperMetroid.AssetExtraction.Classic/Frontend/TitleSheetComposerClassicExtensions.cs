using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Title;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Fx;

namespace SuperMetroid.AssetExtraction.Frontend;

/// <summary>The members of <see cref="TitleSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class TitleSheetComposerClassicExtensions
{
    extension(TitleSheetComposer)
    {
        /// <summary>The frames the title sheet holds: each card's letters, and the logo and copyright whole (#1513, #1979).</summary>
        internal static IEnumerable<string> FrameNames() =>
            TitleGraphicsFormat.Sprites.Select(TitleSpriteDefinitions.FrameName)
                .Concat(TitleGraphicsFormat.Typings.Select(TitleSpriteDefinitions.LetterFrameName));
    }
}

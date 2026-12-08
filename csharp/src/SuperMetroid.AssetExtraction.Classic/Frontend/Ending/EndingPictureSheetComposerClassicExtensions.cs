using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>The members of <see cref="EndingPictureSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class EndingPictureSheetComposerClassicExtensions
{
    extension(EndingPictureSheetComposer)
    {
        /// <summary>The frames ending picture sheet <paramref name="sheet"/> holds.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The sheet is not an ending picture sheet.</exception>
        internal static IEnumerable<string> FrameNames(SpriteSheetId sheet) => Ensure.Listed(EndingPictureSheetComposer.PictureSheets, sheet).Frames();
    }
}

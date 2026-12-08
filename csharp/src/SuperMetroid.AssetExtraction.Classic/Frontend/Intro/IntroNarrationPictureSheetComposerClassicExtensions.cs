using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>The members of <see cref="IntroNarrationPictureSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class IntroNarrationPictureSheetComposerClassicExtensions
{
    extension(IntroNarrationPictureSheetComposer)
    {
        /// <summary>The name of every picture the sheet holds.</summary>
        internal static IEnumerable<string> FrameNames =>
        [
            IntroNarrationPictures.FirstCard, IntroNarrationPictures.FinalLine,
            .. IntroNarrationPictureSheetComposer.Letters.Select(IntroNarrationPictures.Letter),
        ];
    }
}

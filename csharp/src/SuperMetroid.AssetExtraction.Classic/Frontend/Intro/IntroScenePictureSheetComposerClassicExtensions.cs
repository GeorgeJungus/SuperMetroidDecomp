using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.AssetExtraction.Fx;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>The members of <see cref="IntroScenePictureSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class IntroScenePictureSheetComposerClassicExtensions
{
    extension(IntroScenePictureSheetComposer)
    {
        /// <summary>The name of every picture the sheet holds.</summary>
        internal static IEnumerable<string> FrameNames =>
            [.. IntroScenePictureSheetComposer.Pages.Select(IntroScenePictures.Page), IntroScenePictures.Portrait, .. IntroScenePictureSheetComposer.Eyes.Select(IntroScenePictures.Eye)];
    }
}

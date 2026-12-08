using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend;
using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.CeresCinematics;

namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>The members of <see cref="CeresCinematicPictureSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class CeresCinematicPictureSheetComposerClassicExtensions
{
    extension(CeresCinematicPictureSheetComposer)
    {
        /// <summary>The name of every picture the sheet holds.</summary>
        internal static IEnumerable<string> FrameNames =>
            [.. Enumerable.Range(0, SpaceColonyCaptionDefinitions.LetterCount).Select(CeresCinematicPictures.CaptionLetter), CeresCinematicPictures.JapaneseCaption, CeresCinematicPictures.ZebesPlanet];
    }
}

using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.Ending;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>The members of <see cref="EndingSpriteSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class EndingSpriteSheetComposerClassicExtensions
{
    extension(EndingSpriteSheetComposer)
    {
        /// <summary>
        /// The frames ending sheet <paramref name="sheet"/> holds: the poses its scene's actors draw from it, and the stars where
        /// they cross it. They are named from the families' poses (#1638): the compositions are import data.
        /// </summary>
        internal static IEnumerable<string> FrameNames(SpriteSheetId sheet)
        {
            EndingSpriteSheetComposer.EndingPage page = EndingSpriteSheetComposer.Page(sheet);
            EndingSheetDraws draws = EndingSceneActors.Of(sheet);
            IEnumerable<CinematicSpriteFamily> families = page.Logo ? page.Families.Append(CinematicSpriteFamily.EndingLogo) : page.Families;
            IEnumerable<string> names = families.SelectMany(family => EndingSpriteSheetComposer.ShownPoses(sheet, family, draws)
                .Select(pose => CinematicSpriteSheet.FrameName(family, pose)).Concat(EndingSpriteSheetComposer.LetterNames(family, draws)));
            return draws.Stars ? names.Concat(EndingSpriteSheetComposer.StarSheetFrames.Select(EndingShootingStarFrames.SheetFrameName)) : names;
        }

        /// <summary>The names of the letter frames of every text the scene types in <paramref name="family"/>; none for another family.</summary>
        private static IEnumerable<string> LetterNames(CinematicSpriteFamily family, EndingSheetDraws draws) => family == EndingSpriteSheets.Cinematic(EndingTextAnimations.Family)
            ? draws.Texts.SelectMany(text => EndingTextAnimations.Typings(text.Key).Select(EndingTypedTextDrawing.LetterFrameName))
            : [];
    }
}

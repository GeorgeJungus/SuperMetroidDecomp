using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>The members of <see cref="IntroSpriteSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class IntroSpriteSheetComposerClassicExtensions
{
    extension(IntroSpriteSheetComposer)
    {
        /// <summary>The frames a sheet of <paramref name="scenePoses"/> holds.</summary>
        private static IEnumerable<string> FrameNames(List<IntroSpriteSheetComposer.ScenePoses> scenePoses) =>
            scenePoses.SelectMany(entry => entry.Poses.Select(pose => CinematicSpriteSheet.FrameName(entry.Family, pose)));

        /// <summary>The frames the Ceres destruction scene's sheet holds: the poses its actors show before the reveal (#1513).</summary>
        internal static IEnumerable<string> CeresDestructionFrameNames() => IntroSpriteSheetComposer.FrameNames(IntroSpriteSheetComposer.DestructionScenePoses());

        /// <summary>The frames the Zebes reveal's sheet holds: the poses its actors show (#1513).</summary>
        internal static IEnumerable<string> ZebesRevealFrameNames() => IntroSpriteSheetComposer.FrameNames(IntroSpriteSheetComposer.ZebesRevealPoses());

        /// <summary>The frames the intro sheet holds: every pose of the intro's families.</summary>
        internal static IEnumerable<string> FrameNames() =>
            IntroSpriteSheetComposer.IntroFamilies.SelectMany(family => CinematicSpritePoses.Of(family).Select(pose => CinematicSpriteSheet.FrameName(family, pose)));

        /// <summary>The frames the Ceres flight sheet holds: the poses its actors show (#1513).</summary>
        internal static IEnumerable<string> CeresFlightFrameNames() => IntroSpriteSheetComposer.FrameNames(IntroSpriteSheetComposer.FlightPoses());
    }
}

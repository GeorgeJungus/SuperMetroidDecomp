using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Frontend.Intro.Artwork;

/// <summary>
/// Draws one cinematic family's frames from its screen's sprite sheet (#1392): each pose's frame, its recolourable
/// parts in the colouring a draw names, under the shading its screen gives that colouring (#1512), placed at the origin
/// wherever it lies (#1587).
/// </summary>
/// <param name="sheet">The screen's sprite sheet.</param>
/// <param name="family">The family whose frames are drawn.</param>
/// <param name="shading">The shading the screen shows a draw named in a colouring's drawn shade in: that shade with the screen's fades.</param>
internal sealed partial class CinematicSpriteSheet(SpriteSheet sheet, CinematicSpriteFamily family, Func<PictureShade, PictureShading> shading)
    : IIntroCinematicSpritePresentation
{
    /// <summary>The sheet's frame for <paramref name="family"/>'s composition of <paramref name="pose"/>.</summary>
    internal static string FrameName(CinematicSpriteFamily family, CinematicSpritePose pose) =>
        $"{CinematicSpriteFamilyKeys.Installed.Of(family)}.{CinematicSpritePoseKeys.Installed.Of(pose)}";
}

using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="ProjectileSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class ProjectileSheetComposerClassicExtensions
{
    extension(ProjectileSheetComposer)
    {
        /// <summary>
        /// Every frame projectile sheet <paramref name="sheet"/> holds: each composition its beam combination's projectiles
        /// show through <paramref name="bindings"/>, pictured or, when it inks no pixel over the combination's page, held as
        /// showing nothing (#1513), each flare composition and each trail pose. The empty composition an invisible projectile
        /// shows draws nothing, so no sheet holds it, and a trail sparkle that has shown no pose draws nothing (#1625).
        /// </summary>
        internal static IEnumerable<string> Frames(SpriteSheetId sheet, InstalledProjectileFrameBindings bindings) =>
            ProjectileSheetComposer.Compositions(ProjectileSheetComposer.Contexts[sheet].Beams, bindings).Select(ProjectileSheetFrames.ProjectileFrame)
                .Concat(ProjectileSheetComposer.FlareCompositions.Select(ProjectileSheetFrames.FlareFrame))
                .Concat(ProjectileSheetComposer.TrailFrames.Select(ProjectileSheetFrames.TrailFrame))
                .Concat(ProjectileSheetComposer.HitBursts(ProjectileSheetComposer.Contexts[sheet]).Select(ProjectileSheetFrames.HitBurstFrame));
    }
}

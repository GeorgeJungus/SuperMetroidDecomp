using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusOverlaySheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class SamusOverlaySheetComposerClassicExtensions
{
    extension(SamusOverlaySheetComposer)
    {
        /// <summary>Every frame the sheet holds.</summary>
        internal static IEnumerable<string> Frames =>
            SamusProjectileDirectionCodec.InAimOrder
                .SelectMany(direction => SamusArmCannonCoverFrameCodec.InOpeningOrder
                    .Select(frame => SamusOverlaySheetDefinitions.ArmCannonFrame(direction, frame)));
    }
}

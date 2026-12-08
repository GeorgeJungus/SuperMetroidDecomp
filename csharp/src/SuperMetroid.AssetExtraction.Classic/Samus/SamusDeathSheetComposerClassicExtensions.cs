using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusDeathSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class SamusDeathSheetComposerClassicExtensions
{
    extension(SamusDeathSheetComposer)
    {
        /// <summary>Every frame the sheet holds.</summary>
        internal static IEnumerable<string> Frames =>
            SamusDeathSheetComposer.Facings.SelectMany(facing => SamusDeathSheetDefinitions.Explosion.Select(frame => SamusDeathSheetDefinitions.ExplosionFrame(facing, frame)));
    }
}

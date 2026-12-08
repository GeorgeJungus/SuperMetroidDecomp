using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusAtmosphereSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class SamusAtmosphereSheetComposerClassicExtensions
{
    extension(SamusAtmosphereSheetComposer)
    {
        /// <summary>Every frame the sheet holds.</summary>
        internal static IEnumerable<string> Frames =>
            SamusAtmosphereSheetDefinitions.FootstepSplash.Concat(SamusAtmosphereSheetDefinitions.LavaAndDust)
                .Concat(SamusAtmosphereSheetDefinitions.DivingSplash).Concat(SamusAtmosphereSheetDefinitions.Bubbles)
                .Select(SamusAtmosphereSheetDefinitions.FrameName);
    }
}

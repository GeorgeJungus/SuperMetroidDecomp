using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend;

/// <summary>The members of <see cref="PauseSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class PauseSheetComposerClassicExtensions
{
    extension(PauseSheetComposer)
    {
        /// <summary>The frames the pause sheet of <paramref name="maps"/> holds.</summary>
        internal static IEnumerable<string> FrameNames(ScreenContent maps) =>
            PauseSelectorSourcePresentation.FrameNamesOf(Ensure.NotNull(maps).PauseSelectors).Select(PauseSelectorAnchors.SheetFrameName)
                .Concat(PauseReserveTankParts.Frames().Select(frame => PauseReserveTankParts.SheetFrameName(frame.Name)));
    }
}

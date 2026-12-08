using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>The members of <see cref="HudImageSheet"/> only the classic game's installation uses.</summary>
internal static partial class HudImageSheetClassicExtensions
{
    extension(HudImageSheet)
    {
        internal static IEnumerable<string> PauseFrameNames(ScreenContent maps) =>
            [.. HudImageSheet.Images(HudImageSheet.Maps(maps), HudPictures.WithRebirth).Select(image => image.FrameName)];
    }
}

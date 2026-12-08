using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Rooms;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="MapPictureSheets"/> only the classic game's installation uses.</summary>
internal static partial class MapPictureSheetsClassicExtensions
{
    extension(MapPictureSheets)
    {
        /// <summary>The frames a room-map sheet must hold.</summary>
        internal static IEnumerable<string> RoomMapFrameNames(ScreenContent maps) =>
            MapPictureSheets.CellSubjects(maps).Select(subject => subject.Name).Concat(AreaIds.Zebes.Select(AreaMapPictures.RoomFrameName));
    }
}

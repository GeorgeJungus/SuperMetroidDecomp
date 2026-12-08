using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.Core.Bosses.Crocomire.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Enemies;
using SuperMetroid.Core;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.World.RoomStates;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction.World.RoomStates;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomBlockUploads"/> only the classic game's installation uses.</summary>
internal static partial class RoomBlockUploadsClassicExtensions
{
    extension(RoomBlockUploads)
    {
        /// <summary>The tilesets some retail room state loads, each once in room order: those a block sheet is composed for.</summary>
        internal static IReadOnlyList<TilesetDefinition> Tilesets() =>
            [.. RetailRooms.All.SelectMany(RoomStateLists.GetStates)
                .Select(state => RoomTilesets.Get(state.GraphicsSet)).Distinct()];

        /// <summary>The installed name of every background image some retail room state shows, each once (#1536), as <see cref="BackgroundNamesOf"/> names them.</summary>
        internal static IReadOnlyList<string> BackgroundNames() => RoomBlockUploads.BackgroundNamesOf(RetailRooms.All.SelectMany(RoomStateLists.GetStates));

        /// <summary>
        /// The installed name of every background image one of <paramref name="states"/> shows, each once (#1536): in the
        /// state's tileset, the ordinary picture of a library background the player sees as its own picture and the picture of
        /// each door that shows its own (#1649), and its scrolling sky's rows. These are the only images a room selects: it shows
        /// its background's picture for the door it was entered through when that door is one of the background's picture
        /// doors, otherwise the ordinary one.
        /// </summary>
        /// <exception cref="InvalidDataException">A state's background is seen otherwise where nothing else draws what is seen.</exception>
        internal static IReadOnlyList<string> BackgroundNamesOf(IEnumerable<RoomStateSettings> states)
        {
            var names = new List<string>();
            foreach (RoomStateSettings state in Ensure.NotNull(states))
            {
                TilesetDefinition tileset = RoomTilesets.Get(state.GraphicsSet);
                if (PicturedLibraryBackgrounds.TryProgramOf(state, out LibraryBackgroundProgram? library))
                {
                    LibraryBackgroundPicture[] doors = [.. RoomBlockUploads.DoorVariants(library)];
                    names.AddRange(doors.Select(door => RoomBackgroundImage.NameOf(library.Background, door, tileset)));
                }
                if (RoomBehaviorPictureDefinitions.MainSkies.TryGetValue(state.MainBehavior, out ScrollingSky sky))
                    names.Add(RoomBackgroundImage.SkyNameOf(sky, tileset));
            }
            return [.. names.Distinct(StringComparer.Ordinal)];
        }

        /// <summary>
        /// The room effects some retail room state of <paramref name="tileset"/> runs that show on the effect overlay, each
        /// once (#1536): the effects whose liquid or atmosphere the tileset's effect overlay picture sheet pictures, and the only
        /// ones its rooms show there.
        /// </summary>
        internal static IEnumerable<RoomFxType> OverlayEffectsOf(TilesetDefinition tileset) =>
            RetailRooms.All.SelectMany(RoomStateLists.GetStates).Where(state => RoomTilesets.Get(state.GraphicsSet) == tileset)
                .SelectMany(RoomBlockUploads.EffectsIn).Distinct();
    }
}

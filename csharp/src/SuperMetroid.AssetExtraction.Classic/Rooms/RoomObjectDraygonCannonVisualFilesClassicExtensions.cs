using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Draygon;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Bosses.Draygon.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectDraygonCannonVisualFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomObjectDraygonCannonVisualFilesClassicExtensions
{
    extension(RoomObjectDraygonCannonVisualFiles)
    {
        /// <summary>Loads the installed cannon pictures as the player left them, without the cartridge.</summary>
        /// <param name="directory">The installed directory.</param>
        /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
        public static InstalledDraygonCannonFrames Load(string directory) =>
            new(RoomObjectFrameImageFiles.Load(directory, RoomObjectDraygonCannonVisualFiles.Family));
    }
}

using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectBlueDoorVisualFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomObjectBlueDoorVisualFilesClassicExtensions
{
    extension(RoomObjectBlueDoorVisualFiles)
    {
        /// <summary>
        /// Loads the installed blue-door cap pictures as the player left them, without the cartridge, with each facing's closed
        /// cap drawn solid showing that facing's closed cap.
        /// </summary>
        /// <param name="directory">The installed directory.</param>
        /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
        public static InstalledRoomObjectPictures Load(string directory) =>
            new(RoomObjectBlueDoorVisualFiles.WithClosedSolidCaps(RoomObjectFrameImageFiles.Load(directory, RoomObjectBlueDoorVisualFiles.Family)));
    }
}

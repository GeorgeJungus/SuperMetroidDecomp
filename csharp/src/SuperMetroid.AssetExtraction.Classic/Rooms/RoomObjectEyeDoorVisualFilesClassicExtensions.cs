using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectEyeDoorVisualFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomObjectEyeDoorVisualFilesClassicExtensions
{
    extension(RoomObjectEyeDoorVisualFiles)
    {
        /// <summary>
        /// Loads the installed eye-door pictures as the player left them, without the cartridge, with the right door's opening
        /// clear showing the shared clear mirrored left to right.
        /// </summary>
        /// <param name="directory">The installed directory.</param>
        /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
        public static InstalledRoomObjectPictures Load(string directory) =>
            new(RoomObjectEyeDoorVisualFiles.WithMirroredOpeningClear(RoomObjectFrameImageFiles.Load(directory, RoomObjectEyeDoorVisualFiles.Family)));
    }
}

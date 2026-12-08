using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectElevatorPlatformVisualFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomObjectElevatorPlatformVisualFilesClassicExtensions
{
    extension(RoomObjectElevatorPlatformVisualFiles)
    {
        /// <summary>Loads the installed elevator-platform pictures as the player left them, without the cartridge.</summary>
        /// <param name="directory">The installed directory.</param>
        /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
        public static InstalledRoomObjectPictures Load(string directory) =>
            new(RoomObjectFrameImageFiles.Load(directory, RoomObjectElevatorPlatformVisualFiles.Family));
    }
}

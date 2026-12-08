using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Bosses.Phantoon.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectPhantoonDoorVisualFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomObjectPhantoonDoorVisualFilesClassicExtensions
{
    extension(RoomObjectPhantoonDoorVisualFiles)
    {
        /// <summary>Loads the installed door pictures as the player left them, without the cartridge.</summary>
        /// <param name="directory">The installed directory.</param>
        /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
        public static InstalledPhantoonDoorFrames Load(string directory) =>
            new(RoomObjectFrameImageFiles.Load(directory, RoomObjectPhantoonDoorVisualFiles.Family));
    }
}

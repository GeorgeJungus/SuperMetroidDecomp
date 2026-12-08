using SuperMetroid.Core;
using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Areas.Tourian.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectTourianAccessVisualFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomObjectTourianAccessVisualFilesClassicExtensions
{
    extension(RoomObjectTourianAccessVisualFiles)
    {
        /// <summary>Loads the installed Tourian access floor pictures as the player left them, without the cartridge.</summary>
        /// <param name="directory">The installed directory.</param>
        /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
        public static RoomObjectTourianAccessVisuals Load(string directory) =>
            new(RoomObjectFrameImageFiles.Load(directory, RoomObjectTourianAccessVisualFiles.Family));
    }
}

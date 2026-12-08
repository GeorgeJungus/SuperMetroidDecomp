using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectMotherBrainGlassVisualFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomObjectMotherBrainGlassVisualFilesClassicExtensions
{
    extension(RoomObjectMotherBrainGlassVisualFiles)
    {
        /// <summary>Loads the installed glass pictures as the player left them, without the cartridge.</summary>
        /// <param name="directory">The installed directory.</param>
        /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
        public static InstalledMotherBrainGlassFrames Load(string directory) =>
            new(RoomObjectFrameImageFiles.Load(directory, RoomObjectMotherBrainGlassVisualFiles.Family));
    }
}

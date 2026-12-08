using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectMotherBrainFakeDeathVisualFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomObjectMotherBrainFakeDeathVisualFilesClassicExtensions
{
    extension(RoomObjectMotherBrainFakeDeathVisualFiles)
    {
        /// <summary>Loads the installed fake-death room pictures as the player left them, without the cartridge.</summary>
        /// <param name="directory">The installed directory.</param>
        /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
        public static InstalledMotherBrainFakeDeathFrames Load(string directory) =>
            new(RoomObjectFrameImageFiles.Load(directory, RoomObjectMotherBrainFakeDeathVisualFiles.Family));
    }
}

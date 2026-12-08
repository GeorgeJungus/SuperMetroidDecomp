using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.LevelData;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectSetupBlockFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomObjectSetupBlockFilesClassicExtensions
{
    extension(RoomObjectSetupBlockFiles)
    {
        /// <summary>Pictures every setup block from the level words its setups write and writes the installed file.</summary>
        /// <param name="bus">The cartridge the setups' level words are read from.</param>
        /// <param name="directory">The installed directory, created if absent; the file must not already exist.</param>
        /// <exception cref="InvalidDataException">
        /// A setup's word collides differently from the block the game writes, two setups of one block disagree, or a block
        /// that keeps the struck block's mirroring is mirrored.
        /// </exception>
        /// <exception cref="IOException">The file already exists or cannot be written.</exception>
        public static void Extract(ISnesAddressSpace bus, string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            RoomObjectSetupBlockFiles.BlockDocument document = RoomObjectSetupBlockFiles.Document(bus);
            Directory.CreateDirectory(directory);
            byte[] json = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Rooms.RoomObjectSetupBlockFiles.BlockDocument>(RoomObjectSetupBlockFiles.JsonOptions));
            using var output = new FileStream(Path.Combine(directory, RoomObjectSetupBlockFiles.VisualFileName), FileMode.CreateNew, FileAccess.Write);
            output.Write(json);
        }

        /// <summary>Loads the installed setup-block pictures as the player left them, without the cartridge.</summary>
        /// <param name="directory">The installed directory.</param>
        /// <exception cref="InvalidDataException">
        /// The file's format is not this importer's, a block is missing, repeated or unknown, shows an invalid
        /// block, or is mirrored where it keeps the struck block's mirroring.
        /// </exception>
        /// <exception cref="IOException">The file cannot be read.</exception>
        public static InstalledRoomObjectSetupBlocks Load(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            string path = Path.Combine(directory, RoomObjectSetupBlockFiles.VisualFileName);
            RoomObjectSetupBlockFiles.BlockDocument document = RoomObjectSetupBlockFiles.Read(path);
            try
            {
                return RoomObjectSetupBlockFiles.Create(document);
            }
            catch (InvalidDataException error)
            {
                throw new InvalidDataException($"Invalid room-object setup-block pictures {path}: {error.Message}", error);
            }
        }

        /// <summary>Reads and parses the installed document, naming its path in a rejection.</summary>
        private static RoomObjectSetupBlockFiles.BlockDocument Read(string path)
        {
            try
            {
                return JsonSerializer.Deserialize<RoomObjectSetupBlockFiles.BlockDocument>(File.ReadAllBytes(path), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Rooms.RoomObjectSetupBlockFiles.BlockDocument>(RoomObjectSetupBlockFiles.JsonOptions))
                    ?? throw new InvalidDataException($"Room-object setup-block pictures {path} are empty.");
            }
            catch (JsonException error)
            {
                throw new InvalidDataException($"Invalid room-object setup-block pictures {path}.", error);
            }
        }
    }
}

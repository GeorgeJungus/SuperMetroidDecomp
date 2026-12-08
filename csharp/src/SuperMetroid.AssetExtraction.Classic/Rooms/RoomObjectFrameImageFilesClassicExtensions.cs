using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectFrameImageFiles"/> only the classic game's installation uses.</summary>
internal static partial class RoomObjectFrameImageFilesClassicExtensions
{
    extension(RoomObjectFrameImageFiles)
    {
        /// <summary>Writes a family's document, <paramref name="fileName"/>, into its installed directory.</summary>
        /// <param name="directory">The family's installed directory, created if absent; its document must not already exist.</param>
        /// <param name="fileName">The family's file.</param>
        /// <param name="document">The family's frames, pictured from the cartridge.</param>
        /// <exception cref="IOException">The document already exists or cannot be written.</exception>
        internal static void Write(string directory, string fileName, RoomObjectFrameImageFiles.FrameDocument document)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
            Ensure.NotNull(document);
            Directory.CreateDirectory(directory);
            byte[] json = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Rooms.RoomObjectFrameImageFiles.FrameDocument>(RoomObjectFrameImageFiles.JsonOptions));
            using var output = new FileStream(Path.Combine(directory, fileName), FileMode.CreateNew, FileAccess.Write);
            output.Write(json);
        }

        /// <summary>Loads the installed pictures of every frame of <paramref name="family"/> as the player left them, without the cartridge.</summary>
        /// <param name="directory">The family's installed directory.</param>
        /// <param name="family">The room object whose frames are loaded.</param>
        /// <exception cref="InvalidDataException">
        /// The document's format is not this importer's, a frame is missing, repeated or unknown, or a frame's
        /// picture does not cover exactly the frame's cells.
        /// </exception>
        /// <exception cref="IOException">The document cannot be read.</exception>
        internal static RoomObjectFrameImages<TFrame> Load<TFrame>(string directory, RoomObjectFrameFamily<TFrame> family) where TFrame : notnull
        {
            Ensure.NotNull(family);
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            string path = Path.Combine(directory, family.FileName);
            RoomObjectFrameImageFiles.FrameDocument document = RoomObjectFrameImageFiles.Read(path, family.Name);
            try
            {
                return RoomObjectFrameImageFiles.Create(document, family);
            }
            catch (InvalidDataException error)
            {
                throw new InvalidDataException($"Invalid {family.Name} pictures {path}: {error.Message}", error);
            }
        }

        /// <summary>Reads and parses an installed document, naming its path in a rejection.</summary>
        private static RoomObjectFrameImageFiles.FrameDocument Read(string path, string family)
        {
            try
            {
                return JsonSerializer.Deserialize<RoomObjectFrameImageFiles.FrameDocument>(File.ReadAllBytes(path), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Rooms.RoomObjectFrameImageFiles.FrameDocument>(RoomObjectFrameImageFiles.JsonOptions))
                    ?? throw new InvalidDataException($"{family} pictures {path} are empty.");
            }
            catch (JsonException error)
            {
                throw new InvalidDataException($"Invalid {family} pictures {path}.", error);
            }
        }
    }
}

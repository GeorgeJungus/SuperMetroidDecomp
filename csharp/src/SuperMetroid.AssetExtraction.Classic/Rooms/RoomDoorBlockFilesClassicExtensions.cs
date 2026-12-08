using SuperMetroid.Core;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using System.Text.Json;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomDoorBlockFiles"/> only the classic game's installation uses.</summary>
internal static partial class RoomDoorBlockFilesClassicExtensions
{
    extension(RoomDoorBlockFiles)
    {
        /// <summary>
        /// Writes where every retail room's door blocks lead in each level its states use, from each level's door blocks and the
        /// position in the room's door list each leads through.
        /// </summary>
        /// <param name="directory">The family directory, which receives the new document.</param>
        /// <param name="doorLinks">Each retail level's door blocks and their door-list positions.</param>
        /// <exception cref="InvalidDataException">A room with door blocks has no door list.</exception>
        /// <exception cref="IOException">The document exists or filesystem access fails.</exception>
        internal static void Extract(string directory, IReadOnlyDictionary<RoomLevelId, IReadOnlyDictionary<Position16<RoomBlocks>, int>> doorLinks)
        {
            using var output = new FileStream(Path.Combine(directory, RoomDoorBlockFiles.FileName), FileMode.CreateNew, FileAccess.Write);
            JsonSerializer.Serialize(output, RoomDoorBlockFiles.Document(doorLinks), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Rooms.RoomDoorBlockFiles.RoomDoorBlocksDocument>(RoomDoorBlockFiles.JsonOptions));
        }

        /// <summary>
        /// Reads the document: each retail room's door blocks in each level it names. The catalog it is loaded into requires
        /// exactly <see cref="RetailUses"/>.
        /// </summary>
        /// <param name="directory">The family directory holding the document.</param>
        /// <returns>Each room's door blocks, keyed by the room and the level.</returns>
        /// <exception cref="InvalidDataException">
        /// The document is missing, of another version, or names an unknown room or door, or names a block twice; the message
        /// names the file.
        /// </exception>
        /// <exception cref="IOException">The document cannot be read.</exception>
        internal static IReadOnlyDictionary<RoomLevelUse, IReadOnlyList<RoomDoorBlock>> Load(string directory)
        {
            string path = Path.Combine(directory, RoomDoorBlockFiles.FileName);
            if (!File.Exists(path))
                throw new InvalidDataException($"Room door blocks {path} are missing.");
            RoomDoorBlockFiles.RoomDoorBlocksDocument document;
            using (FileStream stream = File.OpenRead(path))
                document = JsonAssetDocument.Read(stream, ClassicJson.Info<RoomDoorBlockFiles.RoomDoorBlocksDocument>(RoomDoorBlockFiles.JsonOptions), $"room door blocks {path}");
            return RoomDoorBlockFiles.Compile(document, path);
        }
    }
}

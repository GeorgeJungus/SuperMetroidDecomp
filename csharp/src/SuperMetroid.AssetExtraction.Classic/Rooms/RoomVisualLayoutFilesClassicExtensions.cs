using SuperMetroid.Core.Spatial;
using SuperMetroid.Core;
using SuperMetroid.Core.Progression;
using System.Text.Json;
using SuperMetroid.Core.Rooms;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.World.RoomStates;
using SuperMetroid.AssetExtraction.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomVisualLayoutFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomVisualLayoutFilesClassicExtensions
{
    extension(RoomVisualLayoutFiles)
    {
        /// <summary>Decompresses every distinct retail room level and exports what its foreground and background blocks show, without terrain or behaviours.</summary>
        /// <param name="bus">Non-null import-capable cartridge source for the compressed level streams identified by <see cref="RetailLevels"/>.</param>
        /// <param name="directory">Family directory, created if absent; receives new per-level JSON files and no manifest (#1693).</param>
        /// <remarks>Widths and heights use 16-pixel blocks. The foreground grid determines height. Create-new writes refuse existing files and do not roll back earlier outputs.</remarks>
        /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
        /// <exception cref="ArgumentException">The directory is blank or the address space lacks cartridge import access.</exception>
        /// <exception cref="InvalidDataException">A compressed level, its foreground or behaviour layer, row stride, or background is invalid.</exception>
        /// <exception cref="IOException">An output exists or filesystem access fails.</exception>
        public static void Extract(ISnesAddressSpace bus, string directory)
        {
            Ensure.NotNull(bus);
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            Directory.CreateDirectory(directory);
            foreach ((RoomLevelId level, int widthInBlocks) in RoomVisualLayoutFiles.RetailLevels.OrderBy(item => item.Key.Name, StringComparer.Ordinal))
            {
                byte[] json = JsonSerializer.SerializeToUtf8Bytes(RoomVisualLayoutFiles.Decode(bus, level, widthInBlocks), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Rooms.RoomVisualLayoutFiles.RoomVisualLayoutDocument>(RoomVisualLayoutFiles.JsonOptions));
                using var file = new FileStream(Path.Combine(directory, RoomVisualLayoutFiles.LevelFileName(level)), FileMode.CreateNew, FileAccess.Write);
                file.Write(json);
            }
        }

        /// <summary>Loads every retail level's installed initial room visual layout as the player left it.</summary>
        /// <param name="directory">Family directory containing every retail level's JSON file.</param>
        /// <returns>A ROM-independent catalog of the installed initial foreground and background appearances, leaving terrain, behaviours and later room-object writes alone.</returns>
        /// <remarks>Strict JSON must retain the level, its rooms' block width, a positive height, array extents, valid block numbers and mirroring codes; the documents are not compared with cartridge bytes.</remarks>
        /// <exception cref="ArgumentException"><paramref name="directory"/> is null, empty, or whitespace.</exception>
        /// <exception cref="InvalidDataException">A level file is missing, or its strict JSON, level identity, dimensions, block numbers or mirroring codes are invalid.</exception>
        /// <exception cref="IOException">A level file cannot be read.</exception>
        public static RoomLevelArtworks Load(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            var layouts = new Dictionary<RoomLevelId, RoomLevelArtwork>();
            // The levels are the retail rooms' (#1693): no manifest lists them.
            foreach ((RoomLevelId level, int width) in RoomVisualLayoutFiles.RetailLevels.OrderBy(item => item.Key.Name, StringComparer.Ordinal))
            {
                string path = Path.Combine(directory, RoomVisualLayoutFiles.LevelFileName(level));
                if (!File.Exists(path))
                    throw new InvalidDataException($"Room layout {path} is missing.");
                using PooledFileBytes json = PooledFileBytes.Read(path);
                using MemoryStream jsonStream = json.OpenRead();
                RoomVisualLayoutFiles.RoomVisualLayoutDocument document = JsonAssetDocument.Read(
                    jsonStream, ClassicJson.Info<RoomVisualLayoutFiles.RoomVisualLayoutDocument>(RoomVisualLayoutFiles.JsonOptions), $"room layout {path}");
                layouts.Add(level, RoomVisualLayoutFiles.Compile(level, width, document, path));
            }
            return new RoomLevelArtworks(layouts, RoomVisualLayoutSourceDefinitions.All);
        }
    }
}

using System.Collections.Immutable;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.AssetExtraction.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomBlockAppearanceFiles"/> only the classic game's installation uses.</summary>
internal static partial class RoomBlockAppearanceFilesClassicExtensions
{
    extension(RoomBlockAppearanceFiles)
    {
        /// <summary>The installed file name of <paramref name="tileset"/>'s record.</summary>
        internal static string FileNameOf(TilesetDefinition tileset) => $"{RoomBlockSheet.NameOf(tileset)}.block-appearances.json";

        /// <summary>Writes <paramref name="tileset"/>'s record of <paramref name="appearances"/> into <paramref name="directory"/>.</summary>
        /// <exception cref="IOException">The file already exists or cannot be written.</exception>
        internal static void Write(string directory, TilesetDefinition tileset, RoomBlockAppearances appearances)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            Ensure.NotNull(appearances);
            var document = new RoomBlockAppearanceFiles.BlockAppearancesDocument(RoomBlockAppearanceFiles.Version, RoomBlockSheet.NameOf(tileset), appearances.Count, RoomBlockAppearanceFiles.Tokens(appearances));
            using var output = new FileStream(Path.Combine(directory, RoomBlockAppearanceFiles.FileNameOf(tileset)), FileMode.CreateNew, FileAccess.Write);
            JsonSerializer.Serialize(output, document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Rooms.RoomBlockAppearanceFiles.BlockAppearancesDocument>(RoomBlockAppearanceFiles.JsonOptions));
        }

        /// <summary>Reads <paramref name="tileset"/>'s record from <paramref name="directory"/>.</summary>
        /// <exception cref="InvalidDataException">
        /// The record is not this revision's, names another tileset, spells an unknown input or records no blocks.
        /// </exception>
        internal static RoomBlockAppearances Read(string directory, TilesetDefinition tileset)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            string path = Path.Combine(directory, RoomBlockAppearanceFiles.FileNameOf(tileset));
            RoomBlockAppearanceFiles.BlockAppearancesDocument document = JsonSerializer.Deserialize<RoomBlockAppearanceFiles.BlockAppearancesDocument>(File.ReadAllBytes(path), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Rooms.RoomBlockAppearanceFiles.BlockAppearancesDocument>(RoomBlockAppearanceFiles.JsonOptions))
                ?? throw new InvalidDataException($"Block appearance record {path} is empty.");
            if (document.Version != RoomBlockAppearanceFiles.Version)
                throw new InvalidDataException($"Block appearance record {path} is not revision {RoomBlockAppearanceFiles.Version}.");
            if (document.Tileset != RoomBlockSheet.NameOf(tileset))
                throw new InvalidDataException($"Block appearance record {path} describes {document.Tileset}, not {RoomBlockSheet.NameOf(tileset)}.");
            try
            {
                Dictionary<string, string[]> blocks = document.Blocks;
                if (document.Count < 0)
                    throw new InvalidDataException($"A block appearance record holds {document.Count} blocks.");
                Dictionary<string, int> blockNamed = Enumerable.Range(0, document.Count).ToDictionary(RoomBlockPictureNames.OfBlock, StringComparer.Ordinal);
                // Each block's inputs, as the record spells them; none for a block no room shows, which the record does not list.
                ImmutableArray<AppearanceInput>[] inputs = [.. Enumerable.Repeat(ImmutableArray<AppearanceInput>.Empty, document.Count)];
                var shown = new List<int>();
                // The serializer refuses a null input list or input when it reads the record (InstalledDocumentElements).
                foreach ((string name, string[] tokens) in blocks.OrderBy(entry => entry.Key, StringComparer.Ordinal))
                {
                    if (!blockNamed.TryGetValue(name, out int block))
                        throw new InvalidDataException($"A block appearance record of {document.Count} blocks lists {name}, not among them.");
                    inputs[block] = ImmutableArray.CreateRange(tokens.Select(AppearanceInputSpellings.Parse));
                    shown.Add(block);
                }
                return new RoomBlockAppearances(inputs, shown);
            }
            catch (InvalidDataException error)
            {
                throw new InvalidDataException($"Invalid block appearance record {path}: {error.Message}", error);
            }
        }

        /// <summary>The inputs of each block a room shows, as the record spells them, by the name the block's pictures begin with.</summary>
        private static Dictionary<string, string[]> Tokens(RoomBlockAppearances appearances) =>
            Enumerable.Range(0, appearances.Count).Where(appearances.Shows)
                .ToDictionary(RoomBlockPictureNames.OfBlock, block => appearances.Of(block).Select(input => input.Token).ToArray(), StringComparer.Ordinal);
    }
}

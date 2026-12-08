using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.Artwork;
using System.Text.Json;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="StraddledTerrainFiles"/> only the classic game's installation uses.</summary>
public static partial class StraddledTerrainFilesClassicExtensions
{
    extension(StraddledTerrainFiles)
    {
        /// <summary>
        /// Decodes the straddled terrain and writes it as JSON. No manifest is written (#1693): the document names its own
        /// format, and it is decoded from the level-word codec, not read from the cartridge.
        /// </summary>
        /// <param name="directory">Destination directory, created if absent; an existing file is replaced.</param>
        public static void Extract(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(Path.Combine(directory, StraddledTerrainFormat.FileName),
                JsonSerializer.SerializeToUtf8Bytes(StraddledTerrainFiles.Decode(), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Rooms.StraddledTerrainDocument>(StraddledTerrainFormat.JsonOptions)));
        }

        /// <summary>Builds the straddled terrain from the installed file, as the player may have edited it.</summary>
        /// <param name="directory">Installed straddled-terrain directory holding the file.</param>
        /// <exception cref="InvalidDataException">The file's format or shape is invalid.</exception>
        public static StraddledTerrain<RoomTerrainBlock> Load(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            string path = Path.Combine(directory, StraddledTerrainFormat.FileName);
            StraddledTerrainDocument document = JsonAssetDocument.Read(
                new MemoryStream(File.ReadAllBytes(path), writable: false), ClassicJson.Info<StraddledTerrainDocument>(StraddledTerrainFormat.JsonOptions),
                $"Straddled terrain {path}");
            return StraddledTerrainFiles.Read(document);
        }
    }
}

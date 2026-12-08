using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend;
using SuperMetroid.Core.Frontend.FileSelect;
using SuperMetroid.Core.Saves;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.Core.Frontend.FileSelect.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;

/// <summary>The members of <see cref="FileSelectSourcePresentation"/> only the classic game's installation uses.</summary>
public static partial class FileSelectSourcePresentationClassicExtensions
{
    extension(FileSelectSourcePresentation)
    {
        /// <summary>
        /// Reads and validates the installed layout document alone: the slot fields, anchors and durations the game places its
        /// actors by (#1616, #1638).
        /// </summary>
        /// <param name="source">Readable layout JSON stream, consumed to the end and left open.</param>
        /// <exception cref="InvalidDataException">The JSON, schema version, required names, anchors or durations are invalid.</exception>
        public static FileSelectPresentation ReadLayout(Stream source) =>
            new(FileSelectSourcePresentation.Placements(FileSelectSourcePresentation.ReadLayoutDocument(FileSelectSourcePresentation.ReadAll(source))));

        /// <summary>The whole of <paramref name="source"/>, from its current position.</summary>
        private static byte[] ReadAll(Stream source)
        {
            using var copy = new MemoryStream();
            source.CopyTo(copy);
            return copy.ToArray();
        }

        /// <summary>Parses and validates the layout document in <paramref name="bytes"/>.</summary>
        /// <exception cref="InvalidDataException">The JSON, schema version, required names, anchors or durations are invalid.</exception>
        private static FileSelectLayoutDocument ReadLayoutDocument(byte[] bytes)
        {
            FileSelectLayoutDocument document;
            try
            {
                document = JsonAssetDocument.Read<FileSelectLayoutDocument>(bytes, ArtworkJson.Options);
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("Invalid file-select presentation JSON.", error);
            }
            return FileSelectSourcePresentation.ValidatedLayout(document);
        }

        /// <summary>Serializes an authored layout document to the output.</summary>
        /// <param name="output">Writable stream receiving UTF-8 JSON at its current position; left open.</param>
        /// <param name="document">Authored layout to serialize; its collections are not modified.</param>
        public static void Write(Stream output, FileSelectLayoutDocument document) =>
            output.Write(JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork.FileSelectLayoutDocument>(ArtworkJson.Options)));
    }
}

using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="MapHighlightTimingFile"/> only the classic game's installation uses.</summary>
public static partial class MapHighlightTimingFileClassicExtensions
{
    extension(MapHighlightTimingFile)
    {
        /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
        internal static byte[] Write(MapHighlightTimingDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Map.MapHighlightTimingDocument>(ArtworkJson.Options));

        /// <summary>Reads and validates the installed cycle: the frame count and each frame's hold the game steps the highlight through.</summary>
        /// <param name="json">Caller-owned readable JSON stream, consumed from its current position without being disposed.</param>
        /// <exception cref="InvalidDataException">The JSON, version, frame count or a hold is invalid.</exception>
        public static MapHighlightCycle Read(Stream json)
        {
            MapHighlightTimingDocument document = JsonAssetDocument.Read(
                json, ClassicJson.Info<MapHighlightTimingDocument>(ArtworkJson.Options), "map highlight cycle");
            return MapHighlightTimingFile.Compile(document);
        }
    }
}

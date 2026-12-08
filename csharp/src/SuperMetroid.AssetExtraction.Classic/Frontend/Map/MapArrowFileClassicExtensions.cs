using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="MapArrowFile"/> only the classic game's installation uses.</summary>
public static partial class MapArrowFileClassicExtensions
{
    extension(MapArrowFile)
    {
        /// <summary>Loads and validates the four directional map-arrow visuals.</summary>
        /// <param name="json">Caller-owned stream containing the map-arrow document.</param>
        /// <returns>The validated directional visuals.</returns>
        /// <exception cref="InvalidDataException">The JSON, schema version, direction set or anchors are invalid.</exception>
        public static MapArrowPresentation Read(Stream json)
        {
            MapArrowDocument document;
            try { document = JsonAssetDocument.Read<MapArrowDocument>(json, ArtworkJson.Options); }
            catch (JsonException error) { throw new InvalidDataException("Invalid map arrow JSON.", error); }
            return MapArrowFile.Compile(document);
        }

        /// <summary>Writes a map-arrow presentation document as JSON.</summary>
        /// <param name="json">Caller-owned destination stream.</param>
        /// <param name="document">The document to serialize.</param>
        public static void Write(Stream json, MapArrowDocument document)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.MapArrowDocument>(ArtworkJson.Options));
            json.Write(bytes);
        }
    }
}

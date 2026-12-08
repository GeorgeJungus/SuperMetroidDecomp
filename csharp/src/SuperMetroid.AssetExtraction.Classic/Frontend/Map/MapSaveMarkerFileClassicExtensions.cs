using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="MapSaveMarkerFile"/> only the classic game's installation uses.</summary>
public static partial class MapSaveMarkerFileClassicExtensions
{
    extension(MapSaveMarkerFile)
    {
        /// <summary>Loads all 34 supported save/elevator marker anchors, validating the complete identity set and coordinate bounds; the installed anchors are the only source (#1596).</summary>
        /// <param name="json">Caller-owned stream containing the editable save-marker JSON document.</param>
        /// <returns>A drawing-only layout with independently editable X/Y coordinates.</returns>
        /// <exception cref="InvalidDataException">The JSON, schema version, marker identities, or coordinates are invalid.</exception>
        public static MapSaveMarkerPositions Read(Stream json)
        {
            MapSaveMarkerDocument document;
            try { document = JsonAssetDocument.Read<MapSaveMarkerDocument>(json, ArtworkJson.Options); }
            catch (JsonException error) { throw new InvalidDataException("Invalid save marker layout JSON.", error); }
            return MapSaveMarkerFile.Compile(document);
        }

        /// <summary>Serializes the complete marker document as UTF-8 JSON to the destination.</summary>
        /// <param name="json">Caller-owned destination stream.</param>
        /// <param name="document">Complete editable marker layout to serialize.</param>
        public static void Write(Stream json, MapSaveMarkerDocument document)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.MapSaveMarkerDocument>(ArtworkJson.Options));
            json.Write(bytes);
        }
    }
}

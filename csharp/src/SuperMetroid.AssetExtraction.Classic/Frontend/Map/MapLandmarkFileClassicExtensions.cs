using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Progression;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="MapLandmarkFile"/> only the classic game's installation uses.</summary>
public static partial class MapLandmarkFileClassicExtensions
{
    extension(MapLandmarkFile)
    {
        /// <summary>Loads the supported JSON schema, requiring every known landmark exactly once and non-null area-map anchors bounded by X=0..511 and Y=0..255.</summary>
        /// <param name="json">Caller-owned stream containing the editable landmark layout.</param>
        /// <returns>The validated layout with ordinal, case-sensitive landmark lookup.</returns>
        /// <exception cref="InvalidDataException">The JSON, schema version, marker set, or coordinates are invalid.</exception>
        public static MapLandmarkPositions Read(Stream json)
        {
            MapLandmarkDocument document;
            try { document = JsonAssetDocument.Read<MapLandmarkDocument>(json, ArtworkJson.Options); }
            catch (JsonException error) { throw new InvalidDataException("Invalid map landmark layout JSON.", error); }
            return MapLandmarkFile.Compile(document);
        }

        /// <summary>Serializes a landmark document using the map-presentation JSON options and writes it to the destination.</summary>
        /// <param name="json">Caller-owned destination stream for the UTF-8 JSON.</param>
        /// <param name="document">Landmark layout to serialize.</param>
        public static void Write(Stream json, MapLandmarkDocument document)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.MapLandmarkDocument>(ArtworkJson.Options));
            json.Write(bytes);
        }
    }
}

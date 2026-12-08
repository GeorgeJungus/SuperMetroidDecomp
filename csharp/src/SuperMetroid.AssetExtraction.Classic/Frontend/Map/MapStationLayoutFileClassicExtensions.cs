using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Progression;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="MapStationLayoutFile"/> only the classic game's installation uses.</summary>
public static partial class MapStationLayoutFileClassicExtensions
{
    extension(MapStationLayoutFile)
    {
        /// <summary>Loads and validates the editable drawing layout for every known map-station marker.</summary>
        /// <param name="json">The caller-owned stream containing the layout document.</param>
        /// <returns>The validated station-marker layout.</returns>
        /// <exception cref="InvalidDataException">The JSON, schema version, marker set, or coordinates are invalid.</exception>
        public static MapStationPositions Read(Stream json)
        {
            MapStationLayoutDocument document;
            try { document = JsonAssetDocument.Read<MapStationLayoutDocument>(json, ArtworkJson.Options); }
            catch (JsonException error) { throw new InvalidDataException("Invalid map station layout JSON.", error); }
            return MapStationLayoutFile.Compile(document);
        }

        /// <summary>Writes an editable map-station layout document as JSON.</summary>
        /// <param name="json">The caller-owned destination stream.</param>
        /// <param name="document">The station-marker layout to serialize.</param>
        public static void Write(Stream json, MapStationLayoutDocument document)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.MapStationLayoutDocument>(ArtworkJson.Options));
            json.Write(bytes);
        }
    }
}

using SuperMetroid.Core;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="WorldMapLabelFile"/> only the classic game's installation uses.</summary>
public static partial class WorldMapLabelFileClassicExtensions
{
    extension(WorldMapLabelFile)
    {
        /// <summary>Loads and validates label anchors for exactly the six Zebes world-map areas.</summary>
        /// <param name="json">Caller-owned stream containing a world-map label document.</param>
        /// <returns>The compiled cosmetic label layout.</returns>
        /// <exception cref="InvalidDataException">The JSON, schema version, area set, or anchors are invalid.</exception>
        public static WorldMapLabelPositions Read(Stream json)
        {
            WorldMapLabelDocument document;
            try { document = JsonAssetDocument.Read<WorldMapLabelDocument>(json, ArtworkJson.Options); }
            catch (JsonException error) { throw new InvalidDataException("Invalid world-map label layout JSON.", error); }
            return WorldMapLabelFile.Compile(document);
        }

        /// <summary>Writes a world-map label document as JSON.</summary>
        /// <param name="json">Destination stream.</param>
        /// <param name="document">Document to serialize.</param>
        public static void Write(Stream json, WorldMapLabelDocument document)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.WorldMapLabelDocument>(ArtworkJson.Options));
            json.Write(bytes);
        }
    }
}

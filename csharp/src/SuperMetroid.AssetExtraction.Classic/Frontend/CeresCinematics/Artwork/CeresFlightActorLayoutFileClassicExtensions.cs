using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

/// <summary>The members of <see cref="CeresFlightActorLayoutFile"/> only the classic game's installation uses.</summary>
public static partial class CeresFlightActorLayoutFileClassicExtensions
{
    extension(CeresFlightActorLayoutFile)
    {
        /// <summary>Loads the supported layout schema, requiring one placement for each of the five rear-view roles at signed screen-pixel starting coordinates.</summary>
        /// <param name="json">Readable JSON stream, left open after deserialization.</param>
        /// <returns>Validated starting visual placements without changing instruction programs, physical motion, or the front-view star field.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
        /// <exception cref="InvalidDataException">The JSON, schema version, actor count/order/identity, or coordinate range is invalid.</exception>
        public static CeresFlightActorPlacements Read(Stream json)
        {
            Ensure.NotNull(json);
            CeresFlightActorLayoutDocument document;
            try
            {
                document = JsonSerializer.Deserialize<CeresFlightActorLayoutDocument>(json, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork.CeresFlightActorLayoutDocument>(ArtworkJson.Options))
                    ?? throw new InvalidDataException("Ceres flight actor layout is null.");
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("Invalid Ceres flight actor layout JSON.", error);
            }
            return CeresFlightActorLayoutFile.Compile(document);
        }

        /// <summary>Serializes the editable layout as UTF-8 JSON and writes it to the destination.</summary>
        /// <param name="json">Destination stream, written at its current position and left open; existing trailing bytes are not truncated.</param>
        /// <param name="document">Supported-version document containing the five ordered actor placements.</param>
        /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
        public static void Write(Stream json, CeresFlightActorLayoutDocument document)
        {
            Ensure.NotNull(json);
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork.CeresFlightActorLayoutDocument>(ArtworkJson.Options));
            json.Write(bytes);
        }
    }
}

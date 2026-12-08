using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

/// <summary>The members of <see cref="CeresDestructionActorLayoutFile"/> only the classic game's installation uses.</summary>
public static partial class CeresDestructionActorLayoutFileClassicExtensions
{
    extension(CeresDestructionActorLayoutFile)
    {
        /// <summary>Loads the supported layout schema, requiring one placement for each of the three destruction roles at signed screen-pixel starting coordinates.</summary>
        /// <param name="json">Readable JSON stream, left open after deserialization.</param>
        /// <returns>Validated persistent-actor placements, without changing asteroid motion/wrap, vortex behavior, explosion spawn events, or later Zebes artwork.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
        /// <exception cref="InvalidDataException">The JSON, schema version, actor count/order/identity, or coordinate range is invalid.</exception>
        public static CeresDestructionActorPlacements Read(Stream json)
        {
            Ensure.NotNull(json);
            CeresDestructionActorLayoutDocument document;
            try
            {
                document = JsonSerializer.Deserialize<CeresDestructionActorLayoutDocument>(json, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork.CeresDestructionActorLayoutDocument>(ArtworkJson.Options))
                    ?? throw new InvalidDataException("Ceres destruction actor layout is null.");
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("Invalid Ceres destruction actor layout JSON.", error);
            }
            return CeresDestructionActorLayoutFile.Compile(document);
        }

        /// <summary>Serializes the selected destruction placements as UTF-8 JSON and writes them to the destination.</summary>
        /// <param name="json">Destination stream, written at its current position and left open; existing trailing bytes are not truncated.</param>
        /// <param name="document">Supported-version document containing the three ordered persistent-actor placements.</param>
        /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
        public static void Write(Stream json, CeresDestructionActorLayoutDocument document)
        {
            Ensure.NotNull(json);
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork.CeresDestructionActorLayoutDocument>(ArtworkJson.Options));
            json.Write(bytes);
        }
    }
}

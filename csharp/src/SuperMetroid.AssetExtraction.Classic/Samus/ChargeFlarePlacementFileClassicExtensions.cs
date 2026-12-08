using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="ChargeFlarePlacementFile"/> only the classic game's installation uses.</summary>
public static partial class ChargeFlarePlacementFileClassicExtensions
{
    extension(ChargeFlarePlacementFile)
    {
        /// <summary>Loads beam-charge flare placements, requiring the supported version and every standing, turning and running key while rejecting duplicate or unknown JSON properties.</summary>
        /// <param name="json">UTF-8 JSON stream containing signed 16-bit X/Y offsets for every direction in both modes.</param>
        /// <returns>The immutable beam-flare placement catalog; use <see cref="LoadGrapple"/> for Grapple's source contract.</returns>
        public static BeamFlarePlacements Load(Stream json) => new(ChargeFlarePlacementFile.Compile(ChargeFlarePlacementFile.Parse(json), ChargeFlareSource.Beam));

        /// <summary>Imports the Grapple placement resource: the ten named directions of each movement mode.</summary>
        /// <param name="json">UTF-8 JSON stream containing the twenty-key placement schema for Grapple flare origins.</param>
        /// <returns>The immutable placement catalog interpreted with Grapple's origin definitions.</returns>
        public static ChargeFlarePlacements LoadGrapple(Stream json) => ChargeFlarePlacementFile.CompileGrapple(ChargeFlarePlacementFile.Parse(json));

        /// <summary>Reads a placement document, rejecting duplicate or unknown properties and offsets outside a signed word.</summary>
        private static ChargeFlarePlacementDocument Parse(Stream json)
        {
            ChargeFlarePlacementDocument document;
            try
            {
                using var parsed = JsonDocument.Parse(json);
                ChargeFlarePlacementFile.ValidateUnique(parsed.RootElement);
                document = parsed.RootElement.Deserialize<ChargeFlarePlacementDocument>(global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.ChargeFlarePlacementDocument>(ChargeFlarePlacementFile.Options))
                    ?? throw new InvalidDataException("Missing charge-flare placement document.");
            }
            catch (JsonException error) { throw new InvalidDataException("Invalid charge-flare placement JSON.", error); }
            // Deserialization runs each offset's signed-word range check in its setter, so a document
            // holding an offset outside that range surfaces here as the setter's rejection.
            catch (ArgumentOutOfRangeException error)
            {
                throw new InvalidDataException("A charge-flare placement offset is outside the signed 16-bit range.", error);
            }
            return document;
        }

        /// <summary>Serializes a beam or Grapple placement document as indented camel-case UTF-8 JSON.</summary>
        /// <param name="document">Document containing every placement its flare is drawn at.</param>
        /// <returns>Placement JSON bytes.</returns>
        public static byte[] Write(ChargeFlarePlacementDocument document) => JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.ChargeFlarePlacementDocument>(ChargeFlarePlacementFile.Options));

        /// <summary>Rejects duplicate top-level or nested object keys before deserialization can overwrite them.</summary>
        private static void ValidateUnique(JsonElement element) =>
            JsonAssetDocument.RejectDuplicateProperties(element, StringComparer.Ordinal,
                name => new InvalidDataException("Duplicate charge-flare placement property."), DuplicatePropertyScope.OutsideArrays);
    }
}

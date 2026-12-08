using System.Text.Json;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Grapple;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="GrappleSwingFrameFile"/> only the classic game's installation uses.</summary>
public static partial class GrappleSwingFrameFileClassicExtensions
{
    extension(GrappleSwingFrameFile)
    {
        /// <summary>Loads the supported JSON schema, rejecting duplicate or unknown top-level properties and requiring exactly one displayed picture, the number 0..31 of the swing direction it was drawn for, for each of the 32 swing directions in direction order.</summary>
        /// <param name="json">UTF-8 JSON stream containing the complete swing-direction-to-displayed-frame mapping.</param>
        /// <returns>The immutable visual swing-frame catalog.</returns>
        public static InstalledGrappleSwingFrames Load(Stream json)
        {
            GrappleSwingFrameDocument document;
            try
            {
                using var parsed = JsonDocument.Parse(json);
                if (parsed.RootElement.ValueKind != JsonValueKind.Object) throw new InvalidDataException("Grapple swing frames require an object.");
                JsonAssetDocument.RejectDuplicateProperties(parsed.RootElement, StringComparer.Ordinal,
                    _ => new InvalidDataException("Duplicate Grapple swing-frame property."), DuplicatePropertyScope.OutsideArrays);
                document = parsed.RootElement.Deserialize<GrappleSwingFrameDocument>(global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.GrappleSwingFrameDocument>(GrappleSwingFrameFile.Options))
                    ?? throw new InvalidDataException("Missing Grapple swing frames.");
            }
            catch (JsonException error) { throw new InvalidDataException("Invalid Grapple swing-frame JSON.", error); }
            return GrappleSwingFrameFile.Compile(document);
        }

        /// <summary>Serializes a swing-frame document as indented camel-case UTF-8 JSON.</summary>
        /// <param name="document">Document containing the supported version and a valid orientation-frame selection for every swing direction.</param>
        /// <returns>JSON bytes suitable for the swing-frame asset file.</returns>
        public static byte[] Write(GrappleSwingFrameDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.GrappleSwingFrameDocument>(GrappleSwingFrameFile.Options));
    }
}

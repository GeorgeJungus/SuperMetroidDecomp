using System.Text.Json;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="HyperBeamFxColorFile"/> only the classic game's installation uses.</summary>
public static partial class HyperBeamFxColorFileClassicExtensions
{
    extension(HyperBeamFxColorFile)
    {
        /// <summary>Loads ten eight-color projectile palette rows, rejecting duplicate or unknown properties, unsupported versions, incorrect dimensions, and RGB5 channels outside 0..31; every installed colour is kept as installed.</summary>
        /// <param name="json">UTF-8 JSON stream containing the versioned projectile-color document.</param>
        /// <returns>The validated catalog used by the Hyper Beam palette-FX handler.</returns>
        public static InstalledHyperBeamFxColors Read(Stream json)
        {
            HyperBeamFxColorDocument document;
            try
            {
                using var parsed = JsonDocument.Parse(json);
                RejectDuplicates(parsed.RootElement);
                document = parsed.RootElement.Deserialize<HyperBeamFxColorDocument>(global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.HyperBeamFxColorDocument>(HyperBeamFxColorFile.Options))
                    ?? throw new InvalidDataException("Hyper Beam FX colors are null.");
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("Invalid Hyper Beam FX color JSON.", error);
            }

            return HyperBeamFxColorFile.Compile(document);
        }
    }

    /// <summary>Rejects duplicate palette properties before document deserialization.</summary>
    private static void RejectDuplicates(JsonElement value) =>
        JsonAssetDocument.RejectDuplicateProperties(value, StringComparer.Ordinal,
            name => new InvalidDataException("Duplicate Hyper Beam FX color property."));
}

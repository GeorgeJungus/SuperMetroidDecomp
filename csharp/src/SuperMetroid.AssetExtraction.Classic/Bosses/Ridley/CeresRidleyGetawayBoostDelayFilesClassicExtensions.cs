using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Rooms.Backgrounds;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Ridley.Artwork;
using static SuperMetroid.AssetExtraction.CartridgeTables.CeresSourceDefinitions.FloorAnimation;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley;

/// <summary>The members of <see cref="CeresRidleyGetawayBoostDelayFiles"/> only the classic game's installation uses.</summary>
public static partial class CeresRidleyGetawayBoostDelayFilesClassicExtensions
{
    extension(CeresRidleyGetawayBoostDelayFiles)
    {
        /// <summary>Loads the installed delays, rejecting unknown properties, another version or a misshapen frame.</summary>
        /// <param name="json">Caller-owned stream holding the delay document.</param>
        /// <returns>The validated delays.</returns>
        /// <exception cref="InvalidDataException">The document's schema, version or shape is invalid.</exception>
        public static CeresRidleyGetawayBoostDelays Read(Stream json)
        {
            Ensure.NotNull(json);
            CeresRidleyGetawayBoostDelayDocument document =
                JsonAssetDocument.Read(json, ClassicJson.Info<CeresRidleyGetawayBoostDelayDocument>(ArtworkJson.Options), "Ceres Ridley getaway boost delay");
            return CeresRidleyGetawayBoostDelayFiles.Compile(document);
        }

        /// <summary>Serializes the document as UTF-8 JSON.</summary>
        /// <param name="document">The complete delay document.</param>
        /// <returns>JSON bytes, without writing a file.</returns>
        public static byte[] Write(CeresRidleyGetawayBoostDelayDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Bosses.Ridley.CeresRidleyGetawayBoostDelayDocument>(ArtworkJson.Options));
    }
}

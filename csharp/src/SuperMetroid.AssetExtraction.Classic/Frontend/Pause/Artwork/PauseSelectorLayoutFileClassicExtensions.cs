using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.Core.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>The members of <see cref="PauseSelectorLayoutFile"/> only the classic game's installation uses.</summary>
public static partial class PauseSelectorLayoutFileClassicExtensions
{
    extension(PauseSelectorLayoutFile)
    {
        /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
        internal static byte[] Write(PauseSelectorLayoutDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Pause.Artwork.PauseSelectorLayoutDocument>(ArtworkJson.Options));

        /// <summary>Reads and validates the installed layout: the anchors, frame sequences and timing the game binds.</summary>
        /// <exception cref="InvalidDataException">The JSON, version, anchors, phases or timing are invalid.</exception>
        public static PauseSelectorPresentation Read(Stream json)
        {
            PauseSelectorLayoutDocument document;
            try { document = JsonAssetDocument.Read<PauseSelectorLayoutDocument>(json, ArtworkJson.Options); }
            catch (JsonException error) { throw new InvalidDataException("Invalid pause selector layout JSON.", error); }
            return PauseSelectorLayoutFile.Compile(document);
        }
    }
}

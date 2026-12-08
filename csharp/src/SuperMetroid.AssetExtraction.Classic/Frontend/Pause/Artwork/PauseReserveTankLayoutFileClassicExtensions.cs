using SuperMetroid.Core.Spatial;
using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.Core.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>The members of <see cref="PauseReserveTankLayoutFile"/> only the classic game's installation uses.</summary>
public static partial class PauseReserveTankLayoutFileClassicExtensions
{
    extension(PauseReserveTankLayoutFile)
    {
        /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
        internal static byte[] Write(PauseReserveTankLayoutDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Pause.Artwork.PauseReserveTankLayoutDocument>(ArtworkJson.Options));

        /// <summary>Reads and validates the installed layout: the anchors the game binds.</summary>
        /// <exception cref="InvalidDataException">The JSON, version or anchors are invalid.</exception>
        public static PauseReserveTankPresentation Read(Stream json)
        {
            PauseReserveTankLayoutDocument document;
            try { document = JsonAssetDocument.Read<PauseReserveTankLayoutDocument>(json, ArtworkJson.Options); }
            catch (JsonException error) { throw new InvalidDataException("Invalid reserve tank layout JSON.", error); }
            return PauseReserveTankLayoutFile.Compile(document);
        }
    }
}

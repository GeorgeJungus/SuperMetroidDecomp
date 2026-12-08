using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rendering;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.Core.Frontend.Title.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Title;

/// <summary>The members of <see cref="TitleGradientFile"/> only the classic game's installation uses.</summary>
public static partial class TitleGradientFileClassicExtensions
{
    extension(TitleGradientFile)
    {
        /// <summary>Validates all sixteen authored zoom variants and compiles their stops.</summary>
        /// <param name="json">UTF-8 JSON read from its current position to the end and left open for the caller.</param>
        /// <returns>An immutable presentation whose gradients do not retain the document's mutable arrays.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
        /// <exception cref="InvalidDataException">JSON is invalid or ambiguous, its version or variant count is wrong, or a variant's stops do not start on line 0, run top to bottom on the screen, hold colours on the game's fade scale written as <c>#rrggbb</c> and name a gradient blend.</exception>
        public static TitleGradientPresentation Read(Stream json)
        {
            TitleGradientDocument document;
            try
            {
                document = JsonAssetDocument.Read<TitleGradientDocument>(
                    json,
                    ArtworkJson.Options);
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("Invalid title gradient presentation JSON.", error);
            }
            return TitleGradientFile.Compile(document);
        }

        /// <summary>Serializes every gradient variant as UTF-8 JSON bytes.</summary>
        /// <param name="json">Destination stream written at its current position and left open; trailing bytes are not truncated.</param>
        /// <param name="document">Authored gradient whose mutable arrays are read for serialization, not retained by the writer.</param>
        public static void Write(Stream json, TitleGradientDocument document)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Title.Artwork.TitleGradientDocument>(ArtworkJson.Options));
            json.Write(bytes);
        }
    }
}

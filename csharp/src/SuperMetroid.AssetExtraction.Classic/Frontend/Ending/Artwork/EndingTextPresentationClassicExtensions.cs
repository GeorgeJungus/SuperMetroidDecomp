using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>The members of <see cref="EndingTextPresentation"/> only the classic game's installation uses.</summary>
public static partial class EndingTextPresentationClassicExtensions
{
    extension(EndingTextPresentation)
    {
        /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
        internal static byte[] WriteTypewriter(EndingTypewriterDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Ending.Artwork.EndingTypewriterDocument>(ArtworkJson.Options));

        /// <summary>
        /// Reads and validates the installed typewriter text (#1638): the characters the ending types, which the game binds. The
        /// panels and subtitle are import data the game never reads.
        /// </summary>
        /// <exception cref="InvalidDataException">The JSON, version, text lengths or glyphs are invalid.</exception>
        public static EndingTypewriterText ReadTypewriter(Stream json)
        {
            Ensure.NotNull(json);
            EndingTypewriterDocument document;
            try
            {
                document = JsonAssetDocument.Read<EndingTypewriterDocument>(json, ArtworkJson.Options);
            }
            catch (JsonException error) { throw new InvalidDataException("Invalid ending typewriter JSON.", error); }
            return EndingTextPresentation.CompileTypewriter(document);
        }
    }
}

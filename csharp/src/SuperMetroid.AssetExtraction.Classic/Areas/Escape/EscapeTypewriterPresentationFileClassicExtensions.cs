using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.Core.Escape.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>The members of <see cref="EscapeTypewriterPresentationFile"/> only the classic game's installation uses.</summary>
public static partial class EscapeTypewriterPresentationFileClassicExtensions
{
    extension(EscapeTypewriterPresentationFile)
    {
        /// <summary>Loads the two editable escape-warning messages and validates their character alphabet and tile placement.</summary>
        /// <param name="json">Non-null caller-owned readable JSON stream, consumed from its current position without being disposed.</param>
        /// <returns>The Ceres and Zebes messages, each holding its lines as the document holds them.</returns>
        /// <remarks>Requires at least one line per message, with one through 32 characters per line drawn from space, uppercase A-Z, and exclamation mark, each line starting at a pixel of its layer from which the whole line stays inside the layer. Typewriter delay, glyph art, audio cadence, and escape behavior remain compiled.</remarks>
        /// <exception cref="InvalidDataException">The JSON, schema version, message set, line contents, or line placement is invalid.</exception>
        public static EscapeTypewriterPresentation Load(Stream json)
        {
            EscapeTypewriterDocument document;
            try
            {
                document = JsonAssetDocument.Read<EscapeTypewriterDocument>(json, ArtworkJson.Options);
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("Invalid escape typewriter JSON.", error);
            }
            return EscapeTypewriterPresentationFile.Compile(document);
        }
    }
}

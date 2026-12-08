using SuperMetroid.Core;
using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Spatial;
using System.Text.Json;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>The members of <see cref="EscapeTypewriterExtractor"/> only the classic game's installation uses.</summary>
internal static partial class EscapeTypewriterExtractorClassicExtensions
{
    extension(EscapeTypewriterExtractor)
    {
        /// <summary>Serializes both warning programs and writes their UTF-8 document bytes to the destination.</summary>
        /// <param name="output">Non-null caller-owned writable stream, written at its current position without being disposed.</param>
        /// <param name="document">Selected programs to serialize.</param>
        internal static void Write(Stream output, EscapeTypewriterDocument document) =>
            output.Write(JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Areas.Escape.EscapeTypewriterDocument>(ArtworkJson.Options)));
    }
}

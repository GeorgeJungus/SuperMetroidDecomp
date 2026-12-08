using SuperMetroid.Core.Escape.Artwork;
using System.Text.Json;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>The members of <see cref="EscapeTimerPresentationExtractor"/> only the classic game's installation uses.</summary>
public static partial class EscapeTimerPresentationExtractorClassicExtensions
{
    extension(EscapeTimerPresentationExtractor)
    {
        /// <summary>Serializes a timer document and writes its UTF-8 JSON bytes.</summary>
        /// <param name="output">Destination stream written at its current position and left open; existing trailing bytes are not truncated.</param>
        /// <param name="document">Authored layout whose collections are read for serialization, not retained by the writer.</param>
        public static void Write(Stream output, EscapeTimerPresentationDocument document)
        {
            output.Write(JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Areas.Escape.EscapeTimerPresentationDocument>(ArtworkJson.Options)));
        }
    }
}

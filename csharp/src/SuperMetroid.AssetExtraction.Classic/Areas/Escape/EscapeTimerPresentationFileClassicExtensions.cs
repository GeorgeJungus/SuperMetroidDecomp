using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.Core.Escape.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>The members of <see cref="EscapeTimerPresentationFile"/> only the classic game's installation uses.</summary>
public static partial class EscapeTimerPresentationFileClassicExtensions
{
    extension(EscapeTimerPresentationFile)
    {
        /// <summary>Validates an authored timer layout.</summary>
        /// <param name="json">UTF-8 JSON read from the current position to the end; the caller retains ownership of the stream.</param>
        /// <returns>A presentation holding every installed anchor and the installed digit spacing.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
        /// <exception cref="InvalidDataException">JSON is malformed, of another revision, or has missing or out-of-range anchors or spacing.</exception>
        public static EscapeTimerPresentation Load(Stream json)
        {
            EscapeTimerPresentationDocument document;
            try
            {
                document = JsonAssetDocument.Read<EscapeTimerPresentationDocument>(json,
                    ArtworkJson.Options);
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("Invalid escape timer presentation JSON.", error);
            }
            return EscapeTimerPresentationFile.Compile(document);
        }
    }
}

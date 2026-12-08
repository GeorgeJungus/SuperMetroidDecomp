using System.Text.Json;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>The members of <see cref="IntroNarrationFile"/> only the classic game's installation uses.</summary>
public static partial class IntroNarrationFileClassicExtensions
{
    extension(IntroNarrationFile)
    {
        /// <summary>Loads and validates the exact six-page opening-narration document.</summary>
        /// <param name="json">Caller-owned stream containing the narration document.</param>
        /// <returns>The validated narration.</returns>
        /// <exception cref="InvalidDataException">The JSON, version, page set, rows, widths or glyphs are invalid.</exception>
        public static IntroNarrationPresentation Read(Stream json)
        {
            Ensure.NotNull(json);
            byte[] source;
            using (var buffer = new MemoryStream())
            {
                json.CopyTo(buffer);
                source = buffer.ToArray();
            }

            IntroNarrationDocument document;
            try
            {
                document = JsonAssetDocument.Read<IntroNarrationDocument>(
                    source, ArtworkJson.Options);
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("Invalid opening-narration JSON.", error);
            }
            return IntroNarrationFile.Compile(document);
        }

        /// <summary>Writes an opening-narration document as JSON.</summary>
        /// <param name="output">Caller-owned destination stream.</param>
        /// <param name="document">The narration document to serialize.</param>
        public static void Write(Stream output, IntroNarrationDocument document)
        {
            Ensure.NotNull(output);
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Intro.Artwork.IntroNarrationDocument>(ArtworkJson.Options));
            output.Write(bytes);
        }
    }
}

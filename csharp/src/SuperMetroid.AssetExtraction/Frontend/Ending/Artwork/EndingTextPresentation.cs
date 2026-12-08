using System.Security.Cryptography;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>Editable, bounded post-credit labels with cinematic behavior kept in code.</summary>
public sealed partial class EndingTextPresentation
{
    /// <summary>The installed result panel's tiles, with the installed producer label written in.</summary>
    private readonly BackgroundTile[] resultPanel;
    /// <summary>Compiled large-font copyright tiles returned by the panel builder.</summary>
    private readonly BackgroundTile[] copyrightPanel;
    /// <summary>The installed Japanese subtitle's tiles.</summary>
    private readonly BackgroundTile[] japaneseSubtitle;

    /// <summary>Retains the installed panels.</summary>
    private EndingTextPresentation(
        BackgroundTile[] resultPanel,
        BackgroundTile[] copyrightPanel,
        BackgroundTile[] japaneseSubtitle)
    {
        this.resultPanel = resultPanel;
        this.copyrightPanel = copyrightPanel;
        this.japaneseSubtitle = [.. japaneseSubtitle];
    }
    /// <summary>Builds fresh 9-by-32 row-major tiles for the result credits: the installed panel of native panel $8C:DC9B with the installed producer label.</summary>
    public BackgroundTile[] BuildResultPanel() => resultPanel.ToArray();
    /// <summary>Returns fresh 2-by-32 row-major tiles containing the configured large year and company labels in the layout of native panel $8C:DEDB.</summary>
    public BackgroundTile[] BuildCopyrightPanel() => copyrightPanel.ToArray();
    /// <summary>Gets the installed 2-by-32 Japanese subtitle tiles corresponding to $8C:DF5B.</summary>
    public SubtitleSequence JapaneseSubtitle => new(this);

    /// <summary>The installed subtitle cells.</summary>
    public readonly partial struct SubtitleSequence : IReadOnlyList<BackgroundTile>
    {
        /// <summary>Presentation whose installed subtitle supplies this view.</summary>
        private readonly EndingTextPresentation owner;
        /// <summary>Creates a read-only view of the presentation's resolved Japanese subtitle cells.</summary>
        internal SubtitleSequence(EndingTextPresentation owner) => this.owner = owner;
        /// <summary>Number of row-major subtitle tiles: two rows of 32 cells.</summary>
        public int Count => EndingTextLayoutDefinitions.SubtitleCellCount;
        /// <summary>Gets the installed tile at a zero-based row-major index from 0 through 63.</summary>
        public BackgroundTile this[int index] => (uint)index < (uint)Count
            ? owner.japaneseSubtitle[index]
            : throw new ArgumentOutOfRangeException(nameof(index));
        /// <summary>Enumerates the resolved tiles from the first row's left edge through the second row's right edge.</summary>
        public IEnumerator<BackgroundTile> GetEnumerator()
        {
            for (int cell = 0; cell < Count; cell++) yield return this[cell];
        }
        /// <summary>Enumerates resolved subtitle tiles through the non-generic collection interface.</summary>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>The installed typewriter text's revision (#1638).</summary>
    public const int TypewriterVersion = 1;

    /// <summary>The installed typewriter text: the part of the ending's text document the game binds.</summary>
    /// <exception cref="InvalidDataException">The artwork document does not decode.</exception>
    internal static EndingTypewriterDocument TypewriterDocument(EndingTextDocument document)
    {
        return new EndingTypewriterDocument
        {
            Version = TypewriterVersion, PercentageHeading = document.PercentageHeading, PercentageDetail = document.PercentageDetail,
            FinalMessage = document.FinalMessage,
        };
    }

    /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
    internal static byte[] WriteTypewriter(EndingTypewriterDocument document) =>
        JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.AssetExtractionJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Ending.Artwork.EndingTypewriterDocument>(ArtworkJson.Options));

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
        return CompileTypewriter(document);
    }

    /// <summary>Compiles a parsed document, as <see cref="ReadTypewriter"/> does after parsing.</summary>
    internal static EndingTypewriterText CompileTypewriter(EndingTypewriterDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != TypewriterVersion)
            throw new InvalidDataException($"Ending typewriter text requires version {TypewriterVersion}.");
        return new([.. Percentage(document.PercentageHeading, document.PercentageDetail)], [.. Final(document.FinalMessage)]);
    }

    /// <summary>The item-percentage characters, compiled from the heading and detail labels.</summary>
    /// <exception cref="InvalidDataException">A label's length or glyphs are invalid.</exception>
    private static EndingTextCharacter[] Percentage(string heading, string detail) =>
    [
        .. Compile(heading, EndingTextDefinitions.PercentageHeading, "percentage heading"),
        .. Compile(detail, EndingTextDefinitions.PercentageDetail, "percentage detail"),
    ];

    /// <summary>The final message's characters, compiled from its label.</summary>
    /// <exception cref="InvalidDataException">The label's length or glyphs are invalid.</exception>
    private static EndingTextCharacter[] Final(string finalMessage) => Compile(finalMessage, EndingTextDefinitions.FinalMessage, "final message");

    /// <summary>
    /// Validates the ending text document, compiling its bounded panel labels and keeping the result and subtitle tiles,
    /// without importing cinematic timers or instructions. The typewriter text is installed on its own
    /// (<see cref="WriteTypewriter"/>) and validated where the game reads it (<see cref="ReadTypewriter"/>).
    /// </summary>
    /// <param name="document">The document.</param>
    /// <returns>A presentation with validated dimensions and glyphs.</returns>
    /// <exception cref="InvalidDataException">The version, template dimensions, panel label lengths, or supported glyphs are invalid.</exception>
    internal static EndingTextPresentation Compile(EndingTextDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != EndingTextDefinitions.Version ||
            document.ResultPanel is null ||
            document.ResultPanel.Template is null ||
            document.ResultPanel.Template.Length != EndingTextDefinitions.ResultPanelRows * EndingTextDefinitions.TilemapWidth ||
            document.JapaneseSubtitle is null ||
            document.JapaneseSubtitle.Length != EndingTextDefinitions.JapaneseSubtitleRows * EndingTextDefinitions.TilemapWidth)
        {
            throw new InvalidDataException($"Ending text requires version {EndingTextDefinitions.Version} and exact result/subtitle template dimensions.");
        }

        BackgroundTile[] result = [.. document.ResultPanel.Template];
        Array.Fill(result, EndingTextDefinitions.ResultBlankTile,
            EndingTextDefinitions.ResultProducedBy.Row * EndingTextDefinitions.TilemapWidth +
                EndingTextDefinitions.ResultProducedBy.Column,
            EndingTextDefinitions.ResultProducedBy.Width);
        Apply(result, document.ResultPanel.Text, EndingTextDefinitions.ResultProducedBy,
            EndingTextDefinitions.ResultPanelRows, "result panel");
        var copyright = Enumerable.Repeat(EndingTextDefinitions.LargeBlankTile,
            EndingTextDefinitions.CopyrightRows * EndingTextDefinitions.TilemapWidth).ToArray();
        Apply(copyright, document.CopyrightYear, EndingTextDefinitions.CopyrightYear,
            EndingTextDefinitions.CopyrightRows, "copyright year");
        Apply(copyright, document.CopyrightCompany, EndingTextDefinitions.CopyrightCompany,
            EndingTextDefinitions.CopyrightRows, "copyright company");
        return new(result, copyright, document.JapaneseSubtitle);
    }

    /// <summary>Compiles a bounded label into its target tilemap, including the lower row of large glyphs.</summary>
    private static void Apply(BackgroundTile[] target, string text,
        EndingTextRegionDefinition region, int rows, string identity)
    {
        EndingTextCharacter[] characters = Compile(text, region, identity);
        foreach (EndingTextCharacter character in characters)
        {
            int index = character.Row * EndingTextDefinitions.TilemapWidth + character.Column;
            if ((uint)index >= target.Length || character.Row >= rows)
                throw new InvalidDataException($"Ending {identity} exceeds its bounded tilemap.");
            target[index] = EndingTextGlyphs.CompileGlyph(character.Character, character.Style);
            if (IsLarge(character.Style))
                target[index + EndingTextDefinitions.TilemapWidth] = EndingTextGlyphs.CompileGlyph(character.Character, character.Style, bottom: true);
        }
    }

    /// <summary>Whether <paramref name="style"/>'s glyphs are two rows tall.</summary>
    public static bool IsLarge(EndingTextStyle style) => style is EndingTextStyle.CopyrightLarge or EndingTextStyle.FinalLarge;

    /// <summary>Validates label length and glyph support, then places each glyph within the specified region.</summary>
    private static EndingTextCharacter[] Compile(string text,
        EndingTextRegionDefinition region, string identity)
    {
        if (string.IsNullOrEmpty(text) || text.Length > region.Width)
            throw new InvalidDataException($"Ending {identity} must contain 1 through {region.Width} characters.");
        var result = new EndingTextCharacter[text.Length];
        for (int index = 0; index < text.Length; index++)
        {
            char glyph = text[index];
            try
            {
                _ = EndingTextGlyphs.CompileGlyph(glyph, region.Style);
                if (IsLarge(region.Style))
                    _ = EndingTextGlyphs.CompileGlyph(glyph, region.Style, bottom: true);
                result[index] = new(region.Row, region.Column + index, region.Style, glyph);
            }
            catch (ArgumentOutOfRangeException error)
            {
                throw new InvalidDataException($"Ending {identity} contains an unsupported glyph.", error);
            }
        }
        return result;
    }
}

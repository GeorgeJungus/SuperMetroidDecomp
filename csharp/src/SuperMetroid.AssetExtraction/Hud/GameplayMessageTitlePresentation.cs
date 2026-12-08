using System.Collections.Frozen;
using System.Security.Cryptography;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>
/// Editable UTF-8 titles for the cartridge's one-row gameplay message boxes.
/// Message timing, input handling and item identity remain compiled behavior.
/// </summary>
public sealed partial class GameplayMessageTitlePresentation
{
    /// <summary>Validated one-row text and palette keyed by the supported gameplay message identities.</summary>
    private readonly Dictionary<GameplayMessageId, CompiledTitle> titles;

    /// <summary>Retains copied title and border data plus the source document's byte identity.</summary>
    private GameplayMessageTitlePresentation(
        Dictionary<GameplayMessageId, CompiledTitle> titles,
        BackgroundTile[] border)
    {
        this.titles = titles;
        Border = border;
    }

    /// <summary>Thirty-two tiles copied to both outer rows of every built message.</summary>
    private BackgroundTile[] Border { get; }

    /// <summary>Reports whether this catalog owns the message's one-row title; large item panels and separate notices are not owned here.</summary>
    /// <param name="messageId">Message identity to query without constructing a tilemap.</param>
    /// <returns>True for the fifteen supported one-row item and status titles.</returns>
    public bool Contains(GameplayMessageId messageId) => titles.ContainsKey(messageId);

    /// <summary>Builds the complete three-row message tilemap without cartridge reads.</summary>
    /// <param name="messageId">Supported one-row message whose installed title and palette are selected.</param>
    /// <returns>A new caller-owned 96-tile message in 32-column row-major order, with the same supplied border above and below its title row.</returns>
    /// <remarks>The title is centered within columns 6..24, rounding its starting column down when padding is uneven. Six left and seven right outer cells remain transparent.</remarks>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="messageId"/> is not owned by this title catalog.</exception>
    public BackgroundTile[] Build(GameplayMessageId messageId)
    {
        if (!titles.TryGetValue(messageId, out CompiledTitle? title))
            throw new ArgumentOutOfRangeException(nameof(messageId), messageId,
                "The gameplay-message title catalog does not own this message.");

        var result = new BackgroundTile[GameplayMessageTitleDefinitions.TilemapWords];
        Border.CopyTo(result, 0);
        Border.CopyTo(result, GameplayMessageTilemapDefinitions.TilemapWidth * 2);
        Span<BackgroundTile> content = result.AsSpan(
            GameplayMessageTilemapDefinitions.TilemapWidth,
            GameplayMessageTilemapDefinitions.TilemapWidth);
        content[..GameplayMessageTitleDefinitions.OuterLeftColumns].Fill(
            GameplayMessageTitleDefinitions.TransparentTile);
        content[^GameplayMessageTitleDefinitions.OuterRightColumns..].Fill(
            GameplayMessageTitleDefinitions.TransparentTile);
        Span<BackgroundTile> visible = content.Slice(
            GameplayMessageTitleDefinitions.OuterLeftColumns,
            GameplayMessageTitleDefinitions.VisibleColumns);
        visible.Fill(CompileGlyph(' ', title.Palette));
        int start = (visible.Length - title.Text.Length) / 2;
        for (int index = 0; index < title.Text.Length; index++)
            visible[start + index] = CompileGlyph(title.Text[index], title.Palette);
        return result;
    }

    /// <summary>Validates the complete one-row message set and retains independent border tiles and title data for later tilemap construction.</summary>
    /// <param name="document">The document.</param>
    /// <returns>An immutable presentation that does not retain the document's mutable title dictionary or border-cell array.</returns>
    /// <exception cref="InvalidDataException">JSON is invalid or ambiguous, its version, message set or border width is wrong, or a title is empty, too wide, uses unsupported glyphs or has an invalid palette.</exception>
    internal static GameplayMessageTitlePresentation Compile(GameplayMessageTitleDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != GameplayMessageTitleDefinitions.Version ||
            document.Border is null ||
            document.Border.Length != GameplayMessageTilemapDefinitions.TilemapWidth ||
            document.Titles is null)
        {
            throw new InvalidDataException(
                $"Gameplay-message titles require version {GameplayMessageTitleDefinitions.Version}, one 32-cell border and every named one-row title.");
        }

        string[] expected = GameplayMessageTitleDefinitions.MessageIds
            .SelectToArray(static id => GameplayMessageIdKeys.Installed.Of(id));
        if (document.Titles.Count != expected.Length ||
            expected.Any(name => !document.Titles.ContainsKey(name)))
        {
            throw new InvalidDataException(
                "Gameplay-message title JSON must contain the exact supported message-name set.");
        }

        var compiled = new Dictionary<GameplayMessageId, CompiledTitle>();
        foreach (GameplayMessageId id in GameplayMessageTitleDefinitions.MessageIds)
        {
            GameplayMessageTitle value = document.Titles[GameplayMessageIdKeys.Installed.Of(id)]
                ?? throw new InvalidDataException($"Gameplay-message title {id} is null.");
            if (string.IsNullOrEmpty(value.Text) ||
                value.Text.Length > GameplayMessageTitleDefinitions.VisibleColumns ||
                value.Text.Any(static character => !GameplayMessageGlyphs.IsSupportedGlyph(character)) ||
                (uint)value.Palette >= 8)
            {
                throw new InvalidDataException(
                    $"Gameplay-message title {id} has unsupported text, width or palette.");
            }
            compiled.Add(id, new(value.Text, value.Palette));
        }

        return new(compiled, [.. document.Border]);
    }

    /// <summary>The tile showing a supported title character in <paramref name="palette"/>, in the upper priority tier.</summary>
    internal static BackgroundTile CompileGlyph(char character, int palette) =>
        new(GlyphTile(character), palette, highPriority: true);

    /// <summary>The title tile that draws a supported character.</summary>
    private static int GlyphTile(char character) =>
        GameplayMessageTitleDefinitions.PunctuationTiles.TryGetValue(character, out int punctuation) ? punctuation
        : character is >= 'A' and <= 'Z' ? GameplayMessageTitleDefinitions.FirstLetterTile + character - 'A'
        : throw new InvalidDataException($"Gameplay-message title glyph U+{(int)character:X4} is not supported.");

    /// <summary>Recovers a supported title character from the tile <paramref name="cell"/> shows.</summary>
    internal static char DecodeGlyph(BackgroundTile cell) =>
        GlyphsByTile.TryGetValue(cell.Tile, out char character)
            ? character
            : throw new InvalidDataException($"Tile {cell.Tile} is not a gameplay-message title glyph.");

    /// <summary>Every character a title can show.</summary>
    private const string TitleAlphabet = " -.?ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    /// <summary>Each title character keyed by the tile <see cref="GlyphTile"/> draws it with.</summary>
    private static readonly FrozenDictionary<int, char> GlyphsByTile =
        TitleAlphabet.ToFrozenDictionary(GlyphTile, character => character);

    /// <summary>Validated title text and palette retained independently of the mutable JSON document.</summary>
    private sealed partial record CompiledTitle(string Text, int Palette);
}

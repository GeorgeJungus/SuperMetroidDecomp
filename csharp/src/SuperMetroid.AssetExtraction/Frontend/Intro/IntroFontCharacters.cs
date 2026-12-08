using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>
/// The installed opening-narration font as the import pipeline reads it (#1409): the 144 glyph tiles compiled to SNES
/// two-bit planar characters, which the intro font tile sheet composes from.
/// </summary>
public sealed partial class IntroFontCharacters
{
    /// <summary>Required number of indexed PNG colors.</summary>
    public const int ColorCount = 4;

    /// <summary>Number of glyph tiles in each atlas row.</summary>
    public const int TilesPerRow = 16;

    /// <summary>Required PNG width in pixels.</summary>
    public const int Width = TilesPerRow * IntroFontAtlasFormat.TileSize;

    /// <summary>Required PNG height in pixels.</summary>
    public const int Height = IntroFontAtlasFormat.TileCount / TilesPerRow * IntroFontAtlasFormat.TileSize;

    /// <summary>The installed font's planar characters.</summary>
    private readonly byte[] characters;

    /// <summary>Retains the installed font's planar characters.</summary>
    /// <param name="characters">The font's planar characters.</param>
    internal IntroFontCharacters(byte[] characters) => this.characters = characters;

    /// <summary>Gets the 2,304-byte SNES two-bit planar characters of all 144 narration glyph tiles.</summary>
    public ReadOnlyMemory<byte> Characters => characters;
}

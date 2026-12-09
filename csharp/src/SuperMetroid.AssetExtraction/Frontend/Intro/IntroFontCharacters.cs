using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>
/// The installed opening-narration font as the import pipeline reads it (#1409): the 144 glyph tiles compiled to SNES
/// two-bit planar characters, which the intro font tile sheet composes from.
/// </summary>
public sealed partial class IntroFontCharacters
{
    /// <summary>The installed font's planar characters.</summary>
    private readonly byte[] characters;

    /// <summary>Retains the installed font's planar characters.</summary>
    /// <param name="characters">The font's planar characters.</param>
    internal IntroFontCharacters(byte[] characters) => this.characters = characters;

    /// <summary>Gets the 2,304-byte SNES two-bit planar characters of all 144 narration glyph tiles.</summary>
    public ReadOnlyMemory<byte> Characters => characters;
}

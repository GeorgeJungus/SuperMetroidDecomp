using SuperMetroid.Core.Frontend.GameOver.Artwork;
using SuperMetroid.Core.Frontend.Menus;

namespace SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;

/// <summary>
/// File names of the installed game-over layout (<c>FileName</c>) and of the import-data artwork document
/// (<c>ArtworkFileName</c>), and the artwork document's sprite and palette names.
/// </summary>
public static partial class GameOverPresentationFormat
{
    /// <summary>Supported game-over presentation JSON schema version.</summary>
    public const int Version = 1;
    /// <summary>The colours in each Baby palette phase.</summary>
    public const int BabyPaletteColorCount = 16;

    /// <summary>Required Baby, egg, and cursor frame identities in schema order.</summary>
    private static readonly string[] spriteNames =
    [
        "Baby.Closed", "Baby.Middle", "Baby.Open", GameOverPresentationDefinitions.EggFrame,
        .. MenuMissileFrames.Names,
    ];

    /// <summary>Required idle and crying Baby color phases in schema order.</summary>
    private static readonly string[] paletteNames = [.. GameOverBabyPaletteNames.InSchemaOrder];

    /// <summary>Read-only view of the required composition identities: three Baby frames, egg, then the missile's pictures.</summary>
    public static ReadOnlySpan<string> SpriteNames => spriteNames;
    /// <summary>Read-only view of four required Baby palette identities in idle, closed-cry, middle-cry, and open-cry order.</summary>
    public static ReadOnlySpan<string> BabyPaletteNames => paletteNames;
}

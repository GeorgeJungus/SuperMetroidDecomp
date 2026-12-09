using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Grapple tile ownership and the pinned $9B:C342/C346 endpoint/angle selection tables.</summary>
public static partial class GrappleTileDefinitions
{
    /// <summary>OBJ character $20, where `$9B:BFA5` uploads the endpoint character; the four rope characters follow it.</summary>
    public const int FirstCharacter = 32;
    /// <summary>Installed tile identity for horizontal rope segments.</summary>
    internal const InstalledArtworkId Horizontal = InstalledArtworkId.GrappleHorizontalSegmentTiles;
    /// <summary>Installed tile identity for diagonal rope segments.</summary>
    internal const InstalledArtworkId Diagonal = InstalledArtworkId.GrappleDiagonalSegmentTiles;
    /// <summary>Installed tile identity for vertical rope segments.</summary>
    internal const InstalledArtworkId Vertical = InstalledArtworkId.GrappleVerticalSegmentTiles;
    /// <summary>
    /// $9A:8200/8A00/9200 Tiles_GrappleBeam groups; only endpoint and segment-owned characters are extracted: the four
    /// endpoint transfers, one character each, then the horizontal, diagonal and vertical segments, four characters each,
    /// as atlas offsets and byte counts in native upload order.
    /// </summary>
    public static IReadOnlyList<GrappleTileTransfer> Transfers { get; } =
    [
        new(InstalledArtworkId.GrapplePointFirstTiles, 0, 32),
        new(InstalledArtworkId.GrapplePointSecondTiles, 32, 32),
        new(InstalledArtworkId.GrapplePointThirdTiles, 64, 32),
        new(InstalledArtworkId.GrapplePointFourthTiles, 96, 32),
        new(Horizontal, 128, 128),
        new(Diagonal, 256, 128),
        new(Vertical, 384, 128),
    ];
}

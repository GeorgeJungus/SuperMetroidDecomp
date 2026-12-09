
namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Installed artwork content by name (#1422): the characters, or the tilemap row, an <see cref="ArtworkId"/>
/// names in the installation. The import pipeline composes pictures from it; saved state carries the names, never the
/// content.
/// </summary>
public interface IArtworkContent
{
    /// <summary>The complete installed content <paramref name="artwork"/> names.</summary>
    /// <param name="artwork">The installed artwork.</param>
    ReadOnlyMemory<byte> Resolve(ArtworkId artwork);
}

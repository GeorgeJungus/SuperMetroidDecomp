namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>
/// Stable filenames of Kraid's body and head layouts and room background. All are import data (#1636, #1638): only the
/// import composes Kraid's body sheet from them, and the installation holds the pictures it composes.
/// </summary>
public static partial class KraidBackgroundArtworkFormat
{
    /// <summary>Import-data JSON filename of the 32-by-11 head tilemap the import names by <paramref name="importKey"/> (<see cref="KraidHeadTilemapFormat.ImportKey"/>).</summary>
    internal static string HeadFileName(string importKey) => $"kraid-head-{importKey}.json";
}

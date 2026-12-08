using SuperMetroid.Core;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>On-disk names of the seven area maps and the cells their map stations reveal.</summary>
public static partial class AreaMapCatalogFormat
{
    /// <summary>Bundled authored reveal mask: logical row-major cell indexes, not SRAM offsets or editable engine code.</summary>
    public const string StationRevealFile = "station-reveal.json";
    /// <summary>Builds the extracted JSON filename from a validated retail area identity: its installed key in lower case.</summary>
    /// <param name="area">One of the seven retail area identities.</param>
    /// <returns>The area's installed key in lower case followed by <c>.json</c>, without a directory.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not a retail area identity.</exception>
    public static string FileName(AreaId area)
    {
        return AreaIdKeys.Installed.Of(area).ToLowerInvariant() + ".json";
    }
}

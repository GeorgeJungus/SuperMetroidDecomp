using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads and writes the installed map-station marker drawing layout.</summary>
public static partial class MapStationLayoutFile
{
    /// <summary>The station families in the order the layout lists them; the extractor writes them in this order too (#2567).</summary>
    internal static readonly MapStationKind[] KindOrder = [MapStationKind.Missile, MapStationKind.Energy, MapStationKind.Map];

    /// <summary>Every compiled station marker in missile, energy, then map order: the complete marker set an editable layout must hold.</summary>
    internal static IEnumerable<MapStationDiscoveryRule> Markers =>
        KindOrder.SelectMany(kind => AreaIds.All.SelectMany(area => MapStationDiscoveryRules.Get(area, kind)));

    /// <summary>Compiles a parsed document, as <see cref="Read"/> does after parsing.</summary>
    internal static MapStationPositions Compile(MapStationLayoutDocument document)
    {
        Ensure.NotNull(document);
        var rules = Markers.ToArray();
        if (document.Version != MapStationLayoutFormat.Version || document.Markers is null || document.Markers.Count != rules.Length)
            throw new InvalidDataException("Map station layout requires version 1 and every known marker exactly once.");
        foreach (var rule in rules)
            if (!document.Markers.TryGetValue(rule.Id, out var point) || point.X is < 0 or > 511 || point.Y is < 0 or > 255)
                throw new InvalidDataException($"Map station {rule.Id} requires X=0..511 and Y=0..255.");
        return new(new(document.Markers, StringComparer.Ordinal));
    }
}

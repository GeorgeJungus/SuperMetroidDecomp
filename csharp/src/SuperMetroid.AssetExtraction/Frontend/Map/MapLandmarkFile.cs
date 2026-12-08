using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads and writes the installed boss, elevator and gunship landmark anchors.</summary>
public static partial class MapLandmarkFile
{
    /// <summary>Enumerates every published boss, elevator, and gunship landmark identity the document must hold.</summary>
    /// <returns>All landmark IDs in area order, each area's boss markers before its elevator labels.</returns>
    internal static IEnumerable<string> Ids()
    {
        foreach (AreaId area in AreaIds.All)
        {
            foreach (MapBossMarker marker in MapLandmarks.BossMarkers(area)) yield return marker.Id;
            if (AreaIds.IsZebes(area, out ZebesArea zebes))
                foreach (var label in MapLandmarks.Elevators(zebes)) yield return label.Id;
        }
        yield return MapLandmarkDefinitions.Gunship;
    }

    /// <summary>Compiles a parsed document, as <see cref="Read"/> does after parsing.</summary>
    internal static MapLandmarkPositions Compile(MapLandmarkDocument document)
    {
        Ensure.NotNull(document);
        var ids = Ids().ToArray();
        if (document.Version != MapLandmarkFormat.Version || document.Markers is null || document.Markers.Count != ids.Length)
            throw new InvalidDataException($"Map landmarks require version {MapLandmarkFormat.Version} and every known marker.");
        foreach (string id in ids)
            if (!document.Markers.TryGetValue(id, out var point) || point.X is < 0 or > 511 || point.Y is < 0 or > 255)
                throw new InvalidDataException($"Map landmark {id} requires X=0..511 and Y=0..255.");
        return new(new(document.Markers, StringComparer.Ordinal));
    }
}

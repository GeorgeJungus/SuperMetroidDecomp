using SuperMetroid.Core;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Map.Artwork;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The codec of an area's editable map presentation document (#1466, #1513): each cell's kind, sloped-hallway piece and
/// edges, by name, read into the <see cref="MapCell"/>s the game shows. Exploration rules are supplied separately and never
/// come from the document.
/// </summary>
public static partial class AreaMapPresentationFile
{

    /// <summary>The cells <paramref name="map"/> shows, in row-major order.</summary>
    internal static MapCell[] Cells(IAreaMapView map)
    {
        Ensure.NotNull(map);
        var cells = new MapCell[AreaMapSize.WidthInMapTiles * AreaMapSize.HeightInMapTiles];
        for (int y = 0; y < AreaMapSize.HeightInMapTiles; y++)
        for (int x = 0; x < AreaMapSize.WidthInMapTiles; x++)
        {
            var cell = new Position16<MapTiles>(checked((ushort)x), checked((ushort)y));
            cells[AreaMapSize.Extent.RowMajorIndex(cell)] = map.Cell(cell);
        }
        return cells;
    }

    /// <summary>
    /// An area's cells under its stock exploration rules: the rules the cells are decoded under, with the cells
    /// <paramref name="stationCells"/> a map station reveals.
    /// </summary>
    internal static AreaMapPresentationAsset Stock(MapCell[] cells, AreaId area, IReadOnlySet<int> stationCells)
    {
        var baseline = new AreaMapPresentationAsset(cells, new AreaMapDecodeRules(area));
        return new AreaMapPresentationAsset(cells, new AreaMapStockRules(baseline, stationCells));
    }
}

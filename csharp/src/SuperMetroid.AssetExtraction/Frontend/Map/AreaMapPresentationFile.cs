using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Map.Artwork;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The codec of an area's editable map presentation document (#1466, #1513): each cell's kind, sloped-hallway piece and
/// edges, by name, read into the <see cref="MapCell"/>s the game shows. Exploration rules are supplied separately and never
/// come from the document.
/// </summary>
public static partial class AreaMapPresentationFile
{
    /// <summary>Reads an area's cells, in row-major order, without ROM reads or writable file operations.</summary>
    /// <param name="json">The area's presentation document.</param>
    /// <param name="area">The area the document must be for.</param>
    /// <exception cref="InvalidDataException">The document is malformed, for another area, or names an undefined kind, slope or edge.</exception>
    internal static MapCell[] ReadCells(Stream json, AreaId area)
    {
        Ensure.NotNull(json);
        MapPresentationDocument document;
        try
        {
            document = JsonAssetDocument.Read<MapPresentationDocument>(json, ArtworkJson.Options);
        }
        catch (JsonException error)
        {
            throw new InvalidDataException($"Invalid map presentation JSON: {error.Message}", error);
        }
        if (document.Version != MapPresentationFormat.Version || document.Area != AreaIdKeys.Installed.Of(area))
            throw new InvalidDataException($"Map presentation requires version {MapPresentationFormat.Version} and area {area}.");
        int count = AreaMapSize.WidthInMapTiles * AreaMapSize.HeightInMapTiles;
        if (document.Cells is null || document.Cells.Length != count)
            throw new InvalidDataException($"Map presentation requires exactly {count} cells in 64-column row order.");
        var cells = new MapCell[count];
        for (int i = 0; i < count; i++)
        {
            AreaMapDocumentCell? cell = document.Cells[i];
            if (cell is null || !Enum.IsDefined(cell.Kind) || !Enum.IsDefined(cell.Slope) || !Enum.IsDefined(cell.Top) ||
                !Enum.IsDefined(cell.Bottom) || !Enum.IsDefined(cell.Left) || !Enum.IsDefined(cell.Right))
                throw new InvalidDataException($"Map presentation cell ({i % AreaMapSize.WidthInMapTiles},{i / AreaMapSize.WidthInMapTiles}) names an undefined kind, slope or edge.");
            cells[i] = new MapCell(cell.Kind, new MapCellEdges(cell.Top, cell.Bottom, cell.Left, cell.Right), cell.Slope);
        }
        return cells;
    }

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

    /// <summary>Importer entrypoint: writes presentation only, never source addresses or gameplay rules.</summary>
    /// <param name="json">The destination document stream.</param>
    /// <param name="map">The area map whose cells are written.</param>
    public static void Write(Stream json, IAreaMapView map)
    {
        Ensure.NotNull(json);
        JsonSerializer.Serialize(json, new MapPresentationDocument
        {
            Version = MapPresentationFormat.Version, Area = AreaIdKeys.Installed.Of(map.Area),
            Cells = [.. Cells(map).Select(shown => new AreaMapDocumentCell
            {
                Kind = shown.Kind, Slope = shown.Slope,
                Top = shown.Edges.Top, Bottom = shown.Edges.Bottom, Left = shown.Edges.Left, Right = shown.Edges.Right,
            })],
        }, global::SuperMetroid.AssetExtraction.AssetExtractionJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Map.MapPresentationDocument>(ArtworkJson.Options));
    }
}

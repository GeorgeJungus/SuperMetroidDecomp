using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// Immutable compiled map-screen pages authored as named JSON tile grids: the world map's foreground and each area's
/// background and room frame. Only the import reads them; it pictures each page once (#1467).
/// </summary>
public sealed partial class MapScreenPresentation
{
    /// <summary>Validated named map pages, each 1024 placed tiles in 32-column row order.</summary>
    private readonly Dictionary<MapScreenPageId, BackgroundTile[]> pages;
    /// <summary>Takes ownership of the compiled pages after load-time validation.</summary>
    private MapScreenPresentation(Dictionary<MapScreenPageId, BackgroundTile[]> pages) => this.pages = pages;

    /// <summary>The named page's tiles, row by row.</summary>
    internal ReadOnlySpan<BackgroundTile> Page(MapScreenPageId page) => pages[page];
    /// <summary>Loads and validates the complete set of named map-screen pages from JSON.</summary>
    internal static MapScreenPresentation Compile(MapScreenDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != MapScreenDefinitions.Version || document.Pages is null || document.Pages.Count != MapScreenDefinitions.PageCount)
            throw new InvalidDataException("Map screens require version 1 and all thirteen named pages.");
        var pages = new Dictionary<MapScreenPageId, BackgroundTile[]>();
        foreach (var definition in MapScreens.Pages())
        {
            if (!document.Pages.TryGetValue(definition.Id.Name, out var cells) || cells is null || cells.Length != MapScreenDefinitions.PageCells)
                throw new InvalidDataException($"Map-screen {definition.Id.Name} requires 1024 cells in 32-column row order.");
            var tiles = new BackgroundTile[MapScreenDefinitions.PageCells];
            for (int index = 0; index < cells.Length; index++)
            {
                tiles[index] = cells[index].Placement(definition.TileColumns, definition.TileCount / definition.TileColumns,
                    $"Map-screen {definition.Id.Name} cell {index}");
            }
            pages.Add(definition.Id, tiles);
        }
        return new(pages);
    }
}

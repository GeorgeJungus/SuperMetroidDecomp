using System.Text.Json;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// Complete authored pause backdrops, including area lettering, kept as installed (#1615): every area's 1024 cells and
/// the button page's 512 cells.
/// </summary>
public sealed partial class PauseBackdropPresentation
{
    /// <summary>Every area's installed backdrop.</summary>
    private readonly IReadOnlyDictionary<AreaId, BackgroundTile[]> areas;
    /// <summary>The installed button page.</summary>
    private readonly BackgroundTile[] buttons;
    /// <summary>Retains the complete installed backdrops and button page.</summary>
    private PauseBackdropPresentation(IReadOnlyDictionary<AreaId, BackgroundTile[]> areas, BackgroundTile[] buttons)
    { this.areas = areas; this.buttons = buttons; }

    /// <summary>Materializes the selected 32-by-16 button/foreground image without caching or modifying the presentation.</summary>
    /// <returns>A new caller-owned array of 512 tiles in row-major order, which the import pictures the button page from.</returns>
    public BackgroundTile[] CreateButtonTilemap() => (BackgroundTile[])buttons.Clone();

    /// <summary>Copies the selected area's complete 32-by-32 backdrop cells, including its authored area lettering, into the import's page buffer for picturing.</summary>
    /// <param name="destination">The import's page buffer; tiles outside the 32-by-32 image remain unchanged.</param>
    /// <param name="area">Retail area whose installed backdrop is selected; the native Ceres label is COLONY.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="area"/> is not a retail area.</exception>
    public void LoadTo(Span<BackgroundTile> destination, AreaId area)
    {
        var selected = areas[area];
        Ensure.BetweenInclusive(PauseBackdropDefinitions.Cells, int.MaxValue, destination.Length);
        selected.AsSpan().CopyTo(destination);
    }

    /// <summary>Validates all seven authored area pages and the separate button page and keeps them whole.</summary>
    /// <param name="document">The document.</param>
    /// <returns>An immutable selection of backdrop and button artwork that does not retain the document's mutable dictionaries or arrays.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
    /// <exception cref="InvalidDataException">JSON is invalid or ambiguous, the version or area/page counts are wrong, or a cell has an invalid atlas, coordinate or palette.</exception>
    internal static PauseBackdropPresentation Compile(PauseBackdropDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != PauseBackdropDefinitions.Version || document.Areas is null || document.Areas.Count != AreaIds.All.Count)
            throw new InvalidDataException("Pause backdrops require version 1 and all seven named areas.");
        var areas = new Dictionary<AreaId, BackgroundTile[]>();
        foreach (AreaId area in AreaIds.All)
        {
            if (!document.Areas.TryGetValue(AreaIdKeys.Installed.Of(area), out var cells) || cells is null || cells.Length != PauseBackdropDefinitions.Cells)
                throw new InvalidDataException($"Pause backdrop {area} requires 1024 cells in 32-column row order.");
            areas.Add(area, PauseTileGrid.Compile(cells, area.ToString()));
        }
        if (document.Buttons is null || document.Buttons.Length != PauseBackdropDefinitions.ButtonCells)
            throw new InvalidDataException("Pause buttons require 512 cells in 32-column row order.");
        return FromTilemaps(areas, PauseTileGrid.Compile(document.Buttons, "Buttons"));
    }

    /// <summary>
    /// Builds the presentation from compiled tilemaps (one 1024-cell page per area, plus the 512-cell button page), keeping
    /// every tile.
    /// </summary>
    internal static PauseBackdropPresentation FromTilemaps(Dictionary<AreaId, BackgroundTile[]> areaTilemaps, BackgroundTile[] buttonTilemap)
    {
        Ensure.NotNull(areaTilemaps);
        Ensure.NotNull(buttonTilemap);
        if (areaTilemaps.Count != AreaIds.All.Count)
            throw new InvalidDataException("Pause backdrops require one tilemap per area.");
        if (buttonTilemap.Length != PauseBackdropDefinitions.ButtonCells)
            throw new InvalidDataException("Pause buttons require 512 cells.");
        var areas = new Dictionary<AreaId, BackgroundTile[]>();
        foreach (AreaId area in AreaIds.All)
        {
            BackgroundTile[] tilemap = areaTilemaps.GetValueOrDefault(area) ?? throw new InvalidDataException($"Pause backdrop {area} is missing.");
            if (tilemap.Length != PauseBackdropDefinitions.Cells)
                throw new InvalidDataException($"Pause backdrop {area} requires 1024 cells.");
            areas.Add(area, (BackgroundTile[])tilemap.Clone());
        }
        return new(areas, (BackgroundTile[])buttonTilemap.Clone());
    }
}

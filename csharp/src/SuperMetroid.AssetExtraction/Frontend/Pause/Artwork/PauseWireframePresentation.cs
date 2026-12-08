using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// Immutable wireframe artwork, which the import reads to picture the equipment page (#1615): every variant's 136 cells.
/// It cannot change which equipment selects a visual.
/// </summary>
public sealed partial class PauseWireframePresentation
{
    /// <summary>Four named equipment wireframe variants' cells as the import reads them, in eight-column row order.</summary>
    private readonly Dictionary<PauseWireframe, BackgroundTile[]> frames;
    /// <summary>Stores the validated variants without changing equipment selection rules.</summary>
    private PauseWireframePresentation(Dictionary<PauseWireframe, BackgroundTile[]> frames) => this.frames = frames;

    /// <summary>Patches the selected eight-column, seventeen-row wireframe into the equipment page at tile (12, 7), matching native <c>EquipmentScreen_WriteSamusWireframeTilemap</c> at <c>$82:B20C</c>; leaves all other cells untouched and does not choose the inventory variant or queue VRAM.</summary>
    /// <param name="equipmentPage">Complete 32-by-32 equipment page.</param>
    /// <param name="wireframe">One of the four compiled Power/Varia and regular/Hi-Jump visual variants.</param>
    public void ApplyTo(Span<BackgroundTile> equipmentPage, PauseWireframe wireframe)
    {
        if (!frames.TryGetValue(wireframe, out BackgroundTile[]? source)) throw new ArgumentOutOfRangeException(nameof(wireframe));
        Ensure.LengthEqual(equipmentPage, PauseWireframeDefinitions.PageTiles);
        for (int row = 0; row < PauseWireframeDefinitions.Rows; row++)
            source.AsSpan(row * PauseWireframeDefinitions.Columns, PauseWireframeDefinitions.Columns)
                .CopyTo(equipmentPage[(PauseWireframeDefinitions.FirstPageTile + row * PauseWireframeDefinitions.PageColumns)..]);
    }

    /// <summary>Loads all four named wireframe variants at the supported version, requiring 136 row-major cells per variant and validating each cell's atlas, tile coordinates, and palette before compiling native tilemap words.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The immutable wireframe presentation holding every cell the import reads.</returns>
    internal static PauseWireframePresentation Compile(PauseWireframeDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != PauseWireframeDefinitions.Version || document.Frames is null || document.Frames.Count != PauseWireframeDefinitions.Count)
            throw new InvalidDataException("Pause wireframes require version 1 and all four named frames.");
        var frames = new Dictionary<PauseWireframe, BackgroundTile[]>();
        foreach (PauseWireframe wireframe in PauseWireframe.All)
        {
            string key = PauseWireframeKeys.Of(wireframe);
            if (!document.Frames.TryGetValue(key, out var cells) || cells is null || cells.Length != PauseWireframeDefinitions.Cells)
                throw new InvalidDataException($"Pause wireframe {key} requires 136 cells in eight-column row order.");
            frames.Add(wireframe, PauseTileGrid.Compile(cells, key));
        }
        return new(frames);
    }
}

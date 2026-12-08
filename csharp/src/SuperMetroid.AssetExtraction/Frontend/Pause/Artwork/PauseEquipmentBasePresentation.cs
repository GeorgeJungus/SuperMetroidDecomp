using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// Editable equipment-page base art, independent of live inventory and reserve patches, kept as installed (#1615): all
/// 1024 cells.
/// </summary>
public sealed partial class PauseEquipmentBasePresentation
{
    /// <summary>The installed page's every cell, in row-major order.</summary>
    private readonly BackgroundTile[] tilemap;
    /// <summary>Keeps every installed cell.</summary>
    private PauseEquipmentBasePresentation(BackgroundTile[] tilemap) => this.tilemap = tilemap;

    /// <summary>The complete installed 32-by-32 tilemap.</summary>
    /// <returns>A new caller-owned 1024-tile tilemap in row-major order.</returns>
    public BackgroundTile[] CreateTilemap() => (BackgroundTile[])tilemap.Clone();

    /// <summary>Loads and validates all 1024 editable equipment-page base cells.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The presentation holding every installed cell.</returns>
    /// <exception cref="InvalidDataException">The JSON, version, cell count, or tile references are invalid.</exception>
    internal static PauseEquipmentBasePresentation Compile(PauseEquipmentBaseDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != PauseEquipmentBaseDefinitions.Version || document.Cells is null ||
            document.Cells.Length != PauseEquipmentBaseDefinitions.Cells)
            throw new InvalidDataException("Pause equipment base requires version 1 and 1024 cells in 32-column row order.");
        return new(PauseTileGrid.Compile(document.Cells, "EquipmentBase"));
    }
}

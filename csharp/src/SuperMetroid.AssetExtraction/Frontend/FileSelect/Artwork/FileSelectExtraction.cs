namespace SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;

/// <summary>
/// The two file-select documents the extraction writes (#1638): the layout the game binds, which is installed, and the
/// artwork the import composes the file-select pictures from, which is import data.
/// </summary>
/// <param name="Layout">The layout document.</param>
/// <param name="Artwork">The artwork document.</param>
public sealed partial record FileSelectExtraction(FileSelectLayoutDocument Layout, FileSelectArtworkDocument Artwork);

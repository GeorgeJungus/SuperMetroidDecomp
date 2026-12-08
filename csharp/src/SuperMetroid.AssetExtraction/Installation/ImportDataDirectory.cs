namespace SuperMetroid.AssetExtraction.Installation;

/// <summary>
/// Where the audio component keeps the cartridge's sound streams and samples while it renders its clips: beside the
/// component's own directory, under the staging directory's <see cref="GameInstallationLayout.ImportDataDirectoryName"/>
/// child, which the component deletes once its clips are rendered. Nothing the game loads reads it.
/// </summary>
public static partial class ImportDataDirectory
{
    /// <summary>
    /// The import-data directory of the component whose directory is <paramref name="componentDirectory"/>:
    /// <c>&lt;content&gt;/import-data/&lt;component&gt;</c> for <c>&lt;content&gt;/&lt;component&gt;</c>.
    /// </summary>
    /// <param name="componentDirectory">The component's directory under the staging (or extracted content) directory.</param>
    /// <exception cref="ArgumentException">The directory is empty or has no content directory above it.</exception>
    public static string Of(string componentDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(componentDirectory);
        string component = Path.TrimEndingDirectorySeparator(Path.GetFullPath(componentDirectory));
        string content = Path.GetDirectoryName(component)
            ?? throw new ArgumentException($"Component directory {componentDirectory} has no content directory above it.", nameof(componentDirectory));
        return Path.Combine(content, GameInstallationLayout.ImportDataDirectoryName, Path.GetFileName(component));
    }

    /// <summary>
    /// Deletes the import-data directory beside the component whose directory is <paramref name="componentDirectory"/>,
    /// with every component's data in it: the audio component, the only one that keeps any, deletes it once its clips are
    /// rendered, so an installation never holds it.
    /// </summary>
    /// <exception cref="ArgumentException">The directory is empty or has no content directory above it.</exception>
    /// <exception cref="DirectoryNotFoundException">No import data was kept.</exception>
    public static void Delete(string componentDirectory) =>
        Directory.Delete(Path.GetDirectoryName(Of(componentDirectory))!, recursive: true);
}

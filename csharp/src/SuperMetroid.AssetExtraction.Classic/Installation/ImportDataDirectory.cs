namespace SuperMetroid.AssetExtraction.Installation;

/// <summary>
/// Where the audio's import data, the cartridge's sound streams and samples, is written for developers to inspect: beside
/// the audio directory, under its parent's <see cref="GameInstallationLayout.ImportDataDirectoryName"/> child. Nothing
/// the game loads reads it, and no installation holds it.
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
}

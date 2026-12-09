using Engine.Core;

namespace Game.Sprites;

/// <summary>
/// The sprites of Samus the player has imported (#4757): each a folder in the sprites folder of the player's files
/// (<see cref="PlayerFiles"/>), named for the sheet it was made from, whose files are laid over the assets while it is
/// chosen (<see cref="Engine.Content.ContentLibrary.ReplaceFrom"/>). A folder is a sprite once its colours file is
/// written, the last of what an import writes.
/// </summary>
public static class SamusSprites
{
    /// <summary>The full path of the sprites folder, made if it is not there.</summary>
    public static string FolderPath()
    {
        string folder = PlayerFiles.PathOf("sprites");
        Directory.CreateDirectory(folder);
        return folder;
    }

    /// <summary>The folder of the sprite named <paramref name="name"/>.</summary>
    public static string FolderOf(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return Path.Combine(FolderPath(), name);
    }

    /// <summary>Every sprite's name, in order.</summary>
    public static IReadOnlyList<string> All() =>
        [.. Directory.EnumerateDirectories(FolderPath())
            .Where(folder => File.Exists(Path.Combine(folder, SamusSpriteImport.ColoursFile.Replace('/', Path.DirectorySeparatorChar))))
            .Select(Path.GetFileName).OfType<string>()
            .Order(StringComparer.OrdinalIgnoreCase)];

    /// <summary>The name a sprite made from the sheet at <paramref name="file"/> is given: the sheet's file name, without its kind.</summary>
    public static string NameOf(string file)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        string name = Path.GetFileNameWithoutExtension(Uri.UnescapeDataString(file[(file.LastIndexOfAny(['/', '\\']) + 1)..]));
        return name.Length > 0 ? name : throw new ArgumentException($"The sheet \"{file}\" has no name to give its sprite.");
    }
}

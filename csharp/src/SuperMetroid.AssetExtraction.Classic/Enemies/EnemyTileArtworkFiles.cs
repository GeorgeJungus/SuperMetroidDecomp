using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Bosses.Crocomire;
using SuperMetroid.AssetExtraction.Bosses.Torizo;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.World.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Enemies;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Buffers.Binary;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Areas.Tourian.Artwork;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.AssetExtraction.Assets;
using SuperMetroid.AssetExtraction.Escape.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Botwoon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Crocomire.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Draygon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Kraid.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Phantoon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Bosses.SporeSpawn.Artwork;
using SuperMetroid.AssetExtraction.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Kraid;
using SuperMetroid.Core.Bosses.Kraid;
using SuperMetroid.Core.Bosses.Crocomire.Artwork;
namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Extracts every retail room-enemy graphics sheet (#1636): the characters and tile pages, and the enemy, boss and area
/// colour documents only the import pre-colours sheets from (#1637), go to the component's import data
/// (<see cref="SuperMetroid.AssetExtraction.Installation.ImportDataDirectory"/>), which the sheets compose from and the
/// installer deletes before it publishes. So do the boss layouts and the enemy compositions only the import composes the
/// body and enemy sheets from (#1638), whose entries are the original's packed placements; the installation holds the
/// pictures they compose and the enemy frames' display bindings. So does the manifest of all of them, keyed by the
/// cartridge's enemy headers (#1693). The game reads only the documents it binds, the frames' displays and Kraid's eye
/// colours (<see cref="Load"/>), which are installed, and the player edits them in place.
/// </summary>
public static partial class EnemyTileArtworkFiles
{
    /// <summary>
    /// Installs what the game binds of the enemies' artwork (#1636): every frame's display (#1638) and Kraid's eye colours,
    /// which it works with alone (#1637). The artwork itself only composes the enemy sheets, which read it decoded.
    /// </summary>
    internal static void Extract(DecodedCartridge cartridge, string directory)
    {
        Ensure.NotNull(cartridge);
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        Directory.CreateDirectory(directory);
        File.WriteAllBytes(Path.Combine(directory, EnemyFrameDisplayFiles.FileName), EnemyFrameDisplayFiles.Extract());
        File.WriteAllBytes(Path.Combine(directory, KraidEyeColourFile.FileName),
            KraidEyeColourFile.Write(cartridge.EnemyArtwork.Bosses.KraidColors.Eyes()));
    }

    /// <summary>
    /// Reads what the game binds from the installed documents (#1636): every frame's display (#1638) and Kraid's eye colours
    /// (#1637), with the identity of the documents the directory holds. It opens no manifest (#1693), character page or
    /// colour document only the import reads; the installation holds none.
    /// </summary>
    /// <param name="directory">The installed enemy directory.</param>
    /// <exception cref="InvalidDataException">An installed document is invalid.</exception>
    public static InstalledEnemyArtwork Load(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        return new(FrameDisplays(directory).Displays(), KraidEyes(directory),
            SelectedPresentationHash.Create("enemy-directory-v2", content =>
            {
                // Every installed document, framed by name in name order: the directory holds no character page (#1636).
                foreach (string path in Directory.EnumerateFiles(directory).Order(StringComparer.Ordinal))
                    content.Append(Path.GetFileName(path), File.ReadAllBytes(path));
            }));
    }

    /// <summary>
    /// The installed display bindings of every enemy frame in <paramref name="directory"/> (#1638), which the game reads and
    /// the enemy sheets' frames are named from.
    /// </summary>
    /// <exception cref="InvalidDataException">A binding is invalid.</exception>
    internal static InstalledEnemyFrameDisplays FrameDisplays(string directory)
    {
        try
        {
            return EnemyFrameDisplayFiles.Load(new MemoryStream(
                File.ReadAllBytes(Path.Combine(directory, EnemyFrameDisplayFiles.FileName)), writable: false));
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException(
                $"Invalid enemy display bindings in {directory}: {error.Message}",
                error);
        }
    }

    /// <summary>Kraid's installed eye colours in <paramref name="directory"/>, which gameplay's eye glow reads back (#1512, #1637).</summary>
    /// <exception cref="InvalidDataException">The installed file is invalid.</exception>
    private static KraidEyeColours KraidEyes(string directory)
    {
        string path = Path.Combine(directory, KraidEyeColourFile.FileName);
        try
        {
            return KraidEyeColourFile.Read(new MemoryStream(File.ReadAllBytes(path), writable: false));
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"Invalid Kraid eye colour file {path}: {error.Message}", error);
        }
    }
}

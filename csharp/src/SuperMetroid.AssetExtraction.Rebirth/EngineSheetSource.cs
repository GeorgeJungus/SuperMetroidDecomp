using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Installation;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The sheets the Godot game's pictures are cut from, as the cartridge's decoded parts compose them: each family of
/// sheets composed as it is first asked for, each sheet its manifest and its pixels and maps.
/// </summary>
internal sealed partial class EngineSheetSource
{
    /// <summary>Each family's sheets by name, composed by whichever thread first asks.</summary>
    private readonly Dictionary<string, Lazy<Dictionary<string, InstalledSheet>>> _families;

    /// <summary>The frame rectangles of each sheet that show anything, found by whichever thread first asks.</summary>
    private readonly ConcurrentDictionary<(string Family, string Sheet), Lazy<HashSet<FrameRectangle>>> _shown = new();

    /// <summary>The sheets composed from <paramref name="cartridge"/>'s decoded parts.</summary>
    internal EngineSheetSource(DecodedCartridge cartridge)
    {
        _families = new(StringComparer.Ordinal)
        {
            [GameInstallationLayout.SpriteSheetDirectoryName] = Family(() => cartridge.SpriteSheets),
            [GameInstallationLayout.RoomBlockSheetDirectoryName] = Family(() => cartridge.RoomBlockSheets.Sheets),
            [GameInstallationLayout.BossBodySheetDirectoryName] = Family(() => cartridge.BossBodySheets.Sheets),
            [GameInstallationLayout.EnemySheetDirectoryName] = Family(() =>
                [.. cartridge.EnemySheets.Sheets.Select(sheet => new NamedInstalledSheet(sheet.Key, sheet.Value))]),
        };
    }

    /// <summary>A family's sheets by name, once they are composed.</summary>
    private static Lazy<Dictionary<string, InstalledSheet>> Family(Func<IReadOnlyList<NamedInstalledSheet>> sheets) =>
        new(() => sheets().ToDictionary(sheet => sheet.Name, sheet => sheet.Sheet, StringComparer.Ordinal));

    /// <summary>The sheets of <paramref name="family"/>.</summary>
    /// <exception cref="InvalidDataException">There is no such family.</exception>
    private Dictionary<string, InstalledSheet> SheetsOf(string family) => _families.TryGetValue(family, out Lazy<Dictionary<string, InstalledSheet>>? sheets)
        ? sheets.Value
        : throw new InvalidDataException($"There is no family of sheets {family}.");

    /// <summary>The sheet of a family named <paramref name="sheet"/>.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    private InstalledSheet Sheet(string family, string sheet) => SheetsOf(family).TryGetValue(sheet, out InstalledSheet? found)
        ? found
        : throw new InvalidDataException($"The installation has no sheet {sheet} in {family}.");

    /// <summary>The manifest of a sheet, where the family has one of that name.</summary>
    internal bool TryGetValue((string Family, string Sheet) key, [NotNullWhen(true)] out InstalledSheetDocument? document)
    {
        document = SheetsOf(key.Family).TryGetValue(key.Sheet, out InstalledSheet? found) ? found.Manifest : null;
        return document is not null;
    }

    /// <summary>The manifest of a sheet.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    internal InstalledSheetDocument this[(string Family, string Sheet) key] => Sheet(key.Family, key.Sheet).Manifest;

    /// <summary>Whether a family has a sheet of that name.</summary>
    internal bool ContainsKey((string Family, string Sheet) key) => SheetsOf(key.Family).ContainsKey(key.Sheet);

    /// <summary>The names of a family's sheets.</summary>
    internal IEnumerable<string> Names(string family) => SheetsOf(family).Keys;

    /// <summary>A sheet's whole image: its pixels, with its recolour regions and blending where it has them.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    internal SpriteImagePixels Image(string family, string sheet) => Sheet(family, sheet).Pixels;

    /// <summary>Whether one of a sheet's frames shows anything (<see cref="InstalledSheet.Shows"/>).</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    internal bool Shows(string family, string sheet, InstalledSheetFrameDocument frame) =>
        _shown.GetOrAdd((family, sheet), key => new Lazy<HashSet<FrameRectangle>>(() =>
        {
            InstalledSheet installed = Sheet(key.Family, key.Sheet);
            return [.. installed.Manifest.Frames.Values.Select(placed => new FrameRectangle(placed.Corner, placed.Size)).Where(installed.Shows)];
        })).Value.Contains(new FrameRectangle(frame.Corner, frame.Size));
}

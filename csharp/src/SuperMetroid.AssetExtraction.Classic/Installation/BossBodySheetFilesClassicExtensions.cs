using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.BossBodies;

namespace SuperMetroid.AssetExtraction.Installation;

/// <summary>The members of <see cref="BossBodySheetFiles"/> only the classic game's installation uses.</summary>
public static partial class BossBodySheetFilesClassicExtensions
{
    extension(BossBodySheetFiles)
    {
        /// <summary>
        /// Writes the manifest and dissolve maps of <paramref name="family"/> and gives its sheets as the installation holds
        /// them, which <see cref="Load"/> reads once the picture store has written them (#1635).
        /// </summary>
        /// <param name="family">The composed sheets.</param>
        /// <param name="directory">The family's directory, created if absent.</param>
        internal static InstalledSheetFamily Write(BossBodySheetFiles.ComposedFamily family, string directory)
        {
            Ensure.NotNull(family);
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(Path.Combine(directory, BossBodySheetFiles.ManifestFileName), JsonSerializer.SerializeToUtf8Bytes(family.Manifest, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Installation.BossBodySheetFiles.Manifest>(BossBodySheetFiles.JsonOptions)));
            string content = BossBodySheetFiles.ContentOf(directory);
            Directory.CreateDirectory(Path.Combine(content, GameInstallationLayout.DissolveMapDirectoryName));
            File.WriteAllBytes(BossBodyDissolveMapFile.PathIn(content), BossBodyDissolveMapFile.Encode(family.Dissolves));
            return new InstalledSheetFamily(directory, family.Sheets);
        }

        /// <summary>Loads every boss's body sheet from the installed files, its pictures from the picture store.</summary>
        /// <exception cref="InvalidDataException">The manifest, a sheet manifest or the picture store is invalid, or a boss has no sheet.</exception>
        public static BossBodySheets Load(string directory) => new(BossBodySheetFiles.LoadEach(directory));

        /// <summary>Loads the body sheet of each boss the files hold, which may be fewer than every boss.</summary>
        /// <exception cref="InvalidDataException">The manifest, an image or a frame manifest is invalid.</exception>
        internal static IReadOnlyList<BossBodySheet> LoadEach(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            string manifestPath = Path.Combine(directory, BossBodySheetFiles.ManifestFileName);
            BossBodySheetFiles.Manifest manifest = JsonSerializer.Deserialize<BossBodySheetFiles.Manifest>(File.ReadAllBytes(manifestPath), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Installation.BossBodySheetFiles.Manifest>(BossBodySheetFiles.JsonOptions))
                ?? throw new InvalidDataException($"Boss body manifest {manifestPath} is empty.");
            if (manifest.Version != BossBodySheetFiles.ManifestVersion)
                throw new InvalidDataException($"Boss body manifest {manifestPath} is not revision {BossBodySheetFiles.ManifestVersion}.");
            SpriteSheetStore store = SpriteSheetStore.Open(directory);
            string dissolveMapsPath = BossBodyDissolveMapFile.PathIn(BossBodySheetFiles.ContentOf(directory));
            Dictionary<string, PictureDissolve> dissolves = BossBodyDissolveMapFile.Decode(File.ReadAllBytes(dissolveMapsPath), dissolveMapsPath);
            return [.. manifest.Sheets.Select(entry =>
            {
                BossBodyOwner owner = BossBodyOwnerKeys.Installed.TryParse(entry.Key, out BossBodyOwner parsed) ? parsed
                    : throw new InvalidDataException($"Boss body manifest {manifestPath} names unknown boss {entry.Key}.");
                BossBodySheetFiles.SheetDocument document = entry.Value;
                SpriteSheet sheet = store.Read(BossBodySheetComposer.SheetNameOf(owner));
                return new BossBodySheet(owner, sheet,
                    document.Frames.Select(frame => BossBodySheetFiles.Frame(sheet, frame.Key, frame.Value, manifestPath, dissolves)));
            })];
        }

        /// <summary>
        /// The content directory a family's <paramref name="directory"/> lies in, under which the dissolve maps lie apart from
        /// the sheets.
        /// </summary>
        /// <exception cref="ArgumentException">The directory has no installation above it.</exception>
        private static string ContentOf(string directory) =>
            Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory)))
                ?? throw new ArgumentException($"Boss body sheet directory {directory} has no installation above it.", nameof(directory));

        /// <summary>
        /// The frame named <paramref name="name"/> that <paramref name="document"/> describes, its picture cut from
        /// <paramref name="sheet"/> and drawn at the depth it names (#1634); a frame naming no picture shows nothing, has no
        /// depth, and the part showing it is not drawn (#1513).
        /// </summary>
        /// <exception cref="InvalidDataException">
        /// The entry is missing, places its picture nowhere, names a picture without a defined depth, a depth without a picture,
        /// or a dissolve map <paramref name="dissolves"/> does not hold.
        /// </exception>
        private static BossBodyFrame Frame(SpriteSheet sheet, string name, BossBodySheetFiles.FrameDocument document, string manifestPath,
            Dictionary<string, PictureDissolve> dissolves)
        {
            if (document is not { Anchor: { } anchor })
                throw new InvalidDataException($"Boss body manifest {manifestPath} frame {name} is incomplete.");
            if (document.Picture is null != document.Depth is null || document.Depth is { } depth && !Enum.IsDefined(depth))
                throw new InvalidDataException($"Boss body manifest {manifestPath} frame {name} needs a defined depth exactly when it names a picture.");
            PictureDissolve? dissolve = document.Dissolve is null ? null
                : dissolves.TryGetValue(document.Dissolve, out PictureDissolve? map) ? map
                : throw new InvalidDataException($"Boss body manifest {manifestPath} frame {name} names dissolve map {document.Dissolve}, which the dissolve maps do not hold.");
            SuperMetroid.Core.Enemies.BossBodies.BossBodyPicture? shown = document is { Picture: { } picture, Depth: { } shownDepth } ? new(sheet.Frame(picture), shownDepth) : null;
            return new BossBodyFrame(name, shown, anchor, dissolve);
        }
    }
}

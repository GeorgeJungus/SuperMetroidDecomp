using SuperMetroid.Core.Spatial;
using SuperMetroid.Core;
using System.Collections.Immutable;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.AssetExtraction.Hud;

namespace SuperMetroid.AssetExtraction.Installation;

/// <summary>The members of <see cref="RoomBlockSheetFiles"/> only the classic game's installation uses.</summary>
public static partial class RoomBlockSheetFilesClassicExtensions
{
    extension(RoomBlockSheetFiles)
    {
        /// <summary>
        /// Writes the manifests of what <paramref name="family"/>'s sheets picture; the sheets are returned for the picture store
        /// to write (<see cref="PictureStoreFiles"/>, #1635).
        /// </summary>
        /// <param name="family">The composed sheets.</param>
        /// <param name="directory">The family's directory, created if absent.</param>
        internal static InstalledSheetFamily Write(RoomBlockSheetFiles.ComposedFamily family, string directory)
        {
            Ensure.NotNull(family);
            RoomSheetComposition composition = family.Composition;
            Directory.CreateDirectory(directory);
            foreach ((TilesetDefinition tileset, RoomBlockAppearances appearances) in composition.BlockAppearances)
                RoomBlockAppearanceFiles.Write(directory, tileset, appearances);
            ComposedWrittenPictureSheet[] writtenSheets = RoomBlockSheetFiles.WrittenSheets(composition);
            File.WriteAllBytes(Path.Combine(directory, RoomBlockSheetFiles.FloorManifestFileName), JsonSerializer.SerializeToUtf8Bytes(new RoomBlockSheetFiles.FloorManifest(RoomBlockSheetFiles.FloorManifestVersion, [.. composition.Floors.Keys.Select(RoomBlockSheet.NameOf).Order(StringComparer.Ordinal)]), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Installation.RoomBlockSheetFiles.FloorManifest>(RoomBlockSheetFiles.JsonOptions)));
            var sheets = new RoomBlockSheetFiles.WrittenManifest(RoomBlockSheetFiles.WrittenManifestVersion, [.. writtenSheets.Select(written => new RoomBlockSheetFiles.WrittenSheetDocument(written.Layer,
                RoomBlockSheet.NameOf(written.Tileset), [.. written.Inputs.OrderBy(entry => entry.Key, StringComparer.Ordinal)
                    .Select(entry => new RoomBlockSheetFiles.WrittenPictureDocument(entry.Key, [.. entry.Value.Select(input => input.Token)]))]))]);
            File.WriteAllBytes(Path.Combine(directory, RoomBlockSheetFiles.WrittenManifestFileName), JsonSerializer.SerializeToUtf8Bytes(sheets, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Installation.RoomBlockSheetFiles.WrittenManifest>(RoomBlockSheetFiles.JsonOptions)));
            var manifest = new RoomBlockSheetFiles.BackgroundManifest(RoomBlockSheetFiles.BackgroundManifestVersion,
                composition.Backgrounds.ToDictionary(entry => entry.Key, entry => entry.Value.Size, StringComparer.Ordinal),
                composition.Backgrounds.ToDictionary(entry => entry.Key, entry => entry.Value.Cells.Select(cell => new RoomBlockSheetFiles.CellDocument(cell.Cell, cell.Picture,
                    [.. cell.Inputs.Select(input => input.Token)])).ToArray(), StringComparer.Ordinal));
            File.WriteAllBytes(Path.Combine(directory, RoomBlockSheetFiles.BackgroundManifestFileName), JsonSerializer.SerializeToUtf8Bytes(manifest, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Installation.RoomBlockSheetFiles.BackgroundManifest>(RoomBlockSheetFiles.JsonOptions)));
            return new InstalledSheetFamily(directory, family.Sheets);
        }

        /// <summary>
        /// Loads the installed block sheet of every tileset a retail room loads and every background image the manifest names,
        /// as the player left each file.
        /// </summary>
        /// <exception cref="InvalidDataException">The manifest, an image or a picture manifest is invalid, or a sheet is not of blocks.</exception>
        public static InstalledRoomArtwork Load(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            string manifestPath = Path.Combine(directory, RoomBlockSheetFiles.BackgroundManifestFileName);
            RoomBlockSheetFiles.BackgroundManifest manifest = JsonSerializer.Deserialize<RoomBlockSheetFiles.BackgroundManifest>(File.ReadAllBytes(manifestPath), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Installation.RoomBlockSheetFiles.BackgroundManifest>(RoomBlockSheetFiles.JsonOptions))
                ?? throw new InvalidDataException($"Room background manifest {manifestPath} is empty.");
            if (manifest.Version != RoomBlockSheetFiles.BackgroundManifestVersion || manifest.Sizes is null || manifest.Cells is null)
                throw new InvalidDataException($"Room background manifest {manifestPath} is not revision {RoomBlockSheetFiles.BackgroundManifestVersion}.");
            string writtenPath = Path.Combine(directory, RoomBlockSheetFiles.WrittenManifestFileName);
            RoomBlockSheetFiles.WrittenManifest written = JsonSerializer.Deserialize<RoomBlockSheetFiles.WrittenManifest>(File.ReadAllBytes(writtenPath), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Installation.RoomBlockSheetFiles.WrittenManifest>(RoomBlockSheetFiles.JsonOptions))
                ?? throw new InvalidDataException($"Written picture manifest {writtenPath} is empty.");
            if (written.Version != RoomBlockSheetFiles.WrittenManifestVersion || written.Sheets is null)
                throw new InvalidDataException($"Written picture manifest {writtenPath} is not revision {RoomBlockSheetFiles.WrittenManifestVersion}.");
            string floorPath = Path.Combine(directory, RoomBlockSheetFiles.FloorManifestFileName);
            RoomBlockSheetFiles.FloorManifest floors = JsonSerializer.Deserialize<RoomBlockSheetFiles.FloorManifest>(File.ReadAllBytes(floorPath), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Installation.RoomBlockSheetFiles.FloorManifest>(RoomBlockSheetFiles.JsonOptions))
                ?? throw new InvalidDataException($"Floor manifest {floorPath} is empty.");
            if (floors.Version != RoomBlockSheetFiles.FloorManifestVersion || floors.Tilesets is null)
                throw new InvalidDataException($"Floor manifest {floorPath} is not revision {RoomBlockSheetFiles.FloorManifestVersion}.");
            IReadOnlyList<TilesetDefinition> tilesets = RoomBlockUploads.Tilesets();
            Dictionary<string, TilesetDefinition> byName = tilesets.ToDictionary(RoomBlockSheet.NameOf, StringComparer.Ordinal);
            RoomBlockSheetFiles.RequireRetailSelections(directory, tilesets, manifest, written, floors);
            SpriteSheetStore store = SpriteSheetStore.Open(directory);
            // The inputs each block depends on are the extraction's record: an edit repaints a block's pictures, not what they
            // depend on.
            return new InstalledRoomArtwork(
                tilesets.ToDictionary(tileset => tileset, tileset => new RoomBlockSheet(tileset, store.Read(RoomBlockSheet.NameOf(tileset)),
                    RoomBlockAppearanceFiles.Read(directory, tileset))),
                manifest.Sizes.ToDictionary(entry => entry.Key, entry => new RoomBackgroundImage(entry.Key, store.Read(entry.Key),
                        entry.Value,
                        (manifest.Cells.TryGetValue(entry.Key, out RoomBlockSheetFiles.CellDocument[]? cells) && cells is not null ? cells
                            : throw new InvalidDataException($"Room background manifest {manifestPath} records no cells of {entry.Key}."))
                        .Select(cell => new RoomBackgroundCell(cell.Cell, cell.Picture, RoomBlockSheetFiles.Inputs(cell.Inputs)))),
                    StringComparer.Ordinal),
                Sheets(WrittenPictureLayer.WrittenOverRoom), Sheets(WrittenPictureLayer.FxOverlay),
                tilesets.ToDictionary(tileset => tileset, tileset => new HudPictureSheet(tileset, store.Read(HudPictureSheet.NameOf(tileset)))),
                tilesets.ToDictionary(tileset => tileset, tileset => new MessageBoxSheet(tileset, store.Read(MessageBoxSheet.NameOf(tileset)), GameplayMessageArtwork.Forms())),
                floors.Tilesets.Select(name => byName.TryGetValue(name, out TilesetDefinition tileset)
                        ? new RoomFloorSheet(tileset, store.Read(RoomFloorSheet.NameOf(tileset)))
                        : throw new InvalidDataException($"Floor manifest {floorPath} names unknown tileset {name}."))
                    .ToDictionary(floor => floor.Tileset));

            // The installed sheets of one layer's written pictures, each under its tileset. The inputs each picture depends on
            // are the extraction's record: an edit repaints a sheet's pictures, not what they depend on.
            Dictionary<TilesetDefinition, WrittenPictureSheet> Sheets(WrittenPictureLayer layer) => written.Sheets.Where(sheet => sheet.Layer == layer)
                .Select(sheet => RoomBlockSheetFiles.Written(sheet, byName.TryGetValue(sheet.Tileset, out TilesetDefinition tileset) ? tileset
                    : throw new InvalidDataException($"Written picture manifest {writtenPath} names unknown tileset {sheet.Tileset}."), store))
                .ToDictionary(sheet => sheet.Tileset);
        }

        /// <summary>
        /// Requires the manifests to install the room artwork every retail room state can select (#1536), so that no lookup a
        /// room makes by its tileset, background, sky or effect finds nothing: the block sheet and message boxes of every
        /// tileset are read for each of <paramref name="tilesets"/> itself; this requires an effect overlay picture sheet of each
        /// of them with the artwork of every effect its rooms show (#1706), the turning floor of every tileset whose rooms show one, and every background
        /// image a room state shows (<see cref="RoomBlockUploads.BackgroundNames"/>: none of a library background the player sees
        /// as something else, #1649).
        /// </summary>
        /// <exception cref="InvalidDataException">A manifest installs none of one of them.</exception>
        private static void RequireRetailSelections(string directory, IReadOnlyList<TilesetDefinition> tilesets, RoomBlockSheetFiles.BackgroundManifest backgrounds,
            RoomBlockSheetFiles.WrittenManifest written, RoomBlockSheetFiles.FloorManifest floors)
        {
            string backgroundPath = Path.Combine(directory, RoomBlockSheetFiles.BackgroundManifestFileName);
            string writtenPath = Path.Combine(directory, RoomBlockSheetFiles.WrittenManifestFileName);
            string floorPath = Path.Combine(directory, RoomBlockSheetFiles.FloorManifestFileName);
            foreach (string name in RoomBlockUploads.BackgroundNames())
            {
                if (!backgrounds.Sizes.ContainsKey(name))
                    throw new InvalidDataException($"Room background manifest {backgroundPath} names no image {name}, which a retail room state shows.");
            }
            foreach (TilesetDefinition tileset in tilesets)
            {
                string installed = RoomBlockSheet.NameOf(tileset);
                RoomBlockSheetFiles.WrittenSheetDocument overlay = written.Sheets.FirstOrDefault(sheet => sheet.Layer == WrittenPictureLayer.FxOverlay && sheet.Tileset == installed)
                    ?? throw new InvalidDataException($"Written picture manifest {writtenPath} names no effect overlay picture sheet of {installed}, whose rooms show one.");
                RoomBlockSheetFiles.WrittenPictureDocument[] pictures = overlay.Pictures;
                foreach (RoomFxType effect in RoomBlockUploads.OverlayEffectsOf(tileset))
                {
                    foreach (string name in RoomEffectPictures.NamesOf(effect))
                    {
                        if (!pictures.Any(picture => picture.Picture == name))
                            throw new InvalidDataException($"Written picture sheet {WrittenPictureSheet.NameOf(overlay.Layer, tileset)} pictures no {name}, which a room of {installed} shows.");
                    }
                }
            }
            string[] floorTilesets = floors.Tilesets;
            foreach (TilesetDefinition tileset in RoomBlockUploads.FloorTilesets())
            {
                if (!floorTilesets.Contains(RoomBlockSheet.NameOf(tileset), StringComparer.Ordinal))
                    throw new InvalidDataException($"Floor manifest {floorPath} names no floor of tileset {RoomBlockSheet.NameOf(tileset)}, whose rooms show one.");
            }
        }

        /// <summary>The written picture sheet <paramref name="document"/> describes, read from <paramref name="store"/>.</summary>
        private static WrittenPictureSheet Written(RoomBlockSheetFiles.WrittenSheetDocument document, TilesetDefinition tileset, SpriteSheetStore store) =>
            new(document.Layer, tileset, store.Read(WrittenPictureSheet.NameOf(document.Layer, tileset)),
                document.Pictures.ToDictionary(picture => picture.Picture, picture => RoomBlockSheetFiles.Inputs(picture.Inputs), StringComparer.Ordinal));

        /// <summary>The inputs <paramref name="tokens"/> spell, as the manifests record them.</summary>
        /// <exception cref="InvalidDataException">The tokens spell an unknown input.</exception>
        private static ImmutableArray<AppearanceInput> Inputs(string[] tokens) => [.. tokens.Select(AppearanceInputSpellings.Parse)];
    }
}

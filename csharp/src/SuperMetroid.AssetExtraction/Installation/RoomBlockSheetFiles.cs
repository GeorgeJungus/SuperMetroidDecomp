using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Hud;

namespace SuperMetroid.AssetExtraction.Installation;

/// <summary>
/// Installs the pre-coloured room artwork (#1392, #1466): each tileset's block sheet, the appearance inputs each tileset's
/// blocks depend on, and each library background's image, each as a sheet manifest whose pictures the installation's picture
/// store holds (#1635), each background's size with the inputs its changing cells depend on (#1708), the written
/// picture sheets with the inputs each picture depends on, each tileset's sheet of the HUD's pictures (#1731), the turning
/// floor of each tileset whose rooms show one (#1467, #1649); the tilesets and those manifests name the sheets (#1693). A
/// player edits a sheet's or image's installed file in place.
/// </summary>
public static partial class RoomBlockSheetFiles
{
    /// <summary>The manifest naming each background image, its size and its changing cells.</summary>
    public const string BackgroundManifestFileName = "room-backgrounds.json";

    /// <summary>
    /// The background manifest's schema revision: revision 2 records each image's changing cells (#1466); revision 3 no
    /// longer pictures a cell over a collectible's graphics (#1513); revision 4 installs only the library backgrounds the
    /// player sees as their own pictures, none of the boss rooms', the sky rooms' or the cleared ones (#1649); revision 5
    /// records one period of what each library background shows, its one page where its two pages hold one tilemap, which
    /// the room shows repeated across and down (#1651); revision 8 records each image's size in place of the tilemap words
    /// it pictures, which the game only counted (#1708); revision 9 names each changing cell's pictures by its image and its
    /// place in it (#1717); revision 10 names each library background by what it shows and where, not by the cartridge's
    /// tileset numbers (#1720).
    /// </summary>
    internal const int BackgroundManifestVersion = 10;

    /// <summary>The manifest naming each written picture sheet and the inputs each of its pictures depends on.</summary>
    public const string WrittenManifestFileName = "written-pictures.json";

    /// <summary>
    /// The written picture manifest's schema revision: revision 1 names each picture by what is written and the values of
    /// its appearance inputs (#1466); revision 2 no longer pictures the cell the effect area is cleared to (#1514); revision
    /// 3 names an encounter's look input by the encounter and the look (#1538); revision 4 installs the effect overlay's
    /// sheets as <c>OverlayPictures.</c> (#1601); revision 5 installs each liquid's surface strip and body and each
    /// atmosphere's repeating picture in place of the effects' tilemap pages (#1706); revision 6 names each sheet's layer by
    /// name, installs the effect overlay's sheets as <c>RoomEffects.</c> and no longer records the HUD's pictures, which are
    /// a sheet of their own, <c>Hud.</c> (#1731); revision 7 names a block animation's frames by its
    /// block animation, not by the hardware's tiles (#1726).
    /// </summary>
    internal const int WrittenManifestVersion = 7;

    /// <summary>The manifest naming each tileset whose turning floor is installed: each whose rooms show one (#1649).</summary>
    public const string FloorManifestFileName = "room-floors.json";

    /// <summary>
    /// The floor manifest's schema revision: revision 1 names the tilesets whose floors are pictures (#1467); revision 2
    /// names only the tilesets whose rooms show a turning floor, each floor pictured as the part of it that shows anything,
    /// placed by its origin (#1649); revision 3 pictures each floor whole, as the game takes the floor's extent from its
    /// picture (#2104).
    /// </summary>
    internal const int FloorManifestVersion = 4;

    /// <summary>
    /// Every tileset's block sheet and background image composed, with the sheets as the installation holds them: what
    /// the classic installation writes and the Godot game's pictures are cut from.
    /// </summary>
    /// <param name="Composition">The sheets as composed, with what each pictures.</param>
    /// <param name="Sheets">The sheets as the installation holds them.</param>
    internal sealed partial record ComposedFamily(RoomSheetComposition Composition, IReadOnlyList<NamedInstalledSheet> Sheets);

    /// <summary>Composes every tileset's block sheet and background image from the cartridge's decoded parts.</summary>
    internal static ComposedFamily Compose(DecodedCartridge cartridge)
    {
        RoomSheetComposition composition = RoomBlockSheetComposer.Compose(RoomBlockSheetInputs.Load(cartridge), cartridge.RoomBlockInventory);
        return new ComposedFamily(composition, InstalledSheetFamily.Convert([
            .. composition.BlockSheets.Select(entry => new NamedComposedSheet(RoomBlockSheet.NameOf(entry.Key), entry.Value)),
            .. composition.Backgrounds.Select(entry => new NamedComposedSheet(entry.Key, entry.Value.Sheet)),
            .. WrittenSheets(composition).Select(written => new NamedComposedSheet(WrittenPictureSheet.NameOf(written.Layer, written.Tileset), written.Sheet)),
            .. composition.Hud.Select(entry => new NamedComposedSheet(HudPictureSheet.NameOf(entry.Key), entry.Value)),
            .. composition.MessageBoxes.Select(entry => new NamedComposedSheet(MessageBoxSheet.NameOf(entry.Key), entry.Value)),
            .. composition.Floors.Select(entry => new NamedComposedSheet(RoomFloorSheet.NameOf(entry.Key), entry.Value)),
        ]));
    }

    /// <summary>The sheets of pictures written over a room's blocks: each tileset's, then each room effect's.</summary>
    internal static ComposedWrittenPictureSheet[] WrittenSheets(RoomSheetComposition composition) =>
        [.. composition.Written.Values, .. composition.RoomEffects.Values];

    /// <summary>The background manifest: each image's name, its size and its changing cells.</summary>
    /// <param name="Version">The schema revision.</param>
    /// <param name="Sizes">Each image's width and height, which a part of its picture that shows nothing does not record (#1634): one period of what it shows (#1651), laid out as its room shows it (#1617).</param>
    /// <param name="Cells">Each image's cells whose pictures change with appearance inputs.</param>
    internal sealed partial record BackgroundManifest(int Version, Dictionary<string, Extent16<ImagePixels>> Sizes, Dictionary<string, CellDocument[]> Cells);

    /// <summary>One cell of a background image whose picture changes with appearance inputs.</summary>
    /// <param name="Cell">The cell.</param>
    /// <param name="Picture">The name its pictures in the block sheet begin with.</param>
    /// <param name="Inputs">The inputs it depends on, as their tokens spell them.</param>
    internal sealed partial record CellDocument(int Cell, string Picture, string[] Inputs);

    /// <summary>The floor manifest: the Ceres tilesets whose turning floors are installed.</summary>
    /// <param name="Version">The schema revision.</param>
    /// <param name="Tilesets">Each tileset's installed name.</param>
    internal sealed partial record FloorManifest(int Version, string[] Tilesets);

    /// <summary>The written picture manifest: each written picture sheet and the inputs each of its pictures depends on.</summary>
    /// <param name="Version">The schema revision.</param>
    /// <param name="Sheets">The sheets.</param>
    internal sealed partial record WrittenManifest(int Version, WrittenSheetDocument[] Sheets);

    /// <summary>One written picture sheet.</summary>
    /// <param name="Layer">The display layer the pictures show on, by its name.</param>
    /// <param name="Tileset">The installed name of the tileset whose rooms the pictures are written in.</param>
    /// <param name="Pictures">Each picture the sheet holds and the inputs it depends on.</param>
    internal sealed partial record WrittenSheetDocument(WrittenPictureLayer Layer, string Tileset, WrittenPictureDocument[] Pictures);

    /// <summary>One picture a written picture sheet holds, by the name its frames begin with.</summary>
    /// <param name="Picture">The name.</param>
    /// <param name="Inputs">The inputs it depends on, as their tokens spell them.</param>
    internal sealed partial record WrittenPictureDocument(string Picture, string[] Inputs);

    /// <summary>Stable camel-case manifest fields; a written picture sheet's layer is named, never numbered (#1731).</summary>
    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false,
        RespectNullableAnnotations = true,
        TypeInfoResolver = InstalledDocumentElements.Resolver,
        RespectRequiredConstructorParameters = true,
        Converters = { new WrittenPictureLayerJsonConverter() },
    };
}

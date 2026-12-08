using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Installed, replaceable bomb and contact-crumble restore visuals, and the editable identities that name them.</summary>
public static partial class RoomObjectLinkedRestoreVisualFiles
{
    /// <summary>Family-relative JSON filename for the six bomb/contact-crumble horizontal, vertical, and square restoration layouts.</summary>
    internal const string VisualFileName = "linked-restores.json";

    /// <summary>The arrangements of each kind's restorations in the order the import publishes them: side by side, stacked, square.</summary>
    private static readonly BlockArrangement[] ExportOrder = [BlockArrangement.Horizontal, BlockArrangement.Vertical, BlockArrangement.Square];

    /// <summary>The bomb blocks' restorations, in the order the import publishes them.</summary>
    internal static IReadOnlyList<RoomObjectFrameDraw<BombBlockRestoreDraw>> BombBlockRestorations { get; } =
        [.. ExportOrder.Select(layout => LinkedRestoreObjectFamily.BombBlockDraws.Of(new BombBlockRestoreDraw(layout)))];

    /// <summary>The contact crumble blocks' restorations, in the order the import publishes them.</summary>
    internal static IReadOnlyList<RoomObjectFrameDraw<ContactCrumbleRestoreDraw>> ContactCrumbleRestorations { get; } =
        [.. ExportOrder.Select(layout => LinkedRestoreObjectFamily.ContactCrumbleDraws.Of(new ContactCrumbleRestoreDraw(layout)))];

    /// <summary>
    /// The linked restoration as the import pictures them: every frame's geometry and published name. It reads the
    /// restorations as it is built, so they are declared before it.
    /// </summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        RoomObjectFrameImageFiles.DrawFamily(VisualFileName, "Linked restore", All, VisualId);

    /// <summary>Loads the installed linked restoration pictures as the player left them, without the cartridge.</summary>
    /// <param name="directory">The installed directory.</param>
    /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
    public static InstalledRoomObjectPictures Load(string directory) =>
        new(RoomObjectFrameImageFiles.Load(directory, Family));

    /// <summary>The frames' pictures, compiled from their document as the installation holds them (#1557).</summary>
    internal static InstalledRoomObjectPictures Compile(RoomObjectFrameImageFiles.FrameDocument document) =>
        new(RoomObjectFrameImageFiles.Compile(document, Family));

    /// <summary>The three bomb-block and three contact-crumble restoration layouts, bomb blocks first.</summary>
    internal static IEnumerable<RoomObjectDrawLists.DrawList> All =>
        BombBlockRestorations.Select(Export).Concat(ContactCrumbleRestorations.Select(Export));

    /// <summary>Builds the draw list of the bomb-block restoration <paramref name="draw"/>.</summary>
    internal static RoomObjectDrawLists.DrawList Export(RoomObjectFrameDraw<BombBlockRestoreDraw> draw) =>
        RoomObjectShapeRun.DrawList(Ensure.NotNull(draw), draw.Frame.Blocks, RoomObjectShapeRun.Arrangement(draw.Frame.Layout));

    /// <summary>Builds the draw list of the contact crumble restoration <paramref name="draw"/>.</summary>
    internal static RoomObjectDrawLists.DrawList Export(RoomObjectFrameDraw<ContactCrumbleRestoreDraw> draw) =>
        RoomObjectShapeRun.DrawList(Ensure.NotNull(draw), draw.Frame.Blocks, RoomObjectShapeRun.Arrangement(draw.Frame.Layout));

    /// <summary>Maps a restoration draw to its bomb or crumble artwork key and rejects other draws.</summary>
    internal static string VisualId(RoomObjectDraw draw) => draw switch
    {
        RoomObjectFrameDraw<BombBlockRestoreDraw> { Frame.Layout: BlockArrangement.Horizontal } => "bomb-horizontal",
        RoomObjectFrameDraw<BombBlockRestoreDraw> { Frame.Layout: BlockArrangement.Vertical } => "bomb-vertical",
        RoomObjectFrameDraw<BombBlockRestoreDraw> { Frame.Layout: BlockArrangement.Square } => "bomb-square",
        RoomObjectFrameDraw<ContactCrumbleRestoreDraw> { Frame.Layout: BlockArrangement.Horizontal } => "crumble-horizontal",
        RoomObjectFrameDraw<ContactCrumbleRestoreDraw> { Frame.Layout: BlockArrangement.Vertical } => "crumble-vertical",
        RoomObjectFrameDraw<ContactCrumbleRestoreDraw> { Frame.Layout: BlockArrangement.Square } => "crumble-square",
        _ => throw new InvalidDataException($"{draw} is not a linked restoration draw."),
    };

}

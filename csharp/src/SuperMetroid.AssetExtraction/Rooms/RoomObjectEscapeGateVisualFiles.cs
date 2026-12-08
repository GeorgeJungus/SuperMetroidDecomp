using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The installed pictures of the open, half-closed and closed frames of Mother Brain's escape gate (#1557).</summary>
public static partial class RoomObjectEscapeGateVisualFiles
{
    /// <summary>The installed file holding the gate frames' pictures.</summary>
    internal const string VisualFileName = "escape-gate.json";

    /// <summary>The gate frames in the installed file's order (#2567): open, half closed, closed.</summary>
    private static readonly IReadOnlyList<MotherBrainEscapeGateDraw> FrameOrder = Ensure.EveryMemberOnce<MotherBrainEscapeGateDraw>(
    [
        MotherBrainEscapeGateDraw.Open,
        MotherBrainEscapeGateDraw.HalfClosed,
        MotherBrainEscapeGateDraw.Closed,
    ]);

    /// <summary>The gate as the import pictures it: every frame's geometry and published name, keyed by the frame's draw.</summary>
    internal static RoomObjectFrameFamily<RoomObjectDraw> Family { get; } =
        new(VisualFileName, "Escape-gate", Layouts());

    /// <summary>Loads the installed gate pictures as the player left them, without the cartridge.</summary>
    /// <param name="directory">The installed directory.</param>
    /// <exception cref="InvalidDataException">The file's format is not this importer's, or a frame's picture is missing or misshapen.</exception>
    public static InstalledRoomObjectPictures Load(string directory) =>
        new(RoomObjectFrameImageFiles.Load(directory, Family));

    /// <summary>The frames' pictures, compiled from their document as the installation holds them (#1557).</summary>
    internal static InstalledRoomObjectPictures Compile(RoomObjectFrameImageFiles.FrameDocument document) =>
        new(RoomObjectFrameImageFiles.Compile(document, Family));

    /// <summary>
    /// Every gate frame's geometry as the cartridge writes it: one four-cell column from the origin, each cell colliding
    /// as the game's block shape for the frame says (#1608).
    /// </summary>
    private static List<RoomObjectFamilyFrame<RoomObjectDraw>> Layouts()
    {
        var layouts = new List<RoomObjectFamilyFrame<RoomObjectDraw>>();
        foreach (MotherBrainEscapeGateDraw frame in FrameOrder)
        {
            RoomObjectDraw draw = MotherBrainEscapeGateDraws.Family.Of(frame);
            if (!RoomObjectDrawIdentity.TryShape(MotherBrainEscapeGateDraws.Family, draw, out RoomBlockShape? shape))
                throw new InvalidOperationException($"Escape-gate frame {frame} has no shape.");
            layouts.Add(new(draw, RoomObjectShapeRun.Layout(draw, shape, RoomObjectShapeRun.Column(Offset16<RoomBlocks>.Zero, 4)),
                MotherBrainEscapeGateDrawKeys.Installed.Of(frame)));
        }
        return layouts;
    }
}

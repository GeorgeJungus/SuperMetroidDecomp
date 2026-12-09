using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.Core.Rooms.Backgrounds;

/// <summary>
/// The layers' positions and the scrolls the screen shows them at (#1555): the room pixel the foreground's view starts at
/// and the background pixel the background's starts at, both in the layer's own pixels with no offset of their own.
/// </summary>
/// <remarks>
/// This reproduces how the game derives the background's position from the camera, and when each scroll follows its
/// position: every unfrozen gameplay update, once at room entry, and at the steps a door's opening scroll recalculates
/// them. Backgrounds render from level data and installed images through these scrolls (#1346), with no camera
/// interpolation. Every calculation below computes its two axes independently, so whole-value
/// updates preserve its results.
/// </remarks>
public sealed partial class BackgroundScrollState
{
    /// <summary>World-space foreground/camera position.</summary>
    public Position16<RoomPixels> ForegroundPosition { get; set; }

    /// <summary>
    /// The room pixel the foreground's view starts at: its position at the last scroll calculation, or a room main's shift,
    /// as a signed position (#2384): a view above or left of the room's origin, as the Crocomire rumble's from a camera at the
    /// room's top, is negative.
    /// </summary>
    public Offset16<RoomPixels> ForegroundScroll { get; private set; }

    /// <summary>
    /// Shifts the foreground's view <paramref name="rows"/> rows down from the camera's row without moving the camera (a room
    /// main's rumble): a plain offset from the camera's signed row, so a rumble above the room's top leaves a negative row.
    /// </summary>
    public void ShiftForegroundViewFromCamera(int rows) =>
        ForegroundScroll = ForegroundScroll.WithY(SignedView(ForegroundPosition).Y + rows);

    /// <summary>
    /// The foreground's view at a room position, a wrapping position taken as a signed view once (#2384): a position that has wrapped
    /// past the room's top or left edge, as a door's opening view does, lies a small negative distance from the origin.
    /// </summary>
    private static Offset16<RoomPixels> SignedView(Position16<RoomPixels> position) =>
        new(CameraPastRoomEdge.Signed(position.X), CameraPastRoomEdge.Signed(position.Y));
}

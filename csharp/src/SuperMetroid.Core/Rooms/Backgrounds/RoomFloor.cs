using SuperMetroid.Core.Rooms.Artwork;

namespace SuperMetroid.Core.Rooms.Backgrounds;

/// <summary>
/// The turning floor a Ceres room shows (#1349, #1467, #1626, #2573): its tileset's installed floor, which holds only the
/// floor, and the picture each actor shown on it shows now, the elevator platform, the Baby's capsule and Ridley's wings,
/// drawn with the floor's transform over it. An actor that has shown no picture yet shows the one it rests in as the room
/// loads, where the tileset's floor has it rest (<c>RoomFloorSheet.Resting</c>), and otherwise nothing. Room state;
/// each frame the display composes the floor from it as an <see cref="AffineFloor"/>.
/// </summary>
public sealed partial class RoomFloor
{
}

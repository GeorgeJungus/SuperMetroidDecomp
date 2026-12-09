using System.Collections.Immutable;

namespace SuperMetroid.Core.Rooms.Backgrounds;

/// <summary>
/// A warning a frame shows in the room (#1403, #1514, #2573), its own layer: each of its pictures' frames in the room's
/// warning picture sheet (#1392), placed where it shows in the room, in the order shown, a later picture covering an earlier
/// one wherever they overlap. The warning shows at its depth, the foreground's or the background's, covering what that
/// depth shows behind it within each of its pictures; where it shows no picture, the room shows.
/// </summary>
public sealed partial class ShownRoomWarning
{
}

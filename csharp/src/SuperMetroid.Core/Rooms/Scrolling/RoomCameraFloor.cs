namespace SuperMetroid.Core.Rooms.Scrolling;

/// <summary>
/// The lowest Y the room's camera may take, which keeps it from looking above a fight's arena (#2243). Every room starts
/// with none; Spore Spawn's live fight holds his arena's top and releases it as he dies. The camera keeps to it once it has
/// tracked Samus on both axes, before anything reads where it stands.
/// </summary>
public sealed partial class RoomCameraFloor
{
}

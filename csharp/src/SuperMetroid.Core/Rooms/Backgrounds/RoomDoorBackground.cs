namespace SuperMetroid.Core.Rooms.Backgrounds;

/// <summary>
/// The source room's foreground during a door's opening scroll (#1555): it keeps the screen it showed when the door began,
/// lying at a fixed place of the destination's foreground and so moving with the destination's scroll, and the destination
/// shows everywhere else.
/// </summary>
/// <param name="SourceRoom">The source room's foreground.</param>
/// <param name="WindowOrigin">The destination's foreground pixel the source screen's top-left gameplay pixel lies on.</param>
/// <param name="SourceOrigin">The source room's foreground pixel the source screen's top-left gameplay pixel shows.</param>
public sealed partial record RoomDoorBackground(RoomBackgroundLayer SourceRoom, Position16<PlanePixels> WindowOrigin, Position16<PlanePixels> SourceOrigin)
{
}

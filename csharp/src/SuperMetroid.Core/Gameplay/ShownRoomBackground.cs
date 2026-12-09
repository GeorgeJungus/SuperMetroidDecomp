namespace SuperMetroid.Core.Gameplay;

/// <summary>
/// What the background shows in one gameplay frame (#1346, #1392, #2544): nothing (<c>Nothing</c>), the room's
/// background plane (<c>RoomPlaneBackground</c>), the scrolling sky's rows (<c>SkyBackground</c>), the room's
/// library background image (<c>LibraryImageBackground</c>) or the X-ray's reveal (<c>XrayRevealBackground</c>).
/// A boss's body is its own layer (<see cref="Rendering.BossBodyView"/>, #2573), with nothing behind it. The frame boundary latches one of them and the X-ray's capture
/// replaces it with the reveal, so a backend draws exactly the one the frame shows.
/// </summary>
public abstract partial record ShownRoomBackground
{
    /// <summary>Only the kinds of background below derive from this.</summary>
    private protected ShownRoomBackground()
    {
    }
}

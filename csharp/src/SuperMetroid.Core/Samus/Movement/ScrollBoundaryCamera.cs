using SuperMetroid.Core.Samus.Grapple;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// The camera position constrained by Super Metroid's directional scroll-zone checks.
/// </summary>
/// <remarks>
/// Each direction's travel stops at a closed screen or the room's edge; Samus's horizontal and vertical tracking supply
/// the proposed position, ideal position and camera speed they read.
/// </remarks>
public sealed partial class ScrollBoundaryCamera
{
    /// <summary>
    /// Gets the camera's position: whole pixels and fraction.
    /// </summary>
    public FixedPosition<RoomPixels> Position { get; internal set; }

    /// <summary>Gets the camera's integer position (its top-left room pixel).</summary>
    public Position16<RoomPixels> PixelPosition => Position.Whole;
}

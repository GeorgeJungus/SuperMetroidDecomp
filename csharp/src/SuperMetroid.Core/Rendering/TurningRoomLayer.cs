using SuperMetroid.Core.Rooms.Backgrounds;

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// A gameplay room shown as a turning floor: the floor viewport below the lines the HUD covers, and an optional bottom band
/// of the background and sprites, with the pictures fixed in the room behind the floor (#1545). The HUD is its own layer (#1466).
/// </summary>
/// <remarks>Band boundaries are screen lines; the floor's turning is measured from the top of the screen, never from a band's start.</remarks>
public sealed partial record TurningRoomLayer : DisplayLayer
{
    /// <summary>How the floor appears on the screen, measured from the top of the screen even below the HUD.</summary>
    public FloorView Transform { get; }
    /// <summary>The turning floor the room shows (#1349); its pictures are the room tileset's.</summary>
    public AffineFloor Floor { get; }
    /// <summary>The screen lines at the top the floor leaves to the HUD, from zero through the screen's height; zero leaves none.</summary>
    public int HudLines { get; }
    /// <summary>The optional band of background and sprites at the bottom of the screen; null lets the floor and sprites continue to the bottom.</summary>
    public TurningRoomLowerBand? LowerBand { get; }
}

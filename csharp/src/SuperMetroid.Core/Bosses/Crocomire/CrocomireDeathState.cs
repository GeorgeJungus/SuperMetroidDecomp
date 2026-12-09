using SuperMetroid.Core.Bosses.Crocomire.Artwork;
namespace SuperMetroid.Core.Bosses.Crocomire;

/// <summary>
/// Crocomire's death sequence state outside his enemy places: the bridge collapse, the acid, the melt's passes, the
/// hidden wall's rumble and the baring of his skeleton.
/// </summary>
public sealed partial class CrocomireDeathState
{
    /// <summary>Signed vertical offset in pixels the hidden-wall rumble adds to the foreground scroll.</summary>
    public int RumbleYOffset { get; internal set; }
}

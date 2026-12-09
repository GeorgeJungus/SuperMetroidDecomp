using System.Collections.Immutable;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.Core.Fx;

/// <summary>
/// The scrolling sky's drifting bands and the background vertical scroll (#1347, #1687).
/// </summary>
/// <remarks>
/// <c>ProcessFrame</c> moves each drift (<see cref="ScrollingSkyBandDefinitions"/>) and the sky's vertical
/// scroll. The sky's rows are drawn from its installed picture
/// (<c>SuperMetroid.Core.Rooms.Backgrounds.SkyPictures</c>); the bands are published with <c>Publish</c>.
/// </remarks>
/// <param name="sky">The land or ocean sky the room main selects.</param>
/// <param name="hasBands">Whether the sky's effect or setup made the sky's bands drift.</param>
public sealed partial class ScrollingSkyState(ScrollingSky sky, bool hasBands = true)
{
}

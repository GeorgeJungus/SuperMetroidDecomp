using System.Collections.Immutable;
using SuperMetroid.Core.Earthquakes;

namespace SuperMetroid.Core.Fx;

/// <summary>How the room's earthquake shakes and how rising lava and acid rumble (#1415).</summary>
public static partial class RoomEarthquakeDefinitions
{
    /// <summary>
    /// The sides a shaking room shows in turn, one each frame (#2421): two frames on the far side, then two on its shake's
    /// own, over and over. A shake for a length runs through them as its frames run down, and a continuous shake goes on
    /// from where they stood.
    /// </summary>
    public static ImmutableArray<EarthquakeSide> ShakeSides { get; } =
        [EarthquakeSide.Far, EarthquakeSide.Far, EarthquakeSide.Near, EarthquakeSide.Near];

    /// <summary>
    /// The light side-to-side shake of the foreground alone that a room no producer has shaken yet shows when it is made
    /// to shake: the Zebes escape's continuous shaking before its rumbles give a shake. It is the shake a new game
    /// starts with.
    /// </summary>
    public static readonly EarthquakeShake UnshakenRoomShake =
        new(EarthquakeStrength.Light, EarthquakeDirection.Horizontal, EarthquakeReach.RoomBlocks);
}

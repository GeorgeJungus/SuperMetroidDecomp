using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// A map, energy or missile station (#1554, #2484), used through the access arm at the access block Samus runs into. The
/// station holds its animation and its arm's phase and use as domain values, and advances them on each update: an access
/// Samus triggered starts the arm, unless the station has nothing to give her; the arm extends, holds, activates the
/// station, holds and retracts by its authored timing (<see cref="StationAccessTimingDefinitions"/>), and the station's own
/// animation shows its images (<see cref="StationAnimationDefinitions"/>, #1994). What the station gives and when it turns
/// Samus away is its rule's (<see cref="StationAccessRule"/>). The station's animation and the arm's use each play on the
/// shared animation player (#2480).
/// </summary>
/// <param name="rule">How the station is used.</param>
/// <param name="area">The area whose map a map station serves.</param>
/// <param name="animation">The animation it shows first.</param>
internal sealed partial class AccessStationObject(StationAccessRule rule, AreaId area, StationAnimation animation) : RoomObjectBehaviour
{
    /// <summary>How the station is used: its access blocks, its animations, its reward and its message.</summary>
    internal StationAccessRule Rule { get; } = Ensure.NotNull(rule);

    /// <summary>
    /// Whether the access arm is idle, about to start at a touch accepted since its last update, in use at the access Samus
    /// used, or waiting for the map screen to close.
    /// </summary>
    internal StationOperationPhase OperationPhase { get; set; } = StationOperationPhase.Idle;

    /// <summary>Whether the station accepts Samus's touch: while idle, or before its next update takes a touch it accepted.</summary>
    internal bool AcceptsTouch => OperationPhase == StationOperationPhase.Idle || OperationPhase is StationOperationPhase.TouchAccepted;

    /// <summary>Samus's accepted <paramref name="access"/> at <paramref name="accessBlock"/>, which the station's next update takes.</summary>
    internal void Trigger(Position16<RoomBlocks> accessBlock, StationAccess access) =>
        OperationPhase = new StationOperationPhase.TouchAccepted(new StationAccessUse(accessBlock, access));
}

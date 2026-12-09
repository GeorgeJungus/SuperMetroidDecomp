using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The room's stations' service (#1554): their setup, the touch that triggers one, the save a station asks the frontend for
/// and the room-entry save lockout. Each station is a typed room object that holds and advances its own state: a save
/// station (<see cref="SaveStationObject"/>), or a map, energy or missile station used through its access arm
/// (<see cref="AccessStationObject"/>, #2484). What a station does in a room-object step joins that step's outcome (#2514).
/// </summary>
internal sealed partial class StationObjects
{
    /// <summary>Samus as the room reads and changes her.</summary>
    private readonly IRoomSamusAccess _samus;
    /// <summary>The room's places, searched for the station a touch of an access block reaches.</summary>
    private readonly RoomObjectPlaceList _places;
    /// <summary>Blocks repeated save confirmation during the current room entry.</summary>
    internal bool SaveStationLockedOut { get; set; }

    /// <summary>
    /// The station collision notice room collision sends with the block's behaviour: a touch of a save station's floor or of
    /// a map, energy or missile station's access block. It checks the entry pose and direction, then arms the resident
    /// station's room-object sequence.
    /// </summary>
    /// <param name="level">The room's level, through whose blocks the step from the access block to its station runs.</param>
    /// <param name="touched">The floor or access block Samus collided with.</param>
    /// <param name="behavior">The touched block's behaviour.</param>
    /// <param name="collisionPose">Samus's pose as room collision reads it.</param>
    /// <param name="axis">The axis Samus moved along.</param>
    /// <param name="movingPositive">Whether Samus moved right or down.</param>
    /// <returns>Whether a station stands where the touched block names it.</returns>
    public bool TryNotifyStationCollision(
        RoomLevelData level,
        Position16<RoomBlocks> touched,
        RoomBlockBehavior behavior,
        SamusCollisionPose collisionPose,
        Axis axis,
        bool movingPositive)
    {
        Ensure.NotNull(level);
        if (behavior.IsSaveStationFloor)
            return TryNotifySaveStationFloor(touched, collisionPose, axis, movingPositive);
        return behavior.TryGetStationAccess(out StationAccess access) &&
            TryNotifyStationAccess(level, touched, access, collisionPose, axis, movingPositive);
    }

    /// <summary>
    /// A touch of a save station's floor, which is the station's own block: a landing Samus standing centred on it asks to
    /// save, unless a save is under way or the room entry's lockout holds.
    /// </summary>
    private bool TryNotifySaveStationFloor(Position16<RoomBlocks> floor, SamusCollisionPose collisionPose, Axis axis, bool movingPositive)
    {
        foreach (RoomObjectPlace place in _places.FromLastPlace)
        {
            if (!place.Active || place.Block != floor || place.Behaviour is not SaveStationObject station)
                continue;

            // A foot can touch the floor trigger before the body's biased center reaches its column. Accepts only the
            // latter, narrower range. A save station only starts its animation here and checks no line-up.
            if (axis == Axis.Vertical && movingPositive &&
                collisionPose == SamusCollisionPose.StandingNormal &&
                IsSaveStationTriggerCentered(place.Block) &&
                station.SavePhase == SaveStationPhase.Idle && !SaveStationLockedOut)
                station.Trigger();
            return true;
        }
        return false;
    }

    /// <summary>
    /// A touch of a map, energy or missile station's access block, which sits beside the station on its row, as the
    /// station's setup placed it; the station lies back along the row by the same columns. Samus running into the station from the access's side starts its arm, unless a refill station has
    /// nothing to give her.
    /// </summary>
    private bool TryNotifyStationAccess(RoomLevelData level, Position16<RoomBlocks> accessBlock, StationAccess access,
        SamusCollisionPose collisionPose, Axis axis, bool movingPositive)
    {
        StationAccessRule placedBy = StationAccessRuleDefinitions.Rules[access.Station];
        Position16<RoomBlocks> stationBlock = level.GridBlock(accessBlock -
            new Offset16<RoomBlocks>(placedBy.ColumnsToAccessOn(access.Side), 0));

        foreach (RoomObjectPlace place in _places.FromLastPlace)
        {
            if (!place.Active || place.Block != stationBlock || place.Behaviour is not AccessStationObject station)
                continue;

            // Right-side access is entered while moving left into the wall in the ran-into-wall-left pose; left-side
            // access is the mirror in the ran-into-wall-right pose. These are the stations' setup tests before
            // cannon-height alignment.
            bool setupAccepted = axis == Axis.Horizontal && (access.Side == HorizontalDirection.Right
                ? !movingPositive && collisionPose == SamusCollisionPose.RanIntoWallLeft
                : movingPositive && collisionPose == SamusCollisionPose.RanIntoWallRight);
            if (setupAccepted && station.AcceptsTouch)
            {
                // Recharge setup rejects an already-full resource before the station lock takes control. Rejecting it
                // later leaves a locked Samus with no access animation running to release her. Collision itself remains
                // solid.
                if (station.Rule.Reward is StationReward.Refills { Refill: var refill } && refill.IsFull(_samus.Current))
                    return true;
                station.Trigger(accessBlock, access);

                // The arm cannon's line-up is checked as the station is triggered, before the station's animation
                // advances. In G-Mode the station's animation cannot start or finish, but Samus is already held still,
                // so the station leaves her stuck.
                _samus.Current.Control.LockAtStation();
            }
            return true;
        }
        return false;
    }

    /// <summary>
    /// Whether Samus stands centred on the save station's floor, tested before any save side effect queues: the point
    /// <see cref="SaveStationTriggerGeometry.HorizontalProbeOffset"/> pixels left of her lies in the block's column. A
    /// Samus nearer the room's left edge than that has no such point in the room.
    /// </summary>
    private bool IsSaveStationTriggerCentered(Position16<RoomBlocks> block)
    {
        IRoomSamus samus = _samus.Current;
        int samusX = samus.Position.X.Whole;
        return samusX >= SaveStationTriggerGeometry.HorizontalProbeOffset &&
            RoomGridConversions.PixelToBlock(samusX - SaveStationTriggerGeometry.HorizontalProbeOffset) == block.X;
    }
}

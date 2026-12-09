using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>Body-overlap scroll, conveyor and sand reactions from Samus's inside-block detection.</summary>
public static partial class SamusInsideBlockReactions
{
    /// <summary>
    /// Runs the sand reactions among the special-air collision reactions. Landing on sand is separate from being
    /// blocked: downward movement grounds on the quicksand surface without discarding its accepted sinking displacement,
    /// and pose-clearance probes read only whether the block stops them.
    /// </summary>
    /// <returns>Whether the block lets Samus's movement pass, lets it pass landing on the sand's surface, or stops it.</returns>
    /// <param name="contact">Samus's body and contact damage.</param>
    /// <param name="terrain">The room's level, which places the sand block a reaction sits on, and its objects, where a sand
    /// reaction takes a place.</param>
    /// <param name="reached">The special-air block the collision scan reached, with the reaction it carries.</param>
    /// <param name="axis">The axis the scan moves along.</param>
    /// <param name="displacement">The scan's accepted displacement, which sand can limit.</param>
    /// <param name="observes">Whether the scan only observes, so the surface sees no direction of travel.</param>
    internal static SpecialAirCollisionOutcome ReactCollision(
        SamusCollisionContact contact,
        RoomTerrain terrain,
        SpecialAirContact reached,
        Axis axis,
        ref SignedSixteenSixteen displacement,
        bool observes = false)
    {
        _ = terrain.Level;
        ISamusRoomObjects roomObjects = terrain.RoomObjects;
        SamusKinematicsState body = contact.Body;
        RoomCollisionBlock block = reached.Block;
        SpecialAirCollisionReaction reaction = SpecialAirReactions.CollisionOf(reached.Reaction);
        // A sand reaction takes a room-object place before it acts; with every place taken Samus passes as through air.
        if (QuicksandReactions.PlacesObject(reaction) &&
            !roomObjects.Quicksand.TrySpawnQuicksandReaction(block.At, reaction))
        {
            return SpecialAirCollisionOutcome.PassesThrough;
        }
        if (reaction.StopsFall)
        {
            body.VerticalVelocity = body.VerticalVelocity.Stopped();
            body.YAcceleration = default;
            return SpecialAirCollisionOutcome.PassesThrough;
        }
        if (!reaction.IsQuicksandSurface) return SpecialAirCollisionOutcome.PassesThrough;
        // The surface reacts to vertical scans and to observing probes; ordinary horizontal movement passes through it
        // untouched.
        if (!observes && axis == Axis.Horizontal) return SpecialAirCollisionOutcome.PassesThrough;
        // An observing probe moves in no direction; a vertical scan moves down unless it rises.
        bool movesDown = !observes && !displacement.IsNegative;
        // A rising Samus passes through; a stationary one lands only on an actual downward collision; a falling one lands
        // even during pose-observation probes. The grounded vertical direction never reaches the surface.
        SamusVerticalDirection direction = body.VerticalVelocity.Direction;
        if (direction == SamusVerticalDirection.Up ||
            (direction == SamusVerticalDirection.None && !movesDown))
        {
            return SpecialAirCollisionOutcome.PassesThrough;
        }
        if (contact.ContactDamage == SamusBodyAttack.SpeedBooster)
        {
            displacement = SignedSixteenSixteen.Zero;
            return SpecialAirCollisionOutcome.Blocks;
        }
        // The probe here moves down (only a scan's own downward displacement reaches this for a stationary Samus; the
        // pose-observation probe passed through above) and by far less than 256 pixels.
        if (body.VerticalVelocity.HasNoDirection)
            displacement = HeldAtQuicksandSurface(displacement);
        return SpecialAirCollisionOutcome.LandsOnSurface;
    }

    /// <summary>
    /// A stationary Samus's downward <paramref name="probe"/> held at the quicksand surface (#2555): sunk no further than
    /// <see cref="QuicksandDefinitions.StationarySurfaceProbeLimit"/>, compared at the precision of the game's speeds, the
    /// probe's finer fraction kept as it was (<see cref="SignedSixteenSixteen.WithTwoFiftySixthsAtMost"/>).
    /// </summary>
    private static SignedSixteenSixteen HeldAtQuicksandSurface(SignedSixteenSixteen probe) =>
        probe.WithTwoFiftySixthsAtMost(QuicksandDefinitions.StationarySurfaceProbeLimit);
}

using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Fx;

/// <summary>Quicksand reaction room objects, each taking one of the room's room-object places.</summary>
internal sealed partial class QuicksandObjects
{
    /// <summary>The room's room-object places; a full room keeps a quicksand reaction from spawning.</summary>
    private readonly RoomObjectPlaceList _places;

    /// <summary>
    /// Allocates one transient sand-reaction room object at the sand <paramref name="block"/> Samus's movement reached, as
    /// <c>TrySpawnQuicksandReaction(Position16&lt;RoomBlocks&gt;, SpecialAirInsideReaction)</c> does for an inside reaction.
    /// </summary>
    /// <param name="block">The sand block Samus's movement reached.</param>
    /// <param name="reaction">One of the collision sand reactions.</param>
    /// <returns>False only when the room-object pool is full.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="reaction"/> is not a sand reaction.</exception>
    public bool TrySpawnQuicksandReaction(Position16<RoomBlocks> block, SpecialAirCollisionReaction reaction) =>
        Ensure.NotNull(reaction).PlacesSandReaction
            ? TrySpawn(block)
            : throw new ArgumentOutOfRangeException(nameof(reaction), reaction, "Only the four collision sand reactions place a sand reaction.");

    /// <summary>Places a sand reaction object at <paramref name="block"/>; it leaves on its first update.</summary>
    private bool TrySpawn(Position16<RoomBlocks> block)
    {
        if (_places.Spawn() is not { } place)
            return false;

        place.Block = block;
        place.Become(new TerrainChangeObject(TerrainChange.MadeAtSpawn));
        return true;
    }
}

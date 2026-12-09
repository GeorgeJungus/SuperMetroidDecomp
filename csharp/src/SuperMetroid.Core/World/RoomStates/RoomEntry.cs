using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Enemies.Gunship;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>
/// How a room load enters its room, beyond the door, room definition, camera and viewport mode (#2560): a closed choice of
/// a plain load, an entry at a load station with the gunship scenario its enemies load with, and an entry through a door,
/// whose closing room object spawns after the room's room objects and whose destination assets a door transition may have
/// built before consuming its door.
/// </summary>
internal abstract partial record RoomEntry
{
    /// <summary>A room entered neither at a load station nor through a door's transition.</summary>
    private sealed partial record PlainEntry : RoomEntry;

    /// <summary>A room entered at <paramref name="Station"/>.</summary>
    /// <param name="Station">The load station the room is entered at.</param>
    /// <param name="Gunship">The Landing Site gunship scenario the room's enemies load with.</param>
    internal sealed partial record AtStation(LoadStation Station, GunshipLoadScenario Gunship = GunshipLoadScenario.Ordinary) : RoomEntry
    {
    }

    /// <summary>A room entered through a door's transition, whose closing room object spawns after the room's.</summary>
    /// <param name="Preloaded">The destination assets the transition built before consuming its door; none to load them here.</param>
    internal sealed partial record ThroughDoor(LoadedRoomAssets? Preloaded) : RoomEntry
    {
    }

    /// <summary>
    /// The Ceres start's entry (#2553): at its load station, its room built with the elevator's arrival, which carries Samus
    /// down from the room's top.
    /// </summary>
    /// <param name="Station">The Ceres start's load station.</param>
    /// <param name="Arrival">The elevator's arrival, starting under Samus.</param>
    internal sealed partial record AtCeresStart(LoadStation Station, SuperMetroid.Core.Areas.Ceres.CeresElevatorArrivalState Arrival) : RoomEntry
    {
    }
}

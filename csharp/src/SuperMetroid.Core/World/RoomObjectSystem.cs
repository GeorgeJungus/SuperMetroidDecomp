using SuperMetroid.Core.Bosses;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Areas.Maridia;
using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core.Bosses.Draygon;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Animals;
using SuperMetroid.Core.Enemies.Chozo;
using SuperMetroid.Core.Enemies.Shaktool;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.World;

/// <summary>
/// The room's room objects: every family that spawns, sets up and runs them, the list of what the room holds and the
/// room-object update that advances each in the room's update order.
/// </summary>
/// <remarks>
/// A room object is not Samus's or an enemy's: it is the room's own, and it keeps running after whatever started it has
/// gone (a respawning grapple block grows back long after Samus has swung away). Which place each object holds, the order
/// the places update in and the loss of a spawn into a full room are the room's <see cref="Compatibility.RoomObjectPlaces"/>.
/// </remarks>
public sealed partial class RoomObjectSystem : IRoomObjects, ISamusRoomObjects
{
    /// <summary>Creates collision-triggered block room objects from Samus and projectile reactions.</summary>
    internal BlockReactionObjects BlockReactions { get; }

    /// <summary>The room's room objects at their places in the update order, shared by every room-object family.</summary>
    internal RoomObjectPlaceList Places { get; }

    /// <summary>Queues sound requests emitted by room object cues.</summary>
    internal RoomObjectSoundQueue Sounds { get; }

    /// <summary>Turns room objects' block draws into level changes and background picture updates.</summary>
    internal RoomObjectBlockDrawing Drawing { get; }

    /// <summary>Runs quicksand room objects, which take the room's room-object places.</summary>
    internal QuicksandObjects Quicksand { get; }

    /// <summary>Coordinates Shaktool's tunnel digging and block replacement room objects.</summary>
    internal ShaktoolObjects Shaktool { get; }

    /// <summary>Runs Tourian room object cues, including encounter scenery.</summary>
    internal TourianObjects Tourian { get; }

    /// <summary>Runs the Ceres escape's room objects: the elevator room's door seal (#2494).</summary>
    internal CeresEscapeObjects CeresEscape { get; }

    /// <summary>Controls escape animal room triggers and their persistent event.</summary>
    internal EscapeAnimalObjects EscapeAnimals { get; }

    /// <summary>Connects Chozo statue activity with its room FX and room-object state.</summary>
    internal ChozoStatueObjects ChozoStatue { get; }

    /// <summary>The room's scroll triggers and extensions.</summary>
    internal ScrollObjects Scrolls { get; }

    /// <summary>
    /// The room's door contacts (#2545): the door Samus entered, until the door transition goes through it, and her stand at
    /// the elevator's door, which the elevator takes on the next update. They live with the room, as its room objects do.
    /// </summary>
    internal RoomDoorContacts DoorContacts { get; } = new();

    /// <summary>Runs save, map, and refill station room interactions.</summary>
    internal StationObjects Stations { get; }

    /// <summary>Handles collectible item reveals, pickup, and persistence.</summary>
    internal CollectibleObjects CollectibleObjects { get; }

    /// <summary>The object at <paramref name="place"/> leaves the room, freeing its place.</summary>

    /// <inheritdoc/>
    BlockReactionObjects IRoomObjects.BlockReactions => BlockReactions;

    /// <inheritdoc/>
    RoomObjectSoundQueue IRoomObjects.Sounds => Sounds;

    /// <inheritdoc/>
    IRoomObjectDrawing IRoomObjects.Drawing => Drawing;

    /// <inheritdoc/>
    void IRoomObjects.DeleteObject(RoomObjectPlace place) => Ensure.NotNull(place).Delete();

    /// <inheritdoc/>
    BlockReactionObjects ISamusRoomObjects.BlockReactions => BlockReactions;

    /// <inheritdoc/>
    CollectibleObjects ISamusRoomObjects.CollectibleObjects => CollectibleObjects;

    /// <inheritdoc/>
    StationObjects ISamusRoomObjects.Stations => Stations;

    /// <inheritdoc/>
    ScrollObjects ISamusRoomObjects.Scrolls => Scrolls;

    /// <inheritdoc/>
    bool ISamusRoomObjects.EveryPlaceHeld => Places.IsFull;

    /// <inheritdoc/>
    QuicksandObjects ISamusRoomObjects.Quicksand => Quicksand;

    /// <inheritdoc/>
    IChozoStatueHand ISamusRoomObjects.ChozoStatueHand => ChozoStatue;

    /// <inheritdoc/>
    RoomDoorContacts ISamusRoomObjects.DoorContacts => DoorContacts;
}

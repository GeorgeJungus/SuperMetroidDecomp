using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The room's room-object owners that the room module and the domains below the room composition reach (#1395): the room-level
/// families, the shared sound queue and drawing, and the hooks the scripted room objects use. The room composition implements
/// it over every family; a domain above the room module reaches its own families through its own view.
/// </summary>
internal interface IRoomObjects
{
    /// <summary>Creates collision-triggered block room objects from Samus and projectile reactions.</summary>
    BlockReactionObjects BlockReactions { get; }

    /// <summary>Queues sound requests emitted by room object cues.</summary>
    RoomObjectSoundQueue Sounds { get; }

    /// <summary>Turns room objects' block draws into level changes and background picture updates.</summary>
    IRoomObjectDrawing Drawing { get; }

    /// <summary>Releases the place.</summary>
    void DeleteObject(RoomObjectPlace place);
}

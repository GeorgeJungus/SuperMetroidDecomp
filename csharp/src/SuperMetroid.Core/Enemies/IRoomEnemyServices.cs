using SuperMetroid.Core.Enemies.Chozo;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// The game-state services enemy AI calls during a room: the union of every child operation's
/// service contract plus the RNG, events, defeated bosses and room-object presence the AI uses directly.
/// </summary>
public interface IRoomEnemyServices : IChozoStatueRoomServices, IMotherBrainRoomServices
{
    /// <summary>The story events that have happened.</summary>
    IStoryEvents Events { get; }
}

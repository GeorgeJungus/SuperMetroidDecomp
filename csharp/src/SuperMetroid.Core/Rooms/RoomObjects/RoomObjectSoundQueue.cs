namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// How the room objects queue their sound and music requests. A request joins the update's <see cref="GameplayAudioRequests"/> as the room object makes it, after every
/// request made before it by any system, as the room objects call the game's sound queue directly.
/// </summary>
internal sealed partial class RoomObjectSoundQueue
{
    /// <summary>The update's audio requests the room objects' requests join: the runtime's.</summary>
    internal GameplayAudioRequests Requests { get; }

    /// <summary>Queues <paramref name="soundEffect"/> at <paramref name="Priority"/> now.</summary>
    internal void Queue(SoundEffectId soundEffect, SoundRequestPriority Priority) => Requests.QueueSound(soundEffect, Priority);
}

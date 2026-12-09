namespace SuperMetroid.Core.Enemies;

/// <summary>
/// How the enemies queue their sound and music requests, plus the music the room's enemies start when the room loads.
/// </summary>
/// <remarks>
/// Every enemy, boss, enemy projectile and drop queues its sound or music the moment it makes the request, as the game
/// does: the request joins the update's <see cref="GameplayAudioRequests"/> after every request made before it, by an
/// enemy or by any other system, so the enemies' requests arrive in the order the enemies run, and two requests of one
/// enemy or species in the same update are both queued. Nothing is held for the end of the enemy pass or merged with
/// another request. The sound queues admit requests by how full they already are, so this order decides which requests a
/// full queue drops.
/// </remarks>
internal sealed partial class EnemyAudioQueue
{
    /// <summary>The update's audio requests the enemies' requests join: the runtime's.</summary>
    internal GameplayAudioRequests Requests { get; }

    /// <summary>Queues <paramref name="soundEffect"/> now, after the update's earlier sound requests.</summary>
    internal void QueueEnemySound(SoundEffectId soundEffect, SoundRequestPriority priority) =>
        Requests.QueueSound(soundEffect, priority);
}

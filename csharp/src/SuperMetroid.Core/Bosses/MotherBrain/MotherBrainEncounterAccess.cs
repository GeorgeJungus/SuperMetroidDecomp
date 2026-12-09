using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>Mother Brain's state lookups, body and brain animation setters, timers and room-object requests.</summary>
internal sealed partial class MotherBrainEncounterAccess
{
    /// <summary>Starts the brain animation that begins at <paramref name="segment"/>.</summary>
    internal static void SetMotherBrainBrainAnimation(MotherBrainEnemyState state, MotherBrainHeadSegment segment) =>
        state.Brain.Start(MotherBrainAnimations.HeadStartingWith(segment));

    /// <summary>Restarts the body enemy on <paramref name="segment"/> with its initial timer.</summary>
    internal static void SetMotherBrainBodyAnimation(MotherBrainEnemyState state, MotherBrainBodySegment segment)
    {
        state.BodyPlayback = EnemyAnimationPlayback.Start(state.Body, MotherBrainAnimations.BodyStartingWith(segment));
    }
}

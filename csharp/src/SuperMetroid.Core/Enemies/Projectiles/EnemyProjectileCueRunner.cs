using SuperMetroid.Core.Animation;

namespace SuperMetroid.Core.Enemies.Projectiles;

/// <summary>
/// Who carries out the events a typed projectile animation raises (#1760, #2571), bound to the animation when its owner
/// creates it: the family's cue owner (<see cref="IEnemyProjectileCues{TCue}"/>, or
/// <see cref="IEnemyProjectileBranchingCues{TSegment, TCue}"/> when its reaction continues the play elsewhere), the engine
/// for a family whose events are only the shared <see cref="EnemyProjectileCommonCue"/> events, or nobody for a family
/// whose timelines raise none. The animation runs its runner, so no event is routed by the type of the projectile's
/// behaviour.
/// </summary>
/// <typeparam name="TSegment">The family's segment identity.</typeparam>
/// <typeparam name="TEvent">The family's events.</typeparam>
internal abstract partial class EnemyProjectileCueRunner<TSegment, TEvent>
    where TSegment : struct
    where TEvent : notnull
{
    /// <summary>The runner that hands each event to <paramref name="owner"/>, whose reaction never continues the play elsewhere.</summary>
    internal static EnemyProjectileCueRunner<TSegment, TEvent> By(IEnemyProjectileCues<TEvent> owner) => new ByOwner(Ensure.NotNull(owner));

    /// <summary>Hands each event to a cue owner that runs on.</summary>
    /// <param name="owner">The family's cue owner.</param>
    private sealed partial class ByOwner(IEnemyProjectileCues<TEvent> owner) : EnemyProjectileCueRunner<TSegment, TEvent>
    {
    }
}

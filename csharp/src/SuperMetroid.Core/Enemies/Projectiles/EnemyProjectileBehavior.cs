namespace SuperMetroid.Core.Enemies.Projectiles;

/// <summary>
/// What a kind of enemy projectile does (#1760): how it moves itself under each motion it reaches, the animation
/// a shot that destroys it starts and the one touching Samus starts. Its spawner binds it to the projectile at spawn and
/// starts the animation it chooses; the projectile engine then runs the projectile through it without naming any kind.
/// <para>
/// A behaviour handles the cues its kinds' animations publish by implementing <see cref="IEnemyProjectileCues{TCue}"/>
/// for each cue type they publish, or <see cref="IEnemyProjectileBranchingCues{TSegment, TCue}"/> where a cue continues
/// the animation elsewhere; the engine handles the shared <see cref="EnemyProjectileCommonCue"/> for every kind.
/// </para>
/// <para>
/// A behaviour of this class itself is a kind that never moves itself and whose animations publish only shared cues;
/// families that move their projectiles derive from <see cref="EnemyProjectileMotionBehavior{TMotion}"/>, which owns their
/// typed motions (#1843).
/// </para>
/// </summary>
internal partial class EnemyProjectileBehavior
{
    /// <summary>Creates the animation a destroying shot starts, or null when the kind plays the shared delete animation.</summary>
    private readonly Func<EnemyProjectileAnimation>? _shot;

    /// <summary>Creates the animation touching Samus starts, or null when the kind has no touch animation of its own.</summary>
    private readonly Func<EnemyProjectileAnimation>? _touch;

    /// <summary>A kind that reacts to shots and Samus's touch with the animations the factories create.</summary>
    /// <param name="shot">The animation a destroying shot starts, or null for the shared delete animation.</param>
    /// <param name="touch">The animation touching Samus starts, or null when the kind has none of its own.</param>
    internal EnemyProjectileBehavior(Func<EnemyProjectileAnimation>? shot = null, Func<EnemyProjectileAnimation>? touch = null)
    {
        _shot = shot;
        _touch = touch;
    }

    /// <summary>
    /// The motion a projectile of <paramref name="kind"/> starts with when its spawner binds this behaviour to it (#1843),
    /// or null when it starts holding still. A kind of this class itself never moves itself.
    /// </summary>
    /// <param name="kind">What the freshly spawned projectile is.</param>
    internal virtual EnemyProjectileMotion? InitialMotion(RoomEnemyProjectileKind kind) => null;
}

namespace SuperMetroid.Core.Enemies.Projectiles;

/// <summary>
/// A projectile behaviour that carries out the cues of type <typeparamref name="TCue"/> its kinds' typed animations
/// publish (#1760).
/// </summary>
/// <typeparam name="TCue">The cues of the animation family.</typeparam>
internal interface IEnemyProjectileCues<in TCue>
{
}

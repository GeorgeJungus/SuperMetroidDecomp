using SuperMetroid.Core.Enemies.Projectiles;
namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The random choices of Mother Brain's fight, her ascent and the baby metroid's scenes: holds, dust, the hand beam's
/// scatter, her attack choices and the chances her late phases take on the random sample (#1619).
/// </summary>
internal static partial class MotherBrainRandomDefinitions
{
    /// <summary>A rotting corpse's dust offset, 0 through 31 pixels added to the brain's X less sixteen.</summary>
    internal static readonly RandomSampleField CorpseDustOffset = RandomSampleField.OneOf(32);

    /// <summary>
    /// The escape door's dust after her death: one in four shows smoke; the rest a small explosion.
    /// </summary>
    internal static readonly RandomChance EscapeDoorDustSmokes = RandomChance.Lowest(16384, RandomSampleField.Whole);

    /// <summary>
    /// The animation a mixed death explosion plays (<see cref="DustExplosionAnimation"/>): every
    /// sample below 16384, a quarter, the small explosion; every sample from 57344, an eighth, the big explosion; and
    /// every other the smoke.
    /// </summary>
    internal static readonly WeightedRandomChoice<DustExplosionAnimation> MixedDeathExplosionAnimation = new(
        RandomSampleField.RangePart(8),
        new(2, DustExplosionAnimation.SmallExplosion),
        new(5, DustExplosionAnimation.Smoke),
        new(1, DustExplosionAnimation.BigExplosion));
}

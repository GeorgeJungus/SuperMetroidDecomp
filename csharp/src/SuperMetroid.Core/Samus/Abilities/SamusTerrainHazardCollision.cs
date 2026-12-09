using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Abilities;

/// <summary>
/// The damage spike terrain deals Samus.
/// </summary>
/// <remarks>
/// Solid spike blocks are handled synchronously by the directional movement step.
/// Spike-air is deliberately different: the inside-block reaction samples Samus's bottom, center, and
/// top points during the input phase, before movement. Keeping both checks
/// here prevents their similar damage values from erasing that timing distinction.
/// </remarks>
public static partial class SamusTerrainHazardCollision
{
    /// <summary>Applies the solid spike reactions after a solid spike block of <paramref name="level"/> is contacted.</summary>
    /// <param name="level">The room's level, whose heavy spikes may be harmless.</param>
    /// <param name="samus">Samus, whom a damaging spike hurts.</param>
    /// <param name="block">The contacted spike block.</param>
    internal static void ApplySolidSpikeCollision(
        RoomLevelData level,
        SamusState samus,
        RoomCollisionBlock block)
    {
        if (!samus.InvincibilityTimer.IsZero)
            return;

        // Every other spike-block reaction, and a spike with no reaction, is harmless.
        if (block.Behavior.Spike is not { } spike ||
            !SpikeHazardDefinitions.DamagingSpikeBlocks.TryGetValue(spike, out SpikeBlockBehavior behavior))
            return;
        // Heavy spikes are harmless in a level whose heavy spikes do no damage.
        if (behavior == SpikeBlockBehavior.Heavy && !level.HeavySpikesDamage)
            return;
        PublishDamage(samus, behavior == SpikeBlockBehavior.Light ? SpikeHazardDefinitions.LightSpikeDamage : SpikeHazardDefinitions.HeavySpikeDamage);
    }

    /// <summary>Applies spike damage and the invincibility, knockback duration, and facing-dependent direction side effects.</summary>
    private static void PublishDamage(
        SamusState samus,
        int wholeDamage)
    {
        samus.PeriodicDamage.Accumulate(EnergyAmount.FromEnergy(wholeDamage));
        samus.InvincibilityTimer = WrappingCountdown.Start(SpikeHazardDefinitions.InvincibilityFrames);
        samus.KnockbackHold = UpdateCountdown.For(SpikeHazardDefinitions.KnockbackFrames);

        // A right-facing pose is knocked left, and every other pose, front-facing ones included, is knocked right.
        samus.KnockbackXDirection = SamusPoseMetadata.ReadFacingDirection(samus) == SamusFacingDirection.Right
            ? KnockbackHorizontalDirection.Left
            : KnockbackHorizontalDirection.Right;
    }
}

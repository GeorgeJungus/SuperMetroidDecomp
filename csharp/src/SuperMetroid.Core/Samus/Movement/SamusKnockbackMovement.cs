using SuperMetroid.Core.Input;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// Samus's humanoid and morphed knockback in air, water and lava, plus the
/// humanoid-only damage-boost escape route.
/// </summary>
/// <remarks>
/// A knockback sends Samus away from what hurt her, from the side it lay on, for the knockback's time, and she leaves
/// it by its pose's own input.
/// </remarks>
public static partial class SamusKnockbackMovement
{
    /// <summary>
    /// Applies the only cross-family transition in the knockback input transitions: Jump plus the
    /// direction opposite the knockback pose enters a damage boost and restores normal movement.
    /// </summary>
    public static void ApplyDamageBoostTransition(
        SamusState samus,
        SamusPoseId targetPose)
    {
        Ensure.NotNull(samus);
        // The input phase selects a prospective pose; it does not mutate the live movement type.
        // The owning transition step must resolve higher-priority expiry first.

        // The damage boost returns only her movement to her pose. The conditional jump
        // reset in the pose handling does not run for a merely prospective type change.
        // Preserve velocity and hurt values until the common expiry handoff consumes them.
        samus.ChangePose(targetPose);
        SamusPoseMetadata.RefreshCollisionRadii(samus);
        samus.Knockback = samus.Knockback.HandBack();
    }

    /// <summary>Installs the normal jump of the same facing that a damage boost's input selects.</summary>
    /// <param name="samus">The damage-boosting Samus.</param>
    /// <param name="targetPose">The neutral or forward normal jump the damage boost leaves by.</param>
    /// <param name="controllerNewInput">This frame's newly pressed actions, which the normal jump reads.</param>
    public static void ApplyDamageBoostPoseTransition(
        SamusState samus,
        SamusPoseId targetPose,
        GameplayAction controllerNewInput)
    {
        Ensure.NotNull(samus);

        // Both target families have the same radius. The pose change nevertheless runs
        // their ordinary setup: it preserves the live jump velocity,
        // reselects the acceleration mode from extra run speed, and can start a spark from
        // stored shine. The selected target's frame delays start at frame zero.
        samus.ChangePose(targetPose);
        SamusPoseMetadata.RefreshCollisionRadii(samus);
        // A windup the setup begins changes her to its own pose, starting its own animation.
        SamusAerialPoseTransitions.InitializeInstalledNormalJumpPose(samus, SamusMovementType.DamageBoost, controllerNewInput);
    }
}

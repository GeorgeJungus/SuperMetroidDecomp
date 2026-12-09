using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Samus.Movement;

namespace SuperMetroid.Core.Samus.Poses;

/// <summary>
/// The steps Samus's pose setups (<see cref="SamusPoseTransitionSetup"/>) and her responses to input that chooses no new
/// pose (<c>SamusNoTransitionSetup</c>) run (#2571): each reads her state, the pose it sets up and what the update
/// gives it, the controller's actions, the frame counter and the moonwalk setting, so the setups run through the pose
/// phase without naming it.
/// </summary>
internal sealed partial class SamusPoseSetupSteps
{
    /// <summary>Supplies the held and newly pressed controller buttons.</summary>
    private readonly ISetupInputs _playerActions;
    /// <summary>Provides the frame counter the posture probes read.</summary>
    private readonly ISetupInputs _clock;
    /// <summary>Whether the player's options let her moonwalk.</summary>
    private readonly Func<bool> _moonwalkEnabled;

    /// <summary>What the setups read of the update: its buttons and its frame counter.</summary>
    private interface ISetupInputs
    {
        /// <summary>The buttons held.</summary>
        GameplayAction Current { get; }

        /// <summary>The buttons newly pressed.</summary>
        GameplayAction NewlyPressed { get; }

        /// <summary>The frame counter.</summary>
        int Counter { get; }
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.StartJump"/> setup.</summary>
    internal void SetUpStartJump(SamusState samus, SamusPoseId targetPose)
    {
        // Every standing turn on the ground, the aimed turns and the moonwalk turns among them, continues taking
        // the standing pose's input transitions, which can interrupt the art with either same-facing spin or
        // neutral jump; the landings expose the same standing input transitions while their brief transitions
        // are active. Preserve newly pressed Shoot as well: the normal-jump setup owns the simultaneous
        // Jump+Fire bridge when the selected body is SamusMovementType.NormalJumping.
        SamusAerialPoseTransitions.ApplyOrdinaryJumpTransition(samus, targetPose, _playerActions.NewlyPressed);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.JumpFromCrouch"/> setup.</summary>
    internal void SetUpJumpFromCrouch(SamusState samus, SamusPoseId targetPose, SamusTerrain terrain)
    {
        // The crouched aim poses use the ordinary neutral-jump transition
        // art for every crouched aim direction, keeping the crouching-turn poses' ten-pixel adjustment.
        SamusPosturePoseTransitions.ApplyCrouchJumpTransition(samus, terrain, targetPose, _clock.Counter);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.StartDamageBoost"/> setup.</summary>
    internal static void SetUpStartDamageBoost(SamusState samus, SamusPoseId targetPose)
    {
        // The accepted pose restores normal movement while
        // preserving the hurt arc and remaining timer.
        SamusKnockbackMovement.ApplyDamageBoostTransition(samus, targetPose);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.JumpFromDamageBoost"/> setup.</summary>
    internal void SetUpJumpFromDamageBoost(SamusState samus, SamusPoseId targetPose)
    {
        SamusKnockbackMovement.ApplyDamageBoostPoseTransition(samus, targetPose, _playerActions.NewlyPressed);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.StartMoonwalkTurnToSpinJump"/> setup.</summary>
    internal static void SetUpStartMoonwalkTurnToSpinJump(SamusState samus)
    {
        // The stable moonwalk poses' input transitions select a generic
        // reversal target. The reversal check validates it against the old
        // shot direction, folds momentum, and leaves the moonwalk turn-jump poses
        // grounded until either its input transitions or the turn transition starts the jump.
        SamusGroundedPoseTransitions.ApplyMoonwalkTurnToSpinJump(samus);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.ChangeMoonwalkPose"/> setup.</summary>
    internal void SetUpChangeMoonwalkPose(SamusState samus, SamusPoseId targetPose)
    {
        SamusGroundedPoseTransitions.ApplyMoonwalkPoseChange(samus, targetPose, _moonwalkEnabled());
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.StartRunning"/> setup.</summary>
    internal static void SetUpStartRunning(SamusState samus, SamusPoseId targetPose)
    {
        SamusGroundedPoseTransitions.StartRunning(samus, targetPose);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.ChangeGroundedAim"/> setup.</summary>
    internal static void SetUpChangeGroundedAim(SamusState samus, SamusPoseId targetPose)
    {
        SamusGroundedPoseTransitions.ApplyGroundedAimTransition(samus, targetPose);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.TurnOnGround"/> setup.</summary>
    internal void SetUpTurnOnGround(SamusState samus, SamusPoseId targetPose)
    {
        // Ceres releases controls while the forward-facing pose is still active. Its own input transitions map
        // Left/Right to generic turning poses; the reversal check recognizes the old front-facing pose, which
        // faces neither way, and keeps that target.
        SamusGroundedPoseTransitions.ApplyGroundedTurn(samus, targetPose, _playerActions.Current);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.CrouchOrStand"/> setup.</summary>
    internal void SetUpCrouchOrStand(SamusState samus, SamusPoseId targetPose, SamusTerrain terrain)
    {
        SamusPosturePoseTransitions.ApplyPostureTransition(samus, terrain, targetPose, _clock.Counter);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.StandFromCrouch"/> setup.</summary>
    internal void SetUpStandFromCrouch(SamusState samus, SamusPoseId targetPose, SamusTerrain terrain)
    {
        // These direct facing-normal poses bypass the animated
        // aimed standing-transition family, but still run pose-expansion
        // collision before installing the final standing body.
        SamusPosturePoseTransitions.ApplyDirectCrouchToStandingTransition(samus, terrain, targetPose,
            _clock.Counter);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.MorphOrUnmorph"/> setup.</summary>
    internal void SetUpMorphOrUnmorph(SamusState samus, SamusPoseId targetPose, SamusTerrain terrain)
    {
        SamusPosturePoseTransitions.ApplyMorphTransition(samus, terrain, targetPose, _clock.Counter);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.ChangeBallPose"/> setup.</summary>
    internal static void SetUpChangeBallPose(SamusState samus, SamusPoseId targetPose)
    {
        // These six poses all share one animation.
        // The setup preserves frame/timer and applies turning
        // reversal momentum only when direction actually changes.
        SamusPosturePoseTransitions.ApplyMorphBallPoseChange(samus, targetPose);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.JumpSpringBall"/> setup.</summary>
    internal static void SetUpJumpSpringBall(SamusState samus, SamusPoseId targetPose)
    {
        SamusPosturePoseTransitions.ApplySpringBallJump(samus, targetPose);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.FallFromUnmorph"/> setup.</summary>
    internal void SetUpFallFromUnmorph(SamusState samus, SamusPoseId targetPose, SamusTerrain terrain)
    {
        // An animation- or collision-selected falling body unmorphs through ordinary expansion collision and keeps
        // falling; posture transitions have no input transitions.
        SamusPosturePoseTransitions.ApplyUnmorphToFallingTransition(samus, terrain, targetPose,
            _clock.Counter);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.TurnInAir"/> setup.</summary>
    internal void SetUpTurnInAir(SamusState samus, SamusTerrain terrain)
    {
        // The input transitions select the generic jumping and falling turns. The turn
        // reads the source pose's shot direction, chooses the exact
        // aimed aerial turn art when needed, folds momentum, and runs compact
        // pose-expansion collision before committing the turn.
        SamusAerialPoseTransitions.ApplyAerialTurn(samus, terrain, _clock.Counter);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.ChangeSpinDirection"/> setup.</summary>
    internal static void SetUpChangeSpinDirection(SamusState samus, SamusPoseId targetPose)
    {
        SamusAerialPoseTransitions.ApplySpinJumpDirectionTransition(samus, targetPose);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.AimFromSpin"/> setup.</summary>
    internal void SetUpAimFromSpin(SamusState samus, SamusPoseId targetPose, SamusTerrain terrain)
    {
        // Aim and Fire cancel both compact spin and wall-
        // jump bodies through the same normal-jump setup without
        // restarting the jump arc. The wall-jump Shot transition, for example, maps Shot
        // directly from the right wall jump to the right gun-extended normal jump. The jump's start performs
        // changed-pose collision for every radius expansion; a rejected
        // body leaves the compact source pose installed.
        SamusAerialPoseTransitions.ApplySpinOrWallJumpToNormalJumpTransition(samus, terrain, targetPose,
            _clock.Counter, _playerActions.NewlyPressed);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.ChangeAerialAim"/> setup.</summary>
    internal static void SetUpChangeAerialAim(SamusState samus, SamusPoseId targetPose)
    {
        SamusAerialPoseTransitions.ApplySameFacingAerialTransition(samus, targetPose);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.ChangeCompactAerialPose"/> setup.</summary>
    internal void SetUpChangeCompactAerialPose(SamusState samus, SamusPoseId targetPose, SamusTerrain terrain)
    {
        SamusAerialPoseTransitions.ApplyCompactAerialTransition(samus, terrain, targetPose, _clock.Counter);
    }

    /// <summary>Runs a shinespark windup's direction setup, launching the spark <paramref name="direction"/> names the way the target faces.</summary>
    internal static void SetUpAimShinespark(SamusState samus, SamusPoseId targetPose, ShinesparkLaunchDirection direction)
    {
        // These are ordinary held/new input transitions, but
        // their transition hands her movement to a special owner instead of
        // invoking a normal movement-type setup.
        SamusAerialPoseTransitions.ApplyShinesparkDirectionTransition(samus, direction.For(SamusPoseMetadata.ReadFacingDirection(targetPose)));
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.ChangeDraygonGrabbedPose"/> setup.</summary>
    internal static void SetUpChangeDraygonGrabbedPose(SamusState samus, SamusPoseId targetPose)
    {
        // Both sets of input transitions stay within one facing; the change keeps it and starts the target's
        // own animation.
        SamusPoseMetadata.ApplyDraygonGrabbedPoseChange(samus, targetPose);
    }

    /// <summary>Runs the <see cref="SamusPoseTransitionSetup.StandUpFromDraygonHold"/> setup.</summary>
    internal void SetUpStandUpFromDraygonHold(SamusState samus, SamusPoseId targetPose, SamusTerrain terrain)
    {
        SamusPosturePoseTransitions.ApplyDraygonHoldStandUp(samus, terrain, targetPose, _clock.Counter);
    }
}

using System.Collections.Frozen;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Poses;

/// <summary>Reads of Samus's pose definitions (<see cref="SamusPoseDefinitions"/>): collision radii, facing and movement, and the per-pose facts her movement consults, including the bomb-jump direction publication.</summary>
internal static partial class SamusPoseMetadata
{
    /// <summary>The morphing transitions, from <see cref="SamusPoseFamilyDefinitions.MorphingTransitionPoses"/>.</summary>
    private static readonly FrozenSet<SamusPoseId> MorphingTransitionPoses = SamusPoseFamilyDefinitions.MorphingTransitionPoses.ToFrozenSet();

    /// <summary>The shinespark flights, from <see cref="SamusPoseFamilyDefinitions.ShinesparkPoses"/>.</summary>
    private static readonly FrozenSet<SamusPoseId> ShinesparkPoses = SamusPoseFamilyDefinitions.ShinesparkPoses.ToFrozenSet();

    /// <summary>The poses an elevator arms under, from <see cref="SamusPoseFamilyDefinitions.ElevatorArmingPoses"/>.</summary>
    private static readonly FrozenSet<SamusPoseId> ElevatorArmingPoses = SamusPoseFamilyDefinitions.ElevatorArmingPoses.ToFrozenSet();

    /// <summary>True for the six shinespark flights.</summary>
    public static bool IsShinesparkPose(SamusPoseId pose) => ShinesparkPoses.Contains(pose);

    /// <summary>True for the poses an elevator arms under: the power-suit front view and the standing poses.</summary>
    public static bool ArmsElevator(SamusPoseId pose) => ElevatorArmingPoses.Contains(pose);

    /// <summary>
    /// Sets Samus's collision radius: every pose is five pixels wide each way and has its own vertical radius.
    /// </summary>
    public static void RefreshCollisionRadii(SamusState samus) => RefreshCollisionRadii(samus, samus.Pose);

    /// <summary>
    /// Publishes <paramref name="pose"/>'s collision radii as hers: the pose a posture change changes her to, whose radius
    /// its alignment probe takes before the change starts the pose's animation where the alignment leaves her (#2553).
    /// </summary>
    /// <param name="samus">Samus, whose live radii change.</param>
    /// <param name="pose">The pose whose radii she takes.</param>
    internal static void RefreshCollisionRadii(SamusState samus, SamusPoseId pose)
    {
        samus.Kinematics.Radius = new(SamusPoseCollisionDefinitions.HorizontalRadius, ReadPoseYRadius(pose));
    }

    /// <summary>Reads a prospective pose's radius without publishing it to live collision state.</summary>
    /// <exception cref="InvalidOperationException">The pose is undefined.</exception>
    public static int ReadPoseYRadius(SamusPoseId pose) => SamusPoseTraits.Of(pose).VerticalRadius;

    /// <summary>The way the current pose faces.</summary>
    public static SamusFacingDirection ReadFacingDirection(SamusState samus) =>
        ReadFacingDirection(samus.InitializedPose);

    /// <summary>The way an arbitrary current or prospective pose faces.</summary>
    public static SamusFacingDirection ReadFacingDirection(SamusPoseId pose) => SamusPoseTraits.Of(pose).Facing;

    /// <summary>Whether the current pose faces <paramref name="direction"/>.</summary>
    public static bool IsFacing(SamusState samus, SamusFacingDirection direction) =>
        ReadFacingDirection(samus) == direction;

    /// <summary>Left-facing query for an arbitrary pose without mutating live state.</summary>
    public static bool IsFacingLeft(SamusPoseId pose) =>
        ReadFacingDirection(pose) == SamusFacingDirection.Left;

    /// <summary>Whether <paramref name="pose"/>'s definition moves as <paramref name="movement"/>.</summary>
    /// <exception cref="InvalidOperationException">The pose is undefined.</exception>
    private static bool Moves(SamusPoseId pose, SamusMovementType movement) => ReadMovementType(pose) == movement;

    /// <summary>Whether <paramref name="pose"/>'s definition faces <paramref name="facing"/> and moves as <paramref name="movement"/>.</summary>
    /// <exception cref="InvalidOperationException">The pose is undefined.</exception>
    private static bool FacesAndMoves(SamusPoseId pose, SamusFacingDirection facing, SamusMovementType movement)
    {
        SamusPoseDefinition definition = SamusPoseTraits.Of(pose);
        return definition.Facing == facing && definition.Movement == movement;
    }

    /// <summary>
    /// Reads and validates the current pose's movement type, which selects the one movement Samus runs.
    /// </summary>
    public static SamusMovementType ReadMovementType(SamusState samus)
    {
        return ReadMovementType(samus.InitializedPose);
    }

    /// <summary>
    /// Reads a prospective pose's movement type without mutating Samus.
    /// An undefined pose fails here, before it can be mistaken for a valid gameplay state downstream.
    /// </summary>
    public static SamusMovementType ReadMovementType(SamusPoseId pose) => SamusPoseTraits.Of(pose).Movement;

    /// <summary>What Samus's pose does with her arm cannon.</summary>
    public static SamusPoseAim ReadAim(SamusState samus) => ReadAim(samus.Pose);

    /// <summary>
    /// The direction Samus's pose aims her arm cannon, or none for a pose that fires nothing (turning or shooting
    /// disabled).
    /// </summary>
    public static SamusProjectileDirection? ReadAimDirection(SamusState samus) => ReadAim(samus) is SamusPoseAim.Aiming aiming ? aiming.Direction : null;

    /// <summary>What a current or prospective pose does with Samus's arm cannon.</summary>
    public static SamusPoseAim ReadAim(SamusPoseId pose) => SamusPoseTraits.Of(pose).Aim;

    /// <summary>True for the four right-facing standing poses that move as <see cref="SamusMovementType.Standing"/>.</summary>
    public static bool IsRightFacingStandingPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.RightFacingStanding);

    /// <summary>True for the four left-facing standing poses that move as <see cref="SamusMovementType.Standing"/>.</summary>
    public static bool IsLeftFacingStandingPose(SamusPoseId pose) => IsRightFacingStandingPose(SamusPoseMirror.Of(pose));

    /// <summary>
    /// The suit's front-view pose, as facing forward and the Zebes start setup both select it. The Gravity and Varia suits
    /// have equal precedence: either selects the shared suited pose <see cref="SamusPoseId.ForwardFacingSuitedPose"/>.
    /// </summary>
    private static SamusPoseId ForwardFacingPose(SamusState samus) =>
        samus.EquippedItems.HasAny(SamusEquipmentFlags.VariaSuit | SamusEquipmentFlags.GravitySuit)
            ? SamusPoseId.ForwardFacingSuitedPose
            : SamusPoseId.ForwardFacingPowerSuitPose;

    /// <summary>
    /// Applies the movement/animation subset of facing Samus forward.
    /// </summary>
    /// <remarks>
    /// This covers the pose the equipment chooses, its animation, the lift its radius sets and every motion value the
    /// setup clears. It does not set the collision radius; the next input phase's radius update does. Facing forward also
    /// locks the player out of Samus's control, ends the grapple, clears the beam flare and reloads the suit shade before
    /// her first displayed frame; this setup does none of those, and each sequence that faces her forward does what it
    /// needs (the elevator's setup locks the player out, <c>SetupForElevator</c>).
    /// </remarks>
    public static void ApplyForwardFacingPoseSetup(SamusState samus)
    {
        samus.ChangePose(ForwardFacingPose(samus));

        // This forced owner shifts history even when already facing forward.
        // It does not finish as an ordinary input transition does.
        samus.CommitPoseHistory();

        // Unless her live radius, still the previous pose's, is already the front view's,
        // Samus is lifted, her current and previous Y both.
        if (samus.Kinematics.Radius.Y != SamusPoseCollisionDefinitions.ForwardFacingYRadius)
        {
            samus.Kinematics.Position -= new Offset16<RoomPixels>(0, SamusPoseCollisionDefinitions.ForwardFacingSetupLift);
            samus.WritePreviousYPosition(samus.Kinematics.Position.Y.Whole);
        }

        samus.HorizontalSpeed.ExtraRunSpeed = default;
        samus.HorizontalSpeed.BaseSpeed = default;
        samus.HorizontalSpeed.AccelerationMode = SamusAccelerationMode.Accelerating;
        samus.Kinematics.VerticalVelocity = SamusVerticalVelocity.Still;
        samus.MorphBallBounceState = null;
    }

    /// <summary>
    /// True for the right-facing poses that move as <see cref="SamusMovementType.Running"/>: the unaimed, gun-extended and
    /// diagonally aimed runs. The gun-extended run belongs here even though its name describes firing: the game moves its
    /// body through exactly the same running physics as the unaimed and aimed running poses.
    /// </summary>
    public static bool IsRightFacingRunningPose(SamusPoseId pose) =>
        FacesAndMoves(pose, SamusFacingDirection.Right, SamusMovementType.Running);

    /// <summary>True for the left-facing poses that move as <see cref="SamusMovementType.Running"/>.</summary>
    public static bool IsLeftFacingRunningPose(SamusPoseId pose) =>
        FacesAndMoves(pose, SamusFacingDirection.Left, SamusMovementType.Running);

    /// <summary>
    /// True for the three poses whose artwork faces left while the moonwalking body travels
    /// right. The naming is intentionally visual; <see cref="ReadFacingDirection(SamusPoseId)"/> answers right.
    /// </summary>
    public static bool IsMoonwalkingFacingLeftPose(SamusPoseId pose) => IsMoonwalkingFacingRightPose(SamusPoseMirror.Of(pose));

    /// <summary>True for the three right-facing moonwalk poses that travel left.</summary>
    public static bool IsMoonwalkingFacingRightPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.MoonwalkingFacingRight);

    /// <summary>
    /// Applies one ordinary Draygon-held transition. Every admitted pose stays within one facing, retains the standing radius, and restarts the
    /// target's animation at its start through the normal pose setup.
    /// </summary>
    /// <remarks>
    /// The left-facing grabbed poses' input transitions reach only left-facing grabbed poses, and the right-facing ones only
    /// right-facing; Draygon's owner AI performs facing changes by re-entering its grabbed movement directly.
    /// </remarks>
    public static void ApplyDraygonGrabbedPoseChange(SamusState samus, SamusPoseId targetPose)
    {
        samus.ChangePose(targetPose);
        RefreshCollisionRadii(samus);
    }

    /// <summary>True for the right-facing poses that move as <see cref="SamusMovementType.RanIntoWall"/>.</summary>
    public static bool IsRightFacingRanIntoWallPose(SamusPoseId pose) =>
        FacesAndMoves(pose, SamusFacingDirection.Right, SamusMovementType.RanIntoWall);

    /// <summary>True for the left-facing poses that move as <see cref="SamusMovementType.RanIntoWall"/>.</summary>
    public static bool IsLeftFacingRanIntoWallPose(SamusPoseId pose) =>
        FacesAndMoves(pose, SamusFacingDirection.Left, SamusMovementType.RanIntoWall);

    /// <summary>True for right-facing aimed normal-jump landing <see cref="SamusPoseId.LandingAimUpRightPose"/>, <see cref="SamusPoseId.LandingAimDiagonalUpRightPose"/> and <see cref="SamusPoseId.LandingAimDiagonalDownRightPose"/>.</summary>
    public static bool IsRightFacingAimedLandingPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.RightFacingAimedLanding);

    /// <summary>
    /// True for the complete right-facing landing set that shares the ordinary standing
    /// input transitions: normal, spin, aimed up, diagonally up and diagonally down, and firing.
    /// Every pose change that tests for a landing reads this set, so each of these landings keeps standing's crouch,
    /// turn, run and wall-probe exits.
    /// </summary>
    public static bool IsRightFacingLandingPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.RightFacingLanding) ||
        IsRightFacingAimedLandingPose(pose);

    /// <summary>True for the complete mirrored left-facing landing set.</summary>
    public static bool IsLeftFacingLandingPose(SamusPoseId pose) => IsRightFacingLandingPose(SamusPoseMirror.Of(pose));

    /// <summary>True for the two morphing transitions, which start Samus's morph.</summary>
    public static bool IsMorphingTransitionPose(SamusPoseId pose) => MorphingTransitionPoses.Contains(pose);

    /// <summary>True for the four drained crouching and standing bodies that Mother Brain's attack puts her in.</summary>
    public static bool IsDrainedPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.Drained);

    /// <summary>True for the wall-jumping launch poses, those that move as <see cref="SamusMovementType.WallJumping"/>.</summary>
    public static bool IsWallJumpPose(SamusPoseId pose) => Moves(pose, SamusMovementType.WallJumping);

    /// <summary>
    /// True for the stable spin-jumping bodies, those that move as <see cref="SamusMovementType.SpinJumping"/>: the
    /// ordinary spin, Space Jump and Screw Attack facing either way. The input transitions use the ordinary spin jump as
    /// generic outputs; the spin-jump setup can then substitute Space Jump or Screw Attack without changing the movement
    /// step.
    /// </summary>
    public static bool IsSpinJumpPose(SamusPoseId pose) => Moves(pose, SamusMovementType.SpinJumping);

    /// <summary>
    /// True for the normal-jump launch bodies that begin a shinespark wind-up while Samus holds stored shine: the neutral
    /// jump and the jumps aimed up and diagonally up, facing either way.
    /// </summary>
    public static bool BeginsShinesparkFromStoredShine(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.StoredShineShinesparkStart);

    /// <summary>True only for the two Screw Attack animation poses.</summary>
    public static bool IsScrewAttackPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.ScrewAttack);

    /// <summary>
    /// A respawning bomb block's collision breaks the block when the boost
    /// stage is active or Samus is screw attacking or shinesparking.
    /// </summary>
    public static bool BreaksCollisionBombBlocks(SamusState samus) =>
        samus.HorizontalSpeed.IsActivelySpeedBoosting ||
        IsScrewAttackPose(samus.Pose) ||
        IsShinesparkPose(samus.Pose);

    /// <summary>True only for the two Space Jump animation poses.</summary>
    public static bool IsSpaceJumpPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.SpaceJump);

    /// <summary>True for the crouching transitions, unaimed and aimed up, diagonally up or diagonally down, facing either way.</summary>
    public static bool IsCrouchingTransitionPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.CrouchingTransition);

    /// <summary>True for the four morph entry/exit poses handled by the posture-transition movement type.</summary>
    public static bool IsMorphTransitionPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.MorphTransition);
}

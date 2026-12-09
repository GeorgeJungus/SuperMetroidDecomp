using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Grapple;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Death;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.Core.Samus;

/// <summary>
/// Samus's gameplay state: her pose, movement, abilities, projectiles' shared state, presentation and equipment.
/// </summary>
/// <remarks>
/// The movement, pose, ability and drawing systems share it. The Landing Site cinematic actor is not part of it.
/// </remarks>
public sealed partial class SamusState
{
    /// <summary>The installed input and movement modes and the control setups that replace them.</summary>
    internal SamusControl Control { get; } = new();

    /// <summary>Samus as room objects read and change her.</summary>
    internal IRoomSamus RoomView => field ??= new SamusRoomView(this);

    /// <summary>The <see cref="SamusInputSnapshot"/> owner of this SamusState.</summary>
    internal SamusInputSnapshot InputSnapshot { get; }

    /// <summary>The <see cref="SamusPresentation"/> owner of this SamusState.</summary>
    internal SamusPresentation Presentation { get; }

    /// <summary>Samus's current pose, whose animation <see cref="AnimationFrame"/> is a frame of.</summary>
    /// <remarks>
    /// The pose changes only together with its animation (#2553): <see cref="ChangePose(SamusPoseId)"/> and its overloads
    /// start the new pose's animation in the same operation, <see cref="ChangePoseKeepingAnimation"/> keeps the running
    /// frame as the pose change does when the new pose names no frame, and <see cref="PlaceInPose"/> puts a new Samus on
    /// her pose's first frame. An ordinary change also sets the pose up, publishing the pose's direction and movement type
    /// to <see cref="InitializedPose"/>; only the scripted sequences that skip that setup use
    /// <c>ChangePoseWithoutSetup</c>.
    /// </remarks>
    public SamusPoseId Pose
    {
        get;
        private set
        {
            field = value;
            InitializedPose = value;
        }
    } = SamusPoseId.FacingRightNormalPose;

    /// <summary>
    /// The pose whose facing and movement type the pose setup last copied to
    /// the cached facing and movement type. Movement and camera
    /// tracking read those cached values, not the live pose.
    /// </summary>
    public SamusPoseId InitializedPose { get; private set; } = SamusPoseId.FacingRightNormalPose;

    /// <summary>
    /// Changes her pose and starts its animation on its first frame, in one operation (#2553): the pose sets up as an
    /// ordinary change does (<see cref="InitializedPose"/>), and its animation starts as a pose change starts it
    /// (<see cref="SamusPresentation.InitializeAnimation(SamusState)"/>), its timer seeded from where she now stands.
    /// </summary>
    /// <param name="pose">The pose she changes to.</param>
    internal void ChangePose(SamusPoseId pose) => ChangePose(pose, SamusAnimationDelays.AnimationForPose(pose).Start);

    /// <summary>
    /// Changes her pose and starts its animation on <paramref name="initialFrame"/>, a frame of the pose's own animation, as
    /// <see cref="ChangePose(SamusPoseId)"/> does.
    /// </summary>
    /// <param name="pose">The pose she changes to.</param>
    /// <param name="initialFrame">The frame of the pose's animation it starts on.</param>
    internal void ChangePose(SamusPoseId pose, SamusAnimationFrame initialFrame)
    {
        Pose = pose;
        SamusPresentation.StartAnimation(this, SamusAnimationDelays.DelayFrame(pose, initialFrame, FramesBeyondAnimation));
    }

    /// <summary>
    /// Changes her pose and keeps her animation's frame and timer, as the pose change does when the new pose names no
    /// frame to start on (#2553): from one running pose to another, or as her Morph Ball turns. The frame is read from now
    /// on as a frame of the new pose's animation.
    /// </summary>
    /// <param name="pose">The pose she changes to.</param>
    internal void ChangePoseKeepingAnimation(SamusPoseId pose) => Pose = pose;

    /// <summary>
    /// Puts a new Samus in <paramref name="pose"/> on the first frame of its animation, before her room loads (#2553); the
    /// room's start then starts the animation's timer (<see cref="SamusPresentation.InitializeAnimation(SamusState)"/>).
    /// </summary>
    /// <param name="pose">The pose she is placed in.</param>
    internal void PlaceInPose(SamusPoseId pose)
    {
        Pose = pose;
        AnimationFrame = SamusAnimationDelays.AnimationForPose(pose).Start;
    }

    /// <summary>
    /// Where Samus's animation stands (#2048): a frame of a named segment of the animation of her <see cref="Pose"/>.
    /// Every frame the animation reaches names a step of that animation or of the animation a frame read past its end reaches, and reading
    /// a frame that names no step fails (<c>AnimationStep</c>).
    /// </summary>
    internal SamusAnimationFrame AnimationFrame { get; set; }

    /// <summary>The first frame of the animation she animates by, with the delay its timer starts from, which a restart moves her animation to.</summary>
    internal SamusAnimationDelayFrame AnimationRestart =>
        SamusAnimationDelays.DelayFrame(Pose, SamusAnimationDelays.AnimationForPose(Pose).Start, FramesBeyondAnimation);

    /// <summary>
    /// Animation frame countdown. Zero and negative-after-decrement both advance,
    /// matching the game's zero and positive tests.
    /// </summary>
    public WrappingCountdown AnimationFrameTimer { get; internal set; }

    /// <summary>
    /// The updates added to each frame of Samus's animation (#2286): its liquid delay in water, lava or acid, and on dry ground
    /// her <see cref="SlowdownLevel"/>, so 0 through <see cref="SamusHorizontalSpeedState.LargestSlowdownLevel"/>; the
    /// setter rejects any other value.
    /// </summary>
    public int ExtraAnimationDelay { get; internal set => field = Ensure.BetweenInclusive(0, SamusHorizontalSpeedState.LargestSlowdownLevel, value); }

    /// <summary>
    /// Her horizontal speed: her running and momentum speeds, the Speed Booster's boost and how slowed she is.
    /// </summary>
    public SamusHorizontalSpeedState HorizontalSpeed { get; }

    /// <summary>
    /// Live room-FX surface values and remembered liquid medium, which Samus's physics, animation and pose setup all
    /// read.
    /// </summary>
    public SamusLiquidPhysicsState LiquidPhysics { get; }

    /// <summary>The periodic damage liquids, spikes, heat, the grapple's spikes and turrets, and enemies add to through an update.</summary>
    public SamusPeriodicDamage PeriodicDamage { get; } = new();

    /// <summary>
    /// Stored-shine colouring countdown and the shinespark's hold on her movement.
    /// </summary>
    public SamusShinesparkState Shinespark { get; }

    /// <summary>
    /// The update's audio requests every sound of hers, her movement's and her spark's among them, joins as it is made: her
    /// runtime's, or a cinematic's (#2057).
    /// </summary>
    internal GameplaySoundRequests AudioRequests { get; }

    /// <summary>
    /// Crystal Flash initiation, ammo cadence, energy restoration, and its hold on her movement, apart from
    /// <see cref="Shinespark"/>, which never runs with it.
    /// </summary>
    public SamusCrystalFlashState CrystalFlash { get; }

    /// <summary>
    /// X-ray admission, dedicated pose input/movement, beam-angle state, visor colours, and
    /// teardown. Revealed-block pictures and the cone remain presentation-owned outputs.
    /// </summary>
    public SamusXrayState Xray { get; }

    /// <summary>
    /// The one special suit colouring holding Samus's suit, which the stored shine, the shinespark, Crystal Flash and the
    /// X-ray visor take from each other.
    /// </summary>
    public SamusSpecialColouring SpecialColouring { get; } = new();

    /// <summary>
    /// How slowed Samus is (#2286), 0 through <see cref="SamusHorizontalSpeedState.LargestSlowdownLevel"/>, as her own view
    /// of <see cref="SamusHorizontalSpeedState.SlowdownLevel"/>: each level halves her speed once and, on dry ground,
    /// adds an update to every frame of her animation (<see cref="ExtraAnimationDelay"/>). The setter rejects values
    /// outside that range.
    /// </summary>
    public int SlowdownLevel
    {
        get => HorizontalSpeed.SlowdownLevel;
        set => HorizontalSpeed.SlowdownLevel = value;
    }

    /// <summary>Current energy, also used by the animation's low-energy cue.</summary>
    public int Health { get; set; } = SamusEnergyDefinitions.StartingEnergy;

    /// <summary>Maximum normal energy; defaults to <see cref="SamusEnergyDefinitions.StartingEnergy"/>.</summary>
    public int MaxHealth { get; set; } = SamusEnergyDefinitions.StartingEnergy;

    /// <summary>Current reserve energy.</summary>
    public int ReserveEnergy { get; set; }

    /// <summary>Maximum reserve energy.</summary>
    public int MaxReserveEnergy { get; set; }

    /// <summary>Reserve-tank mode: off, automatic or manual.</summary>
    public ReserveTankMode ReserveTankMode { get; set; }

    /// <summary>Current missiles.</summary>
    public int Missiles { get; set; }

    /// <summary>Maximum missiles.</summary>
    public int MaxMissiles { get; set; }

    /// <summary>Current super missiles.</summary>
    public int SuperMissiles { get; set; }

    /// <summary>Maximum super missiles.</summary>
    public int MaxSuperMissiles { get; set; }

    /// <summary>Current power bombs.</summary>
    public int PowerBombs { get; set; }

    /// <summary>Maximum power bombs.</summary>
    public int MaxPowerBombs { get; set; }

    /// <summary>
    /// The beams she has equipped. Equipping the Hyper Beam in the drain replaces them with Charge, Wave and Plasma and
    /// the Hyper Beam.
    /// </summary>
    public SamusBeamFlags EquippedBeams { get; set; }

    /// <summary>
    /// The beams she has collected. Unlike
    /// <see cref="EquippedBeams"/>, this retains beams disabled from the pause equipment
    /// screen and is therefore the authoritative ownership record the save file keeps.
    /// </summary>
    public SamusBeamFlags CollectedBeams { get; set; }

    /// <summary>
    /// The beam's charge (#1577): the session's one count, which the projectile pass advances and her movement, bombs,
    /// sounds and colourings read; at least <see cref="BeamChargeDefinitions.FullyChargedCounter"/> is a full charge, which makes her spin and wall jump a pseudo Screw Attack.
    /// Every clear, hers or the projectiles', clears it for every reader.
    /// </summary>
    internal BeamChargeState BeamCharge { get; }

    /// <summary>
    /// The shared bomb-spread charge timeout. The morphing-transition pose setup clears it after a successful Morph
    /// Ball item check, whatever humanoid movement chose the transition; it is apart from the beam flare counter, so a
    /// mid-air morph leaves the arm cannon's charge as it is.
    /// </summary>
    /// <remarks>
    /// The hold of Down while a spread is charged, lasting
    /// <see cref="Projectiles.MorphBallBombDefinitions.DownChargeTimeoutUpdates"/>: its age, the updates Down was held,
    /// chooses the spread's launch, it stops counting once over, and its other producers start it again.
    /// </remarks>
    public UpdateCountdown BombSpreadCharge { get; set; } = UpdateCountdown.Lasting(Projectiles.MorphBallBombDefinitions.DownChargeTimeoutUpdates);

    /// <summary>
    /// The shot a pose transition handed to the next update's weapon firing, or null. A pose setup can hand one
    /// after the current update's weapon firing has already run: a normal jump started on a fresh Shoot press hands
    /// the new pose's direction, and a turn out of a moonwalk hands the moonwalk's. The next update's weapon firing
    /// fires it, and that update then drops it whether or not a shot was fired.
    /// </summary>
    public TransitionShot<SamusTransitionShot> TransitionShot { get; } = new();

    /// <summary>
    /// Equipped-item flags. The animation cue's equipment test and the Morph-Ball projectile
    /// producer read them directly.
    /// </summary>
    public SamusEquipmentFlags EquippedItems { get; set; }

    /// <summary>
    /// The items she has collected. This normally contains
    /// every equipped item, but equipment-menu toggles can make the two sets differ. Enemy
    /// logic such as the morph-ball eye tests ownership through this set specifically.
    /// </summary>
    public SamusEquipmentFlags CollectedItems { get; set; }

    /// <summary>How far a landing Morph Ball or Spring Ball has bounced, or null while it is not bouncing; see <see cref="SamusBallBounce"/>.</summary>
    public SamusBallBounce? MorphBallBounceState { get; set; }

    /// <summary>
    /// Samus's bomb jump, from the blast that starts it until her pose handling rejects it, an input transition to another
    /// pose cancels it, or the jump ends: its launch direction, which the rising arc reads throughout, and whether her pose
    /// handling has armed it. A later blast starts a new one. None while she is not bomb jumping.
    /// </summary>
    public SamusBombJump? BombJump { get; set; }

    /// <summary>The knockback a hit put her in: none, one moving her, or one whose movement went back to her pose.</summary>
    public Movement.SamusKnockback Knockback { get; set; } = Movement.SamusKnockback.None;

    /// <summary>Which way the pending or active knockback moves Samus horizontally.</summary>
    public Movement.KnockbackHorizontalDirection KnockbackXDirection { get; set; }

    /// <summary>
    /// The count her hurt flash runs on, which a knockback, a health loss and a moving shinespark write; the hurt flash's
    /// shading advances it and clears it on reaching its end (<see cref="SamusHurtFlashDefinitions.EndingUpdate"/>).
    /// </summary>
    public SharedHurtFlashCount HurtFlash { get; }

    /// <summary>
    /// The general Samus invincibility timer tested by enemy, projectile,
    /// ordinary spike, spike-air, and grapple-swing damage producers. The gameplay update
    /// decrements it once near the end of every gameplay frame, after all those producers
    /// have had an opportunity to reject or publish damage.
    /// </summary>
    public WrappingCountdown InvincibilityTimer { get; set; }

    /// <summary>
    /// The knockback hold: started for its knockback updates by enemy damage collision and counted once per gameplay update. The
    /// knockback holds her movement only while it runs.
    /// </summary>
    public UpdateCountdown KnockbackHold { get; set; } = UpdateCountdown.Ended();

    /// <summary>
    /// What an animation frame past her pose's animation reads, the session's installed service, which decides the frames her
    /// body can show.
    /// </summary>
    internal FramesBeyondAnimation<SamusAnimationName, SamusAnimationFrame, SamusAnimationPlaceName, SamusPoseAnimationStep> FramesBeyondAnimation { get; }

    /// <summary>
    /// The pose the animation's pose-transition cue named, which outranks every other pose transition; it names none while
    /// the animation has not reached such a cue.
    /// </summary>
    /// <remarks>
    /// This holds the pose between the animation's cue and the pose update that installs it. Samus's pose handling
    /// consumes it after animation, at the same pose-transition point used by the game.
    /// Keeping it explicit makes the turn's final facing change its own step.
    /// </remarks>
    public AnimationCuePose<SamusPoseId> CuePose { get; } = new();

    /// <summary>The position, to a fraction of a pixel, and the radii that collision reads.</summary>
    public SamusKinematicsState Kinematics { get; }

    /// <summary>
    /// The motion her movement and the camera record and her shots inherit at launch. A new Samus starts with it zeroed;
    /// the movement records are zero between frames too, and the camera records its subspeed again every frame.
    /// </summary>
    public ProjectileLaunchInheritance ProjectileInheritance { get; }

    /// <summary>Samus's room position, to a fraction of a pixel, owned by <see cref="Kinematics"/>.</summary>
    public FixedPosition<RoomPixels> Position
    {
        get => Kinematics.Position;
        set => Kinematics.Position = value;
    }

    /// <summary>
    /// Resolves the pose-change collision for a target whose Y radius is larger than the live body's radius: solid
    /// enemies first, then blocks.
    /// </summary>
    /// <remarks>
    /// The game first probes the radius difference upward and downward while retaining
    /// the old radius. A one-sided hit calculates a compensating center shift, then probes
    /// that shift toward the opposite surface before committing it. Failure of that second
    /// probe restores the source pose; simultaneous initial hits select stable crouch.
    /// </remarks>
    internal LargerPoseCollisionOutcome ResolveLargerPoseCollision(
        SamusTerrain terrain,
        SamusPoseId targetPose,
        int frameCounter,
        out int centerAdjustment)
    {
        int targetRadius = SamusPoseMetadata.ReadPoseYRadius(targetPose);
        if (targetRadius <= Kinematics.Radius.Y)
        {
            centerAdjustment = 0;
            return LargerPoseCollisionOutcome.Allowed;
        }

        int radiusDifference = targetRadius - Kinematics.Radius.Y;

        // Enemies are probed first, then terrain, separately. Mixing the two probes changes both the space
        // available and which of them last sets Samus's Y fraction (touching an enemy clears it; a later
        // floor probe can set it to its largest value).
        SolidEnemyCollisionResult enemyUp = ProbeEnemy(SamusCollisionDirection.Up, radiusDifference, Kinematics.Radius.Y);
        SolidEnemyCollisionResult enemyDown = ProbeEnemy(SamusCollisionDirection.Down, radiusDifference, Kinematics.Radius.Y);
        int enemyAdjustment = 0;
        if (enemyUp.Collided != enemyDown.Collided)
        {
            bool above = enemyUp.Collided;
            int remaining = radiusDifference - (above ? enemyUp.Distance : enemyDown.Distance);
            SolidEnemyCollisionResult opposite = ProbeEnemy(
                above ? SamusCollisionDirection.Down : SamusCollisionDirection.Up,
                remaining, targetRadius);
            if (opposite.Collided)
            {
                centerAdjustment = 0;
                return LargerPoseCollisionOutcome.RetainSource;
            }
            enemyAdjustment = opposite.Distance.Toward(above ? VerticalDirection.Down : VerticalDirection.Up);
        }

        // Both probes test the room from where her body stands now, on copies of it; neither moves her.
        BlockMoveResult upward = ProbeChangedPoseVertical(
            terrain,
            displacement: SignedSixteenSixteen.FromWholePixels(-radiusDifference),
            scanLeftToRight: SamusCadenceDefinitions.BlockScansLeftToRight.IsDue(frameCounter),
            targetPose);
        BlockMoveResult downward = ProbeChangedPoseVertical(
            terrain,
            displacement: SignedSixteenSixteen.FromWholePixels(radiusDifference),
            scanLeftToRight: SamusCadenceDefinitions.BlockScansLeftToRight.IsDue(frameCounter),
            targetPose);

        if (upward.Collided && downward.Collided)
        {
            centerAdjustment = 0;
            // A body shorter than an upright one, the Morph Ball's, keeps its previous pose; any other body crouches.
            return Kinematics.Radius.Y < SamusPoseCollisionDefinitions.SmallestUprightYRadius
                ? LargerPoseCollisionOutcome.RetainSource
                : LargerPoseCollisionOutcome.CrouchFallback;
        }

        centerAdjustment = 0;
        if (downward.Collided)
        {
            // She moves up, away from the floor, by the radius difference less the room she has below, so her feet stay
            // where they were.
            int freeWholePixels = Math.Max(0, downward.AcceptedDisplacement.WholePixels);
            centerAdjustment = -(radiusDifference - freeWholePixels);

            // The move up is tested against the ceiling. A hit keeps her previous pose; she does not crouch, since only one
            // side blocked her at first.
            BlockMoveResult opposite = ProbeChangedPoseVertical(
                terrain,
                displacement: SignedSixteenSixteen.FromWholePixels(centerAdjustment),
                scanLeftToRight: SamusCadenceDefinitions.BlockScansLeftToRight.IsDue(frameCounter),
                targetPose);
            if (opposite.Collided)
                return LargerPoseCollisionOutcome.RetainSource;
            if (enemyUp.Collided)
                return BothSides();
        }
        else if (upward.Collided)
        {
            // She moves down, away from the ceiling, only as far as her larger body needs.
            int freeWholePixels = Math.Max(0, -upward.AcceptedDisplacement.WholePixels);
            centerAdjustment = radiusDifference - freeWholePixels;

            // The move down is tested against the floor, as the move up is against the ceiling.
            BlockMoveResult opposite = ProbeChangedPoseVertical(
                terrain,
                displacement: SignedSixteenSixteen.FromWholePixels(centerAdjustment),
                scanLeftToRight: SamusCadenceDefinitions.BlockScansLeftToRight.IsDue(frameCounter),
                targetPose);
            if (opposite.Collided)
                return LargerPoseCollisionOutcome.RetainSource;
            if (enemyDown.Collided)
                return BothSides();
        }
        else
        {
            if (enemyUp.Collided && enemyDown.Collided)
                return BothSides();
            centerAdjustment = enemyAdjustment;
        }

        // When any probe hit, the correction also sets her previous vertical position, even a correction of zero; when
        // none hit, her previous vertical position is left as it was. The corrected height lies in the room: a move up is
        // kept only when her body clears the terrain that far up, and block collision reads past the room's top as solid,
        // so her top stays in the room; a move down is kept only when her grown body clears the terrain below; and the
        // enemy correction runs only with both terrain probes clear by the whole growth, which it never exceeds. On a
        // departing up-elevator, the only time her centre lies above the top, the locked input mode selects no pose and a
        // hurt pose does not exceed the boarding pose's radius the ride keeps, so nothing grows her there.
        if (upward.Collided || downward.Collided || enemyUp.Collided || enemyDown.Collided)
            WritePreviousYPosition(Kinematics.Position.Y.Whole + centerAdjustment);
        return LargerPoseCollisionOutcome.Allowed;

        LargerPoseCollisionOutcome BothSides() => Kinematics.Radius.Y < SamusPoseCollisionDefinitions.SmallestUprightYRadius
            ? LargerPoseCollisionOutcome.RetainSource : LargerPoseCollisionOutcome.CrouchFallback;

        SolidEnemyCollisionResult ProbeEnemy(SamusCollisionDirection direction, int distance, int radius)
        {
            SamusKinematicsState probe = Kinematics.CreateCollisionProbe();
            probe.Radius = probe.Radius.WithY(radius);
            SolidEnemyCollisionResult result = SamusSolidEnemyCollision.Probe(
                probe, probe.InteractiveEnemies, direction, UnsignedSixteenSixteen.FromWholePixels(distance));
            Kinematics.Position = Kinematics.Position.WithFractionY(probe.Position.Y.FractionOfPixel);
            return result;
        }
    }

    /// <summary>
    /// Runs the two-pass distance probe of the changed-pose collision detection.
    /// </summary>
    /// <remarks>
    /// A pose expansion of <see cref="SamusPoseCollisionDefinitions.IntermediateProbeExpansion"/> or more is first tested
    /// at the intermediate boundary and stops there if that scan collides; only a clear intermediate scan goes on to the
    /// complete displacement. On square half-blocks a compact-to-standing expansion can cross from the solid lower
    /// quadrant into an air upper quadrant at its final boundary, and the first scan finds the floor there and keeps
    /// Samus on the platform. Each probe tests a copy of Samus's movement, which publishes a distance without moving her.
    /// The probe carries the pose being set up: the pose setup gives Samus the pose before the larger-radius check, so
    /// the elevator ride's standing-pose gate tests it.
    /// </remarks>
    internal BlockMoveResult ProbeChangedPoseVertical(
        SamusTerrain terrain,
        SignedSixteenSixteen displacement,
        bool scanLeftToRight,
        SamusPoseId targetPose)
    {
        int wholePixels = displacement.WholePixels;
        if (Math.Abs(wholePixels) >= SamusPoseCollisionDefinitions.IntermediateProbeExpansion)
        {
            // The intermediate probe is the centre of the block step the displacement lies in, rounded toward lower
            // values rather than by magnitude: negative probes deliberately produce -8 for the known pose radii.
            BlockMoveResult intermediate = Probe(SignedSixteenSixteen.FromWholePixels(RoomGridConversions.BlockStepCentre(wholePixels)));
            if (intermediate.Collided)
                return intermediate;
        }

        return Probe(displacement);

        BlockMoveResult Probe(SignedSixteenSixteen amount)
        {
            SamusKinematicsState probe = Kinematics.CreateCollisionProbe();
            BlockMoveResult result = SamusBlockCollision.ProbeChangedPoseVertical(
                terrain, probe, this, targetPose, amount, scanLeftToRight);
            // Submerging sand clears speed/gravity even during an observation.
            // Those reactions take hold without the probe's position becoming hers.
            Kinematics.VerticalVelocity = Kinematics.VerticalVelocity.WithSpeed(probe.VerticalVelocity.Speed);
            Kinematics.YAcceleration = probe.YAcceleration;
            // The block reaction clamps the live fractional Y even for a
            // changed-pose observation; the probe's whole-pixel movement never
            // becomes hers.
            if (result.Collided)
                Kinematics.Position = Kinematics.Position.WithFractionY(probe.Position.Y.FractionOfPixel);
            return result;
        }
    }

    /// <summary>
    /// Applies the crouch selector's non-morph fallback after simultaneous above/below collision.
    /// Direction metadata selects ordinary crouching; an aimed crouch consequently loses its aim.
    /// </summary>
    internal void ApplyPoseChangeCollisionCrouchFallback(SamusPoseId sourcePose)
    {
        int oldRadius = Kinematics.Radius.Y;
        SamusPoseId fallbackPose = SamusPoseMetadata.IsFacing(this, SamusFacingDirection.Left)
            ? SamusPoseId.CrouchingLeftPose
            : SamusPoseId.CrouchingRightPose;
        if (sourcePose == fallbackPose)
            return;

        int fallbackRadius = SamusPoseMetadata.ReadPoseYRadius(fallbackPose);
        // The collision fallback reads the prospective radius for center correction,
        // but leaves the live radius untouched until the next ordinary input phase.
        if (oldRadius < fallbackRadius)
        {
            // The fallback moves her centre up by the extra crouch radius. This is
            // normally invisible for radius-16 aimed crouches, but compact radius ten must
            // move up six pixels when simultaneous initial probes force ordinary crouching. The fallback follows only an
            // upright body, radius 10 or more, whose top block collision keeps in the room, so the lift of at most six
            // pixels leaves her centre in it.
            Kinematics.Position = Kinematics.Position.WithWholeY(
                Kinematics.Position.Y.Whole - (fallbackRadius - oldRadius));
            WritePreviousYPosition(Kinematics.Position.Y.Whole);
        }
        ChangePose(fallbackPose);
    }

    /// <summary>How this update corrects the camera's record of where Samus was before its scrolling (#2562).</summary>
    public SamusPreviousPositionCorrections PreviousPositionCorrections { get; } = new();

    /// <summary>
    /// Records Samus's previous Y position as set by something such as changed-pose collision correction or facing
    /// forward's lift: only its whole pixels change, and its fraction stays. The write is absolute, discarding any
    /// earlier bottom-alignment shift this update.
    /// </summary>
    internal void WritePreviousYPosition(int correctedY) => PreviousPositionCorrections.WriteY(correctedY);

    /// <summary>Transition-owned pose history.</summary>
    public SamusPoseHistoryState PoseHistory { get; } = new();

    /// <summary>
    /// Commits current pose metadata, shifting her pose history: the pose this transition published and the movement
    /// types of her last two transitions.
    /// Transition owners must call this after their final pose/metadata selection,
    /// not for intermediate assignments, rollbacks, or ordinary frame sampling.
    /// </summary>
    internal void CommitPoseHistory()
    {
        PoseHistory.CommitTransition(Pose, SamusPoseMetadata.ReadMovementType(InitializedPose));
    }
}

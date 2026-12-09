using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// One enemy projectile, created fresh in a free enemy-projectile place each time one is spawned (#1590). It holds its
/// own state: nothing an earlier projectile in its place held reaches it, except the whole position and velocity that
/// projectile left there, in this room or the room before (<see cref="EnemyProjectilePlaceLeftovers"/>), which a spawn
/// that does not set them starts from.
/// </summary>
public sealed partial class EnemyProjectile
{
    /// <summary>
    /// Starts a projectile of <paramref name="kind"/> holding <paramref name="place"/>, from what the place's previous
    /// projectile left there: its whole position and its velocity, with <paramref name="behavior"/> bound to it for its life
    /// (#1760) in the motion the behaviour starts that kind with (#1843). Everything else starts afresh until its spawn
    /// copies its definition.
    /// </summary>
    /// <param name="place">The zero-based enemy-projectile place the projectile takes.</param>
    /// <param name="left">What the place's previous projectile left there.</param>
    /// <param name="kind">What the projectile is.</param>
    /// <param name="behavior">What the projectile's kind does.</param>
    /// <param name="animation">The animation it plays from its first pass (#2553): every spawn starts one.</param>
    internal EnemyProjectile(int place, EnemyProjectileHandOver left, RoomEnemyProjectileKind kind, EnemyProjectileBehavior behavior,
        EnemyProjectileAnimation animation)
    {
        Place = Ensure.BetweenInclusive(0, EnemyProjectilePlaces.Capacity - 1, place);
        Position = FixedPosition<RoomPixels>.FromWhole(left.Position);
        Velocity = left.Velocity;
        Vacate();
        Kind = kind;
        Behavior = Ensure.NotNull(behavior);
        Motion = behavior.InitialMotion(kind);
        Animation = Ensure.NotNull(animation);
        IsActive = true;
    }

    /// <summary>
    /// The enemy-projectile place the projectile was spawned into, zero for the last place spawns search. Gameplay reads
    /// it only where the place decides what happens: an explosion in the first place leaves no pickup
    /// (<c>FirstPlaceExplosionLeavesNoPickup</c>) and Botwoon's dying segments fall by place
    /// (<c>BotwoonSegmentFallDelay</c>).
    /// </summary>
    public int Place { get; }
    /// <summary>
    /// What the projectile is (#2558): the kind it is created with, or the one a later binding turns it into. A projectile
    /// that has gone or freed its place is still the kind it was.
    /// </summary>
    public RoomEnemyProjectileKind Kind { get; internal set; }

    /// <summary>
    /// Whether the projectile holds its place and takes part in the projectile passes: from its creation until it is
    /// deleted or frees its place.
    /// </summary>
    public bool IsActive { get; private set; }
    /// <summary>
    /// Where the projectile is in the room, which its motion moves by its velocity. Every projectile is placed in the
    /// room and drawn where its place lies on screen, the Mother Brain death subtitle's fixed place included (#1851).
    /// </summary>
    public FixedPosition<RoomPixels> Position { get; internal set; }
    /// <summary>How far the projectile moves each update, for the shared movements and the families that move by it.</summary>
    public PixelVelocity<RoomPixels> Velocity { get; internal set; }
    /// <summary>
    /// What the projectile leaves in its place for the next projectile spawned there: its whole position and velocity
    /// as they stand when that spawn takes the place (<see cref="EnemyProjectileHandOver"/>).
    /// </summary>
    internal EnemyProjectileHandOver LeftInPlace => new(Position.Whole, Velocity);
    /// <summary>
    /// The typed animation the projectile plays (#641): its spawn starts one (#2553), and only an ended projectile plays none.
    /// </summary>
    internal EnemyProjectileAnimation? Animation { get; private set; }
    /// <summary>
    /// Gets the countdown to the animation's next frame; a spawn starts it at one so the animation's first frame shows on its
    /// first pass. Setting it runs a stopped hold again (<c>IsFrameHoldStopped</c>).
    /// </summary>
    public WrappingCountdown FrameHold
    {
        get => frameHold ?? StoppedHold;
        internal set => frameHold = value;
    }

    /// <summary>The hold's countdown while it counts, or null while it is stopped (#2560): one value for counting or stopped.</summary>
    private WrappingCountdown? frameHold;

    /// <summary>What a stopped hold reads: zero.</summary>
    private static WrappingCountdown StoppedHold => WrappingCountdown.Start(0);
    /// <summary>The frame the projectile shows: the blank frame from its spawn until its animation shows one, none once it is gone.</summary>
    public EnemyProjectileFrameId? Frame { get; internal set; }
    /// <summary>
    /// How the projectile moves itself on each pass, before its animation advances (#1843): one of the motions its
    /// behaviour owns (<see cref="EnemyProjectileMotionBehavior{TMotion}"/>), held through that behaviour (#2571), or null
    /// while it holds still. Its behaviour starts it at spawn and changes it; a shot that destroys the projectile stops it.
    /// </summary>
    internal EnemyProjectileMotion? Motion { get; private set; }
    /// <summary>
    /// What the projectile's kind does (#1760): it moves the projectile each update, carries out its animations'
    /// cues and names its shot and touch animations. The projectile is created with it and its kind. A projectile that ends
    /// keeps it, so the cues its animation publishes on the way out still reach their owner.
    /// </summary>
    internal EnemyProjectileBehavior Behavior { get; }
    /// <summary>Gets the sheet and shading the projectile draws its own pictures with, as its spawner supplied them.</summary>
    public SpriteGraphics Graphics { get; internal set; }
    /// <summary>Gets the collision half-extents in pixels, from the projectile's definition.</summary>
    public Extent16<RoomPixels> Radius { get; internal set; }
    /// <summary>Gets the contact damage from the projectile's definition, before Samus's suit reduction.</summary>
    public int Damage
    {
        get;
        internal set => field = Ensure.AtLeastZero(value);
    }
    /// <summary>
    /// Whether the projectile is drawn in front of or behind Samus. Its definition sets the starting depth; Torizo's
    /// animations move it in front. This is independent of the projectile's depth against the room's tiles.
    /// </summary>
    public EnemyProjectileDepth Depth { get; internal set; }
    /// <summary>
    /// The point the projectile is tied to, which its spawner sets where the projectile returns to it (#2571): a Tourian
    /// statue's decorations follow the statue from it, the descending statue's dust and Torizo's explosions return to it
    /// whenever their animations restart a puff. Everything else its family keeps on it lives in that family's behaviour
    /// (<c>EnemyProjectileStates&lt;TState&gt;</c>).
    /// </summary>
    internal Position16<RoomPixels> Anchor { get; set; }

    /// <summary>Gets whether this actor damages Samus when it touches her, whether or not it survives contact or stops shots.</summary>
    public bool CanDamageSamus { get; internal set; }
    /// <summary>Contact does not delete this actor.</summary>
    public bool PersistsOnSamusContact { get; internal set; }
    /// <summary>Samus's shots test this actor for collision.</summary>
    public bool BlocksSamusProjectiles { get; internal set; }
    /// <summary>
    /// How Samus's shots that reach the projectile act on it: they play its shot animation, meet an indestructible dud, or are
    /// not tested at all. It is apart from <see cref="BlocksSamusProjectiles"/>: Kago blocks Samus's shots only after
    /// its bug has moved far enough from the source shell, while still playing its shot animation.
    /// </summary>
    public EnemyProjectileCollisionOption CollisionOption { get; internal set; }

    /// <summary>
    /// Ends the projectile: it frees its place, shows and runs nothing more, and keeps none of its family's state. Its
    /// whole position and velocity stay where it left them, for the next projectile spawned into its place
    /// (<see cref="EnemyProjectileHandOver"/>).
    /// </summary>
    internal void Delete()
    {
        Position = Position.WithoutFractions();
        Vacate();
    }

    /// <summary>Sets everything but the position and velocity to what a projectile holds before its spawner sets it up.</summary>
    private void Vacate()
    {
        IsActive = false;
        Motion = null;
        Frame = null;
        FrameHold = WrappingCountdown.Start(0);
        Animation = null;
        Radius = Extent16<RoomPixels>.Zero;
        Graphics = SpriteGraphics.SharedStandard;
        Damage = 0;
        Depth = EnemyProjectileDepth.BehindSamus;
        Anchor = Position16<RoomPixels>.Zero;
        CollisionOption = EnemyProjectileCollisionOption.PlaysShotAnimation;
        CanDamageSamus = PersistsOnSamusContact = BlocksSamusProjectiles = false;
    }
}

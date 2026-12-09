using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Deaths;

namespace SuperMetroid.Core.Enemies.Projectiles;

/// <summary>
/// The enemy-projectile engine: the room's enemy-projectile places (<see cref="EnemyProjectilePlaces"/>), spawning a fresh projectile into a free
/// place and its definition setup, the per-frame pass (motions, then each animation), the animation runner,
/// both draw-priority passes and the Samus collision passes. Each projectile runs through the behaviour its spawner bound
/// to it (<see cref="EnemyProjectileBehavior"/>, #1760); the engine names no species.
/// <para>
/// The places are ordered, and gameplay reads the order: the compatibility service <see cref="EnemyProjectilePlaces"/>
/// holds their number and the order spawns search them and every pass runs them.
/// </para>
/// </summary>
internal sealed partial class EnemyProjectileEngine
{
    /// <summary>The room's enemy-projectile places, the order spawns search them and passes run them, and what the latest spawn took.</summary>
    internal EnemyProjectilePlaces Places { get; }

    /// <summary>
    /// Each place's latest projectile of this room, live or gone, or null while the room has spawned none into it: the place
    /// is free while it holds none, or its projectile is gone or has freed it.
    /// </summary>
    internal EnemyProjectile?[] ProjectilesInPlaces { get; } = new EnemyProjectile?[EnemyProjectilePlaces.Capacity];

    /// <summary>What each new projectile starts from: what its place's previous projectile left there, in this room or the room before.</summary>
    internal EnemyProjectilePlaceLeftovers Leftovers { get; } = new(EnemyProjectilePlaces.Capacity);

    /// <summary>
    /// The place the pre-Phantoon room's setup holds, while it holds it (#1851, #2556); none while the room holds no place.
    /// No projectile stands in it: a spawn passes it by, the projectile pass counts its hold at its turn, and it keeps what
    /// its previous projectile left there for the spawn that takes it once the hold frees it.
    /// </summary>
    private HeldPlace? _heldPlace;

    /// <summary>A place the room holds and the hold that counts it.</summary>
    /// <param name="Place">The zero-based enemy-projectile place.</param>
    /// <param name="Hold">The hold, which frees the place on the update after it runs out.</param>
    private sealed partial record HeldPlace(int Place, PrePhantoonRoomHeldProjectilePlace Hold);

    /// <summary>Whether <paramref name="place"/> is free for a spawn: no live projectile and no hold of the room's holds it.</summary>
    internal bool IsFree(int place) => ProjectilesInPlaces[place] is not { IsActive: true } && _heldPlace?.Place != place;

    /// <summary>
    /// Spawns a fresh projectile of <paramref name="kind"/> into the first free place searched from the last down, starting
    /// from what the place's previous projectile left there (<see cref="EnemyProjectilePlaceLeftovers"/>) and copying its
    /// kind's definition (<see cref="Occupy"/>), or returns null when every place is held.
    /// </summary>
    /// <param name="kind">What the projectile is, which names its definition.</param>
    /// <param name="behavior">What the projectile's kind does, bound to it for its life (#1760), which starts its motion (#1843).</param>
    /// <param name="graphics">The sheet and shading the projectile draws with.</param>
    /// <param name="animation">The animation the projectile plays from its first pass (#2553): every spawn starts one.</param>
    internal EnemyProjectile? AllocateEnemyProjectile(RoomEnemyProjectileKind kind, EnemyProjectileBehavior behavior, SpriteGraphics graphics,
        EnemyProjectileAnimation animation) =>
        FindVacancy() is { } vacancy ? Spawn(vacancy, kind, behavior, graphics, animation) : null;

    /// <summary>
    /// The first free place the spawn search finds, from the last down, or none when every place is held (#2553): a spawner
    /// that chooses its projectile's animation by a random draw the game makes only once a place is found looks first, and
    /// spawns into the place before any other projectile spawns.
    /// </summary>
    internal EnemyProjectileVacancy? FindVacancy()
    {
        foreach (int place in EnemyProjectilePlaces.InRunOrder)
        {
            if (!IsFree(place))
                continue;
            Places.RecordSpawn(place);
            return new EnemyProjectileVacancy(place);
        }
        Places.RecordSpawn(null);
        return null;
    }

    /// <summary>
    /// Spawns a fresh projectile of <paramref name="kind"/> into <paramref name="vacancy"/>, starting from what the place's
    /// previous projectile left there (<see cref="EnemyProjectilePlaceLeftovers"/>) and copying its kind's definition
    /// (<see cref="Occupy"/>), playing <paramref name="animation"/> from its first pass.
    /// </summary>
    /// <exception cref="InvalidOperationException">A projectile has spawned into the place since it was found free.</exception>
    internal EnemyProjectile Spawn(EnemyProjectileVacancy vacancy, RoomEnemyProjectileKind kind, EnemyProjectileBehavior behavior,
        SpriteGraphics graphics, EnemyProjectileAnimation animation)
    {
        int place = vacancy.Place;
        if (!IsFree(place))
            throw new InvalidOperationException($"Enemy projectile place {place} was taken after the spawn search found it free.");
        return Occupy(place, kind, behavior, graphics, animation);
    }

    /// <summary>
    /// Makes <paramref name="place"/> hold a fresh projectile of <paramref name="kind"/>, starting from what the place's latest
    /// projectile left there (<see cref="EnemyProjectilePlaceLeftovers"/>) and copying its kind's definition
    /// (<see cref="InitializeEnemyProjectileFromDefinition"/>), as a spawn into it does.
    /// </summary>
    /// <param name="place">The place the projectile takes.</param>
    /// <param name="kind">What the projectile is, which names its definition.</param>
    /// <param name="behavior">What the projectile's kind does, bound to it for its life.</param>
    /// <param name="graphics">The sheet and shading the projectile draws with.</param>
    /// <param name="animation">The animation the projectile plays from its first pass.</param>
    /// <returns>The projectile the place now holds.</returns>
    internal EnemyProjectile Occupy(int place, RoomEnemyProjectileKind kind, EnemyProjectileBehavior behavior, SpriteGraphics graphics,
        EnemyProjectileAnimation animation)
    {
        var projectile = new EnemyProjectile(place, Leftovers.StartOf(place, ProjectilesInPlaces[place]?.LeftInPlace), kind, behavior, animation);
        ProjectilesInPlaces[place] = projectile;
        InitializeEnemyProjectileFromDefinition(projectile, kind, graphics);
        return projectile;
    }

    /// <summary>
    /// Copies the definition a projectile spawn installs; a family's setup may then replace fields as its own setup
    /// does.
    /// </summary>
    /// <param name="projectile">The freshly spawned projectile.</param>
    /// <param name="kind">What the projectile is, which names its definition.</param>
    /// <param name="graphics">The sheet and shading the projectile draws with.</param>
    internal static void InitializeEnemyProjectileFromDefinition(
        EnemyProjectile projectile,
        RoomEnemyProjectileKind kind,
        SpriteGraphics graphics)
    {
        EnemyProjectileDefinition definition = EnemyProjectileKinds.Get(kind);
        // The spawn starts the animation timer at one, so the animation the spawner chose shows its first frame on the
        // first pass.
        projectile.FrameHold = WrappingCountdown.OneFrame;

        // The spawn shows no frame before the first animation tick: it is hidden until its animation shows the first frame
        // on its own pass.
        projectile.Frame = null;
        projectile.Radius = definition.Radius;
        projectile.Damage = definition.Damage;
        projectile.Depth = definition.Depth;
        projectile.CanDamageSamus = definition.CanDamageSamus;
        projectile.PersistsOnSamusContact = definition.PersistsOnSamusContact;
        projectile.BlocksSamusProjectiles = definition.BlocksSamusProjectiles;
        projectile.CollisionOption = EnemyProjectileCollisionOption.PlaysShotAnimation;
        projectile.Graphics = graphics;
    }

    /// <summary>
    /// Moves one projectile axis by its own velocity on that axis through each crossed room block, colliding with the
    /// room's terrain (<see cref="EnemyProjectileTerrainCollision"/>) and clamping it flush at the first collision.
    /// </summary>
    internal static bool MoveProjectileAxis(
        EnemyProjectile projectile,
        RoomLevelData level,
        Axis axis) =>
        MoveProjectileAxis(projectile, level, axis, EnemyProjectileTerrainCollision.Rule);

    /// <summary>
    /// Moves one projectile axis by its own velocity on that axis through each crossed room block, stopping where
    /// <paramref name="collision"/> says a block stops it.
    /// </summary>
    internal static bool MoveProjectileAxis(
        EnemyProjectile projectile,
        RoomLevelData level,
        Axis axis,
        EnemyProjectileBlockCollision collision) =>
        MoveProjectileAxis(projectile, level, axis, axis == Axis.Horizontal ? projectile.Velocity.X : projectile.Velocity.Y, collision);

    /// <summary>
    /// Moves one projectile axis by <paramref name="speed"/> through each crossed room block, stopping where
    /// <paramref name="collision"/> says a block stops it: the move then clears the axis's fraction and places the
    /// projectile where the block aligns it, or flush against the block's face when that does not move it backwards.
    /// </summary>
    private static bool MoveProjectileAxis(
        EnemyProjectile projectile,
        RoomLevelData level,
        Axis axis,
        SignedEightEight speed,
        EnemyProjectileBlockCollision collision)
    {
        FixedCoordinate current = axis == Axis.Horizontal ? projectile.Position.X : projectile.Position.Y;
        int position = current.Whole;
        bool movingNegative = speed.IsNegative;
        FixedCoordinate next = current.MovedBy(speed.ToSixteenSixteenDelta());
        int nextPosition = next.Whole;

        int movementRadius = axis == Axis.Horizontal ? projectile.Radius.X : projectile.Radius.Y;
        int perpendicularPosition = axis == Axis.Horizontal
            ? projectile.Position.Y.Whole
            : projectile.Position.X.Whole;
        int perpendicularRadius = axis == Axis.Horizontal
            ? projectile.Radius.Y
            : projectile.Radius.X;

        // The block scan checks every room block crossed by the projectile's perpendicular diameter
        // (EnemyProjectileBlockScan). The positive edge is the radius's last pixel, hence radius - 1. The edge wraps as
        // CoordinateAxis states.
        int movementEdge = TerrainScanEdges.Edge(nextPosition +
            (movingNegative ? -movementRadius : movementRadius - 1));
        var scan = EnemyProjectileBlockScan.Across(
            movementEdge,
            TerrainScanEdges.Edge(perpendicularPosition - perpendicularRadius),
            TerrainScanEdges.Edge(perpendicularPosition + perpendicularRadius - 1),
            axis);
        EnemyProjectileBlockReaction reaction = collision.Reaction(level, new EnemyProjectileScannedMove(projectile, scan, movingNegative, movementEdge));
        if (reaction != EnemyProjectileBlockReaction.Passes)
        {
            // The horizontal and vertical block scans stop the projectile flush against the block boundary it reached
            // and clear its fraction of a pixel, so a fast downward projectile lands on the floor rather than above it.
            int snappedPosition = reaction is EnemyProjectileBlockReaction.StopsAligned aligned
                ? aligned.Position
                : movingNegative
                    ? TerrainScanEdges.Edge(RoomGridConversions.BlockEnd(movementEdge) + movementRadius + 1)
                    : TerrainScanEdges.Edge(RoomGridConversions.BlockStart(movementEdge) - movementRadius);
            bool snapDoesNotMoveBackwards = reaction is EnemyProjectileBlockReaction.StopsAligned || (movingNegative
                ? snappedPosition <= position
                : snappedPosition >= position);

            if (axis == Axis.Horizontal)
            {
                projectile.Position = projectile.Position.WithFractionX(PixelFraction.None);
                if (snapDoesNotMoveBackwards)
                    projectile.Position = projectile.Position.WithWholeX(snappedPosition);
            }
            else
            {
                projectile.Position = projectile.Position.WithFractionY(PixelFraction.None);
                if (snapDoesNotMoveBackwards)
                    projectile.Position = projectile.Position.WithWholeY(snappedPosition);
            }
            return true;
        }

        if (axis == Axis.Horizontal)
        {
            projectile.Position = projectile.Position.WithX(next);
        }
        else
        {
            projectile.Position = projectile.Position.WithY(next);
        }
        return false;
    }

    /// <summary>
    /// Spawns a dust cloud, smoke or an explosion, drawn from the pictures every room shares, playing the animation the
    /// spawner chooses: Rinka deaths, Boulder's impact clouds, the bosses' explosions and every other spawner share it.
    /// </summary>
    internal void SpawnDustOrExplosion(
        Position16<RoomPixels> position,
        DustExplosionAnimation animation)
    {
        // The animation is chosen before a place is taken, so an undefined one fails without taking a place. The spawner
        // chooses it: the Rinka's is the small explosion, and the Boulder's its impact cloud.
        EnemyProjectile? projectile = AllocateEnemyProjectile(RoomEnemyProjectileKind.DustOrExplosion, DustExplosionProjectileBehavior.Instance,
            graphics: SpriteGraphics.SharedStandard, new DustExplosionProjectileAnimation(animation));
        if (projectile is null)
            return;

        projectile.Position = projectile.Position.WithWhole(position);
    }
}

using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// Samus's position, to a fraction of a pixel, her radius and vertical speed, which room collision
/// reads.
/// </summary>
/// <remarks>
/// Positions keep their whole pixels and fractions of a pixel apart because collision intentionally
/// sets each on its own (for example, a right wall puts Samus at the largest fraction of her pixel).
/// Collapsing this state to floats would erase those observable edge semantics.
/// </remarks>
public sealed partial class SamusKinematicsState
{
    /// <summary>
    /// The solid enemy Samus met moving in each direction, holding no entry for a direction where she met none, kept until
    /// the end of the enemy pass clears them; the corpses' and idle shutters' contact tests observe this delayed result.
    /// They name enemies of the room they were made in, which forgets them when it unloads (#1702).
    /// </summary>
    internal Dictionary<SamusCollisionDirection, ISolidEnemy> SolidEnemyContactsByDirection { get; } = [];

    /// <summary>Constructs kinematics with no owner, for block collision that moves no Samus.</summary>
    public SamusKinematicsState()
    {
    }

    /// <summary>
    /// A copy of this body's collision geometry for a probe that must not move
    /// Samus. The probe keeps the Samus owner, because block reactions reached by
    /// such probes (spike damage, speed-block setup) act on the real Samus.
    /// </summary>
    internal SamusKinematicsState CreateCollisionProbe()
    {
        var probe = new SamusKinematicsState();
        probe.Position = Position;
        probe.Radius = Radius;
        probe.VerticalVelocity = VerticalVelocity;
        probe.YAcceleration = YAcceleration;
        probe.PositionAdjustedBySlope = PositionAdjustedBySlope;
        // Probes still call the solid-enemy detector before blocks. The
        // per-frame actor snapshots are immutable, so the probe shares them.
        probe.InteractiveEnemies = InteractiveEnemies;
        return probe;
    }

    /// <summary>
    /// Current snapshot, in the game's order, of the interactive enemies and the collision
    /// values of the enemies it lists.
    /// </summary>
    /// <remarks>
    /// The enemies Samus's movement collides with, solid or frozen, which every ordinary movement meets before room
    /// blocks; a room whose enemies have not been placed has none.
    /// </remarks>
    public IReadOnlyList<SolidEnemyCollisionBody> InteractiveEnemies { get; set; } =
        Array.Empty<SolidEnemyCollisionBody>();

    /// <summary>
    /// Room position, to a fraction of a pixel.
    /// Collision deliberately overwrites the whole pixels or the fraction on their own (a right wall puts Samus at the
    /// largest fraction of her pixel), which the operations on each part preserve.
    /// </summary>
    public FixedPosition<RoomPixels> Position { get; set; }

    /// <summary>
    /// Collision half-extents: X is always every pose's horizontal radius
    /// (<see cref="SamusPoseCollisionDefinitions.HorizontalRadius"/>); Y is the pose-defined radius.
    /// </summary>
    public Extent16<RoomPixels> Radius { get; set; } = new(SamusPoseCollisionDefinitions.HorizontalRadius, 0);

    /// <summary>
    /// Her vertical velocity (#2569): one value holding how fast she moves vertically and which way, whose rest and apex
    /// readings the vertical moves and the jump-release test depend on (<see cref="SamusVerticalVelocity"/>).
    /// </summary>
    public SamusVerticalVelocity VerticalVelocity { get; set; }

    /// <summary>The gravity applied to vertical speed.</summary>
    public UnsignedSixteenSixteen YAcceleration { get; set; }

    /// <summary>
    /// Whether a slope supports her: a downward square-slope clip or a horizontal move's slope alignment leaves her supported,
    /// which the next vertical move without speed reads for its one-pixel grounding probe, and the next terrain Y move of
    /// some distance ends.
    /// </summary>
    public bool PositionAdjustedBySlope { get; internal set; }

    /// <summary>A downward square-slope clip, or a horizontal move's alignment that adjusted her height, leaves her supported.</summary>
    internal void RestOnSlope() => PositionAdjustedBySlope = true;

    /// <summary>A terrain Y move of some distance ends the slope's support.</summary>
    internal void LeaveSlope() => PositionAdjustedBySlope = false;

    /// <summary>Publishes the result of one directional solid-enemy probe: the enemy met, or null.</summary>
    internal void RecordSolidEnemyCollision(
        SamusCollisionDirection direction,
        ISolidEnemy? solidEnemy)
    {
        if (solidEnemy is null)
            SolidEnemyContactsByDirection.Remove(direction);
        else
            SolidEnemyContactsByDirection[direction] = solidEnemy;
    }
}

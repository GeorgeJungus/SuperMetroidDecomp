using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Movement;

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// Enemy movement against room terrain: horizontal and vertical steps with square and
/// non-square slopes, solid-ahead probes, and the spike/enemy-breakable block reaction that spawns its room object
/// among the room's room objects.
/// </summary>
internal sealed partial class EnemyTerrain
{
    /// <summary>
    /// The columns a horizontal extension or the rows a vertical one leads an enemy's lookup on by, as the reaction
    /// step repeats them; none for an extension that ends its chain or a block of any other kind.
    /// </summary>
    private static Offset16<RoomBlocks>? ExtensionLink(RoomCollisionBlock block) => block.CollisionType switch
    {
        RoomCollisionType.HorizontalExtension when block.Behavior.EndsExtension is false =>
            Offset16<RoomBlocks>.Of(block.Behavior.ExtensionOffset, 0),
        RoomCollisionType.VerticalExtension when block.Behavior.EndsExtension is false =>
            Offset16<RoomBlocks>.Of(0, block.Behavior.ExtensionOffset),
        RoomCollisionType.Air or RoomCollisionType.Slope or RoomCollisionType.SpikeAir or
            RoomCollisionType.SpecialAir or RoomCollisionType.ShootableAir or
            RoomCollisionType.HorizontalExtension or RoomCollisionType.UnrevealedAir or
            RoomCollisionType.BombableAir or RoomCollisionType.SolidBlock or RoomCollisionType.DoorBlock or
            RoomCollisionType.SpikeBlock or RoomCollisionType.SpecialBlock or
            RoomCollisionType.ShootableBlock or RoomCollisionType.VerticalExtension or
            RoomCollisionType.GrappleBlock or RoomCollisionType.BombableBlock => null,
        _ => throw new InvalidOperationException($"Undefined RoomCollisionType {block.CollisionType}."),
    };

    /// <summary>
    /// Resolves signed extension links exactly as the step repeats them: each link leads on in the room's reading
    /// order (<see cref="RoomReadingOrder"/>), so a horizontal link past a row's end continues on the next row.
    /// A chain that loops fails loudly; a valid chain ends within the room's blocks.
    /// </summary>
    /// <returns>The block the chain ends on, or null when the start or a link lies outside the room's grid.</returns>
    internal static RoomCollisionBlock? ResolveEnemyCollisionBlock(
        RoomLevelData level,
        Position16<RoomBlocks> start)
    {
        Position16<RoomBlocks>? reached = start;
        for (int link = 0; link <= level.Size.Area; link++)
        {
            if (reached is not { } block || !level.Size.Contains(block))
                return null;
            RoomCollisionBlock collision = level.GetCollisionBlock(block);
            if (ExtensionLink(collision) is not { } extension)
                return collision;
            reached = RoomReadingOrder.Step(block, extension, level.Size.X);
        }

        throw new InvalidDataException(
            $"Enemy collision extension chain from block ({start.X},{start.Y}) is cyclic.");
    }

    /// <summary>Looks up the authored height of a slope shape at an already oriented block-local X.</summary>
    internal static int ReadNonSquareSlopeHeight(RoomBlockBehavior behavior, int xWithinBlock) =>
        behavior.Slope.Shape.HeightAt(xWithinBlock);
}

using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// Primitives used by Samus's non-square slope collision path.
/// </summary>
/// <remarks>
/// Super Metroid does not reduce slopes to a line equation. A block's slope shape selects one of 32
/// sixteen-sample height profiles, while a separate multiplier scales grounded horizontal
/// displacement. The profiles and multipliers give the exact discrete geometry and whole-pixel
/// movement.
/// </remarks>
public static partial class SamusSlopePhysics
{
    /// <summary>
    /// The slope's height under the pixel column <paramref name="xPosition"/>: its profile read at the column's offset
    /// within its block, or, for a horizontally flipped slope, at the offset measured from the block's far edge.
    /// </summary>
    public static int ReadAlignmentHeight(
        RoomBlockBehavior behavior,
        int xPosition)
    {
        int column = behavior.Slope.FlipsHorizontally
            ? RoomGridConversions.OffsetFromBlockEnd(xPosition)
            : RoomGridConversions.OffsetWithinBlock(xPosition);
        return behavior.Slope.Shape.HeightAt(column);
    }
}

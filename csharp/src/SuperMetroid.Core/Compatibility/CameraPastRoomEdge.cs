namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// How the camera moves, and how places are measured from it, at the room's top and left edges (#2568): a camera step
/// that carries the view above or left of the room's origin leaves it counted back from the far end of the room's
/// coordinates, where the camera's next clamp reads it as lying before the room and returns it to the edge; the camera's
/// comparisons with its ideal place and its scroll boundaries are taken by the sign of their difference, the short way;
/// and a place's distance from the camera, which decides whether an enemy, a projectile or a shinespark echo is on
/// screen and where a boss's body and line scrolls are drawn from, is the short-way difference too, so an actor past the
/// room's top or left edge lies a short way off the view rather than far beyond its right or bottom.
/// </summary>
/// <remarks>
/// Consulted by the camera's tracking, its scroll-zone handling and its grapple slow scroll on every update that moves
/// it, after Samus's movement; by the background's scroll as it follows the foreground; and by every view and
/// processing-window test, deletion test and screen place that measures from the camera, in the update of the actor
/// tested. Evidence: the original's scroll-zone checks (<c>$80:A528</c>, <c>$80:A641</c>, <c>$80:A6BB</c>,
/// <c>$80:A731</c>, <c>$80:A893</c>, <c>$80:A936</c>) clear the layer's position only when its word reads negative and
/// compare each proposed position with a scroll boundary by a sixteen-bit subtraction's sign; the enemy and projectile
/// view tests subtract the layer's position from the actor's as words; the Ridley full-movie and 100% recorded movies
/// replay the camera's place on every update.
/// </remarks>
public static partial class CameraPastRoomEdge
{
    /// <summary>
    /// A scroll coordinate read as the signed scroll it stands for, -32768 through 32767: a scroll counted back from the far
    /// end of the coordinates reads as that many pixels above or left of the origin.
    /// </summary>
    /// <param name="coordinate">The scroll coordinate computed, which may lie past either end of the coordinates.</param>
    public static int Signed(int coordinate) => CoordinateAxis.AsSigned(coordinate);
}

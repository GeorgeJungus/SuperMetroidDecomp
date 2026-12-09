namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// The motion a projectile inherits from Samus when it launches (#1521). Each of Samus's movement updates records the
/// distance it moved in one direction, overwriting only that direction; the next launch adds an inherited velocity to
/// the shot's own speed. The inherited velocity does not come from the net displacement: its whole pixels are the last
/// recorded distance in the shot's direction, but its fraction is the top part of the fraction recorded before that
/// direction, in the order camera vertical subspeed, leftward, rightward, upward, downward. A leftward shot therefore
/// inherits part of the camera's vertical subspeed, and a rightward shot part of the last leftward movement.
/// </summary>
/// <remarks>
/// <para>
/// Recorded by Samus's live horizontal and vertical movement, and by the camera's vertical tracking at the end of its
/// update; read when a beam, missile or Super Missile sets its launch velocity; cleared of its four distances, keeping
/// the camera subspeed, by the projectile update that precedes the next movement. Lifetime: Samus's; whoever builds a Samus creates
/// one with her and hands it to her.
/// </para>
/// <para>
/// Rules. The inherited velocity's whole pixels are the distance's whole pixels within a cycle of 256 pixels, read as
/// -128 through 127, and its fraction is the preceding fraction's 256ths of a pixel. An upward shot inherits a quarter
/// of its upward velocity, and nothing while the upward distance has no whole pixel in its cycle; that quarter is always
/// taken rising, so an upward distance whose whole pixels read as downward gives a quarter a full quarter-range further
/// up.
/// </para>
/// <para>
/// Evidence: the original launch reads each direction's velocity from storage that runs one place into the preceding
/// field; the projectile-inheritance probe checks all fifty native snapshot cases, live movement writes and a runtime
/// shot fired after controller-driven movement.
/// </para>
/// </remarks>
public sealed partial class ProjectileLaunchInheritance
{
    /// <summary>The four recorded distances: leftward, rightward, upward, downward.</summary>
    internal readonly SignedSixteenSixteen[] distances = new SignedSixteenSixteen[4];

    /// <summary>Records one vertical movement update's signed distance, replacing the last one in <paramref name="direction"/>.</summary>
    public void Record(VerticalDirection direction, SignedSixteenSixteen distance) => distances[Place(direction)] = distance;

    /// <summary>The place of a vertical direction's distance after the two horizontal ones: upward, then downward.</summary>
    private static int Place(VerticalDirection direction) => direction switch
    {
        VerticalDirection.Up => 2,
        VerticalDirection.Down => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "Undefined vertical direction."),
    };
}

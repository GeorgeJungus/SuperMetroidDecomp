namespace SuperMetroid.Core.Enemies;

/// <summary>
/// The speed at one mark of the shared quadratic enemy speed curve, used in either direction (#2157): the speed toward
/// increasing coordinates, negated at use for the way back.
/// </summary>
/// <param name="Speed">The speed toward increasing coordinates, rightward or downward, in pixels per frame.</param>
/// <remarks>
/// Several jump and orbit calculations choose their place along the curve by summing a mark's coarse speed
/// (<see cref="CoarseRise"/>), the speed kept to a 256th of a pixel: Beetom's and the hoppers'
/// climbs, <see cref="QuadraticCurveClimb"/>, Puyo's hop estimate, and Ki-Hunter wing orbits.
/// </remarks>
public readonly partial record struct QuadraticCurveSpeed(SignedSixteenSixteen Speed)
{
    /// <summary>
    /// How far the coarse speed toward increasing coordinates carries a mover in one update (#2537): the speed with its
    /// finest fraction dropped toward decreasing coordinates. A climb's search sums it for each place it passes
    /// (<see cref="QuadraticCurveClimb"/>, the Puyo's hop).
    /// </summary>
    internal SignedSixteenSixteen CoarseRise => Speed.RoundedDownToTwoFiftySixths();
}

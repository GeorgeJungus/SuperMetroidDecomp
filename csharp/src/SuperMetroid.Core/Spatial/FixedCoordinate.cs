namespace SuperMetroid.Core.Spatial;

/// <summary>One axis of a 16.16 fixed-point position: the whole pixel and its fraction, each wrapping at sixteen bits.</summary>
public readonly partial record struct FixedCoordinate
{
    /// <summary>The position at <paramref name="whole"/> pixels and <paramref name="fraction"/> 65536ths, each 0 through 65535.</summary>
    /// <param name="whole">The whole pixel, 0 through 65535; the coordinate range wraps past either end.</param>
    /// <param name="fraction">The fraction of a pixel, in 65536ths.</param>
    public FixedCoordinate(int whole, int fraction)
    {
        Whole = checked((ushort)whole);
        Fraction = checked((ushort)fraction);
    }

    /// <summary>The whole pixel, 0 through 65535; the coordinate range wraps past either end.</summary>
    public ushort Whole { get; init; }

    /// <summary>The fraction of a pixel, in 65536ths, 0 through <see cref="LastFraction"/>.</summary>
    public ushort Fraction { get; init; }

    /// <summary>
    /// The largest fraction, one 65536th short of the next whole pixel: where terrain stops a mover just before the
    /// pixel it may not enter (#1627).
    /// </summary>
    public const int LastFraction = FractionsPerPixel - 1;

    /// <summary>The fractions one pixel is counted in.</summary>
    private const int FractionsPerPixel = 65536;

    /// <summary>The part of a pixel the position lies past its whole pixel (#2555).</summary>
    public PixelFraction FractionOfPixel => new(Fraction);

    /// <summary>Replaces only the part of a pixel past the whole pixel, keeping the whole pixel (#2555).</summary>
    public FixedCoordinate WithFraction(PixelFraction fraction) => this with { Fraction = checked((ushort)fraction.FinestSteps) };

    /// <summary>The position <paramref name="subpixels"/> 65536ths of a pixel from the origin, around the wrapping coordinate range.</summary>
    private static FixedCoordinate FromSubpixels(uint subpixels) =>
        new(unchecked((ushort)(subpixels >> 16)), unchecked((ushort)subpixels));

    /// <summary>The position counted in 65536ths of a pixel from the origin: the whole pixel times 65536 plus the fraction.</summary>
    private uint Subpixels => ((uint)Whole << 16) | Fraction;

    /// <summary>Replaces only the whole pixel, 0 through 65535, keeping the fraction.</summary>
    public FixedCoordinate WithWhole(int whole) => this with { Whole = checked((ushort)whole) };

    /// <summary>
    /// This position moved by <paramref name="displacement"/>: the fraction carries into the whole pixel, and the whole
    /// pixel wraps around the coordinate range in either direction, so a mover pushed past either edge reappears at the
    /// other, exactly as the game's 16.16 movers place it.
    /// </summary>
    public FixedCoordinate MovedBy(SignedSixteenSixteen displacement) =>
        FromSubpixels(unchecked(Subpixels + (uint)displacement.RawValue));

    /// <summary>
    /// This position moved toward increasing coordinates by <paramref name="distance"/>, the fraction carrying into the
    /// whole pixel, which wraps around the coordinate range as <see cref="MovedBy(SignedSixteenSixteen)"/> does.
    /// </summary>
    public FixedCoordinate MovedForward(UnsignedSixteenSixteen distance) => FromSubpixels(unchecked(Subpixels + distance.RawValue));

    /// <summary>
    /// Whether moving this position toward increasing coordinates by <paramref name="distance"/> carries its fraction of a
    /// pixel across a pixel's edge (#2555): the two fractions together reach a whole pixel.
    /// </summary>
    public bool CrossesPixelEdgeMovingForward(UnsignedSixteenSixteen distance) => Fraction + distance.Fraction >= FractionsPerPixel;

    /// <summary>
    /// Whether moving this position toward decreasing coordinates by <paramref name="distance"/> borrows its fraction of a
    /// pixel across a pixel's edge (#2555): the distance's fraction is larger than the position's.
    /// </summary>
    public bool CrossesPixelEdgeMovingBack(UnsignedSixteenSixteen distance) => Fraction < distance.Fraction;

    /// <summary>
    /// This position moved toward decreasing coordinates by <paramref name="distance"/>, the fraction borrowing from the
    /// whole pixel, which wraps around the coordinate range as <see cref="MovedBy(SignedSixteenSixteen)"/> does.
    /// </summary>
    public FixedCoordinate MovedBack(UnsignedSixteenSixteen distance) => FromSubpixels(unchecked(Subpixels - distance.RawValue));
}

namespace SuperMetroid.Core.Spatial;

/// <summary>A two-dimensional position: whole pixels and a fraction of a pixel on each axis, neither negative.</summary>
/// <typeparam name="TSpace">The coordinate space of the position.</typeparam>
/// <remarks>
/// Placing something at a whole-pixel point (<see cref="WithWhole"/>, <see cref="WithWholeX"/>,
/// <see cref="WithWholeY"/> and their wrapping forms) keeps the fractions of a pixel it already had, as the game's own
/// placements do (#2184). This is stated once here for every such placement: a Zoa sent back to the point it rose from
/// when its flight leaves the screen, or a Ninja Pirate set on its post's row when its dive lands, starts its next
/// movement from the fractions its last one left, and those fractions decide on which update that movement reaches each
/// next whole pixel. Only <see cref="FromWhole"/> and the fraction writes clear or set them.
/// </remarks>
public readonly partial record struct FixedPosition<TSpace>(FixedCoordinate X, FixedCoordinate Y)
    where TSpace : ISpatialSpace
{
    /// <summary>The whole-pixel position, discarding the fractions of a pixel.</summary>
    public Position16<TSpace> Whole => new(X.Whole, Y.Whole);

    /// <summary>A whole-pixel position with no fraction of a pixel.</summary>
    public static FixedPosition<TSpace> FromWhole(Position16<TSpace> whole) =>
        new(FixedCoordinate.FromWhole(whole.X), FixedCoordinate.FromWhole(whole.Y));

    /// <summary>
    /// Replaces both whole-pixel coordinates and keeps both fractions of a pixel, as game code that
    /// sets only the whole-pixel position does.
    /// </summary>
    public FixedPosition<TSpace> WithWhole(Position16<TSpace> whole) =>
        new(X.WithWhole(whole.X), Y.WithWhole(whole.Y));

    /// <summary>
    /// Keeps both whole-pixel coordinates and clears both fractions of a pixel (#2555), as game code that places a thing
    /// on its whole pixels does.
    /// </summary>
    public FixedPosition<TSpace> WithoutFractions() => new(X.WithoutFraction(), Y.WithoutFraction());

    /// <summary>Replaces the X axis.</summary>
    public FixedPosition<TSpace> WithX(FixedCoordinate x) => this with { X = x };

    /// <summary>Replaces the Y axis.</summary>
    public FixedPosition<TSpace> WithY(FixedCoordinate y) => this with { Y = y };

    /// <summary>Replaces only the X whole pixels, as game code that sets only the whole pixels does.</summary>
    public FixedPosition<TSpace> WithWholeX(int whole) => WithX(X.WithWhole(whole));

    /// <summary>Replaces only the Y whole pixels, as game code that sets only the whole pixels does.</summary>
    public FixedPosition<TSpace> WithWholeY(int whole) => WithY(Y.WithWhole(whole));

    /// <summary>Replaces only the X fraction of a pixel, as game code that sets only the fraction does.</summary>
    public FixedPosition<TSpace> WithFractionX(PixelFraction fraction) => WithX(X.WithFraction(fraction));

    /// <summary>Replaces only the Y fraction of a pixel, as game code that sets only the fraction does.</summary>
    public FixedPosition<TSpace> WithFractionY(PixelFraction fraction) => WithY(Y.WithFraction(fraction));

    /// <summary>Translates the whole pixels by a signed offset (<see cref="CoordinateAxis.Wrap"/>); the fractions of a pixel are unchanged.</summary>
    public static FixedPosition<TSpace> operator +(FixedPosition<TSpace> position, Offset16<TSpace> offset) =>
        position.WithWhole(position.Whole + offset);

    /// <summary>Translates the whole pixels by the negated offset (<see cref="CoordinateAxis.Wrap"/>); the fractions of a pixel are unchanged.</summary>
    public static FixedPosition<TSpace> operator -(FixedPosition<TSpace> position, Offset16<TSpace> offset) =>
        position.WithWhole(position.Whole - offset);

    /// <summary>Moves only the Y axis by <paramref name="delta"/>, a fraction past a whole pixel carrying into the
    /// whole pixels, which wrap.</summary>
    public FixedPosition<TSpace> AdvanceY(SignedSixteenSixteen delta) => WithY(Y.MovedBy(delta));
}

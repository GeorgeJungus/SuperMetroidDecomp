namespace SuperMetroid.Core.Spatial;

/// <summary>
/// A two-dimensional displacement or per-frame velocity, in pixels and fractions of a pixel. Each axis is one
/// <see cref="SignedSixteenSixteen"/>, so whole/fraction assembly, overflow and wrap live
/// in exactly one place.
/// </summary>
/// <typeparam name="TSpace">The coordinate space the displacement is measured in.</typeparam>
public readonly partial record struct FixedVector<TSpace>(SignedSixteenSixteen X, SignedSixteenSixteen Y)
    where TSpace : ISpatialSpace
{
    /// <summary>A displacement of whole pixels only.</summary>
    public static FixedVector<TSpace> FromWholePixels(Offset16<TSpace> offset) =>
        new(SignedSixteenSixteen.FromWholePixels(offset.X), SignedSixteenSixteen.FromWholePixels(offset.Y));

    /// <summary>Replaces the X axis.</summary>
    public FixedVector<TSpace> WithX(SignedSixteenSixteen x) => this with { X = x };

    /// <summary>Replaces the Y axis.</summary>
    public FixedVector<TSpace> WithY(SignedSixteenSixteen y) => this with { Y = y };

    /// <summary>Adds two displacements, carrying fractions and wrapping each axis at 65536 whole pixels.</summary>
    public static FixedVector<TSpace> operator +(FixedVector<TSpace> left, FixedVector<TSpace> right) =>
        new(left.X + right.X, left.Y + right.Y);

    /// <summary>Subtracts two displacements, fractions included, wrapping each axis at 65536 whole pixels.</summary>
    public static FixedVector<TSpace> operator -(FixedVector<TSpace> left, FixedVector<TSpace> right) =>
        new(left.X - right.X, left.Y - right.Y);
}

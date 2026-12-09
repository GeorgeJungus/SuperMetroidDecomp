namespace SuperMetroid.Core.Spatial;

/// <summary>
/// A two-dimensional velocity, acceleration or running displacement: each axis is one
/// <see cref="SignedEightEight"/> value, added to a <see cref="FixedPosition{TSpace}"/> after
/// promotion to a displacement (<c>ToDisplacement</c>), or summed update by update with its fractions kept.
/// </summary>
/// <typeparam name="TSpace">The coordinate space the velocity is measured in.</typeparam>
public readonly partial record struct PixelVelocity<TSpace>(SignedEightEight X, SignedEightEight Y)
    where TSpace : ISpatialSpace
{
    /// <summary>Replaces the X axis.</summary>
    public PixelVelocity<TSpace> WithX(SignedEightEight x) => this with { X = x };

    /// <summary>Replaces the Y axis.</summary>
    public PixelVelocity<TSpace> WithY(SignedEightEight y) => this with { Y = y };

    /// <summary>Negates the X speed, wrapping as a <see cref="SignedEightEight"/> does; Y is unchanged.</summary>
    public PixelVelocity<TSpace> ReversedX() => WithX(X.Negated());
}

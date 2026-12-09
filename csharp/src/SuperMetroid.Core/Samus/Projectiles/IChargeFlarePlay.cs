using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>A charge-flare component's ordinary animation, whatever its pictures (#2553, <see cref="ChargeFlarePlay{TSegment, TPicture}"/>).</summary>
internal interface IChargeFlarePlay
{
    /// <summary>Returns the component to its first picture, its wait spent.</summary>
    void Clear();
}

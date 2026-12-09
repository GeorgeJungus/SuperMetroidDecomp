using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;

namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>
/// Beam charge state: the charge count and the Hyper Beam's flare, the charge sampled before the charge input, the
/// charged-shot glow, the charge pulse and each flare component's animation.
/// </summary>
internal sealed partial class BeamChargeState
{
    /// <summary>
    /// Clears the charge, its count and the Hyper Beam's flare alike, as a Varia or Gravity Suit's pickup does (#1577)
    /// and every shot, special attack and cancellation that ends a charge does.
    /// </summary>
    internal void ClearCount() => Level = BeamChargeLevel.None;

    /// <summary>
    /// The charge as its tests read it now (#2560): the updates Samus has held it, counted once each update she holds it
    /// up to <see cref="BeamChargeDefinitions.SpecialAttackCounter"/>, whose named stages arm the charged shot, start the
    /// charging sound and show the flare's components; or the Hyper Beam's flare (#1682), which a Hyper Beam shot starts in
    /// place of the charge and which ends when the flare's fast sparks show their last frame or anything clears the charge.
    /// </summary>
    public BeamChargeLevel Level { get; internal set; } = BeamChargeLevel.None;

    /// <summary>Each flare component's ordinary animation: the picture it shows and the wait it holds it for.</summary>
    private IdentityTable<ChargeFlareComponent, IChargeFlarePlay> Flares { get; } = new(ChargeFlarePlays.Of);

    /// <summary>
    /// The Hyper Beam's backward count of each component's pictures (#2553), or none while the ordinary flare plays: a
    /// Hyper Beam shot starts it from the last pictures, the first backward update with the Hyper Beam takes the ordinary
    /// flare over where it stands, and a restart or a clear of the flare ends it.
    /// </summary>
    private IdentityTable<ChargeFlareComponent, IHyperBeamFlareCount>? HyperBeamCount { get; set; }

    /// <summary>Clears every flare component to its first picture with no wait, ending any Hyper Beam count.</summary>
    internal void ClearFlare()
    {
        HyperBeamCount = null;
        foreach (IChargeFlarePlay flare in Flares.Values)
            flare.Clear();
    }

    /// <summary>
    /// Clears the charge and its whole flare, as the shinespark windup and the grapple wall jump's launch do: the count
    /// and every flare component (#1577).
    /// </summary>
    internal void ClearChargeAndFlare()
    {
        ClearCount();
        ClearFlare();
    }
}

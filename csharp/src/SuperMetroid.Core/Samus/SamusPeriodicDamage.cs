using SuperMetroid.Core.Samus.Movement;

namespace SuperMetroid.Core.Samus;

/// <summary>
/// The periodic damage Samus takes: liquids, spikes, heat, the grapple's spikes and Draygon's turrets, and enemies and
/// room objects add to one amount through an update, and Samus's movement applies it once, divided by her suit.
/// </summary>
public sealed partial class SamusPeriodicDamage
{
    /// <summary>
    /// The periodic damage accumulated and not yet applied, in whole energy and its fraction: <c>Apply</c> applies and
    /// clears it once an update, so it holds no more than one update's contributions.
    /// </summary>
    internal EnergyAmount Pending { get; set; }

    /// <summary>Adds one periodic-damage contribution, in whole energy and its fraction.</summary>
    /// <remarks>
    /// Liquid, block and enemy damage all add to one amount, so fractions that together pass a whole energy add one to
    /// the whole damage.
    /// </remarks>
    public void Accumulate(EnergyAmount damage) => Pending += damage;
}

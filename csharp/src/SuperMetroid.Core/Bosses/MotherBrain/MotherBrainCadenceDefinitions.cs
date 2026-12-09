namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The counter cadences and phases of Mother Brain's fight, the Baby Metroid's rescue and the Baby Metroid's drain (#1606):
/// their shakes, flashes, sounds, rise, posture changes and the rainbow beam's colours and ammunition drain.
/// </summary>
internal static partial class MotherBrainCadenceDefinitions
{
    /// <summary>
    /// The enemy passes on which Mother Brain's rotting corpse queues its dust's liquid-damage sound with the dust,
    /// counted on the enemy-pass counter at the period's first place.
    /// </summary>
    internal static readonly UpdateCadence CorpseDustSound = new(8, 0);
}

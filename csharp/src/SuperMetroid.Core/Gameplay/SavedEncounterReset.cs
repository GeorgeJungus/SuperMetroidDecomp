using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Gameplay;

/// <summary>
/// The defeated encounters <see cref="GameplayAssists.EncounterResetOnLoad"/> returns to their undefeated state when a
/// regular save is loaded: the bosses, minibosses and Torizos of whole areas, story events, and the opened doors that keep
/// a defeated door guardian away.
/// </summary>
public sealed partial record SavedEncounterReset
{
}

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// How far Mother Brain's neck angles turn each update while her neck moves (#1951): both the lower and the upper angle
/// turn by the rate her current motion sets.
/// </summary>
internal static partial class MotherBrainNeckTurnDefinitions
{
    /// <summary>
    /// Five steps an update: the fast throws of her neck as she stands from the fake death, fires the rainbow beam,
    /// finishes Samus off, revives, recovers from a recoil and dies.
    /// </summary>
    internal static readonly RotationAngle Fast = RotationAngle.FromSteps(5);
}

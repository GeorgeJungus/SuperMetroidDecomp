namespace SuperMetroid.Core.Samus.Poses;

/// <summary>
/// The written key of each <see cref="SamusTurningAim"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class SamusTurningAimKeys
{
    /// <summary>Each SamusTurningAim member's written key.</summary>
    internal static WrittenKeys<SamusTurningAim> Written { get; } = new(new Dictionary<SamusTurningAim, string>
    {
        [SamusTurningAim.Up] = "Up",
        [SamusTurningAim.Neutral] = "Neutral",
        [SamusTurningAim.Down] = "Down",
    });
}

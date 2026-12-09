namespace SuperMetroid.Core.Samus.Colours;

/// <summary>
/// The written key of each <see cref="SamusSuit"/> (#2520, #2565), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class SamusSuitKeys
{
    /// <summary>Each SamusSuit member's written key.</summary>
    internal static WrittenKeys<SamusSuit> Written { get; } = new(new Dictionary<SamusSuit, string>
    {
        [SamusSuit.Power] = "Power",
        [SamusSuit.Varia] = "Varia",
        [SamusSuit.Gravity] = "Gravity",
    });
}

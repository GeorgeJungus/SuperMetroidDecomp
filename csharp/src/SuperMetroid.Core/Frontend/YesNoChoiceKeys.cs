namespace SuperMetroid.Core.Frontend;

/// <summary>
/// The written key of each <see cref="YesNoChoice"/> (#2520, #2565), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class YesNoChoiceKeys
{
    /// <summary>Each YesNoChoice member's written key.</summary>
    internal static WrittenKeys<YesNoChoice> Written { get; } = new(new Dictionary<YesNoChoice, string>
    {
        [YesNoChoice.Yes] = "Yes",
        [YesNoChoice.No] = "No",
    });
}

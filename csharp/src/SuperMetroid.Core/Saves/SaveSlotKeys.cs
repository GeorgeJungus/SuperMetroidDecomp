namespace SuperMetroid.Core.Saves;

/// <summary>
/// The written key of each <see cref="SaveSlot"/> (#2520, #2565), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class SaveSlotKeys
{
    /// <summary>Each SaveSlot member's written key.</summary>
    internal static WrittenKeys<SaveSlot> Written { get; } = new(new Dictionary<SaveSlot, string>
    {
        [SaveSlot.A] = "A",
        [SaveSlot.B] = "B",
        [SaveSlot.C] = "C",
    });
}

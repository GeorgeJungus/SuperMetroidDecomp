namespace SuperMetroid.Core.Frontend.FileSelect;

/// <summary>
/// The written key of each <see cref="FileSelectItem"/> (#2520, #2565), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class FileSelectItemKeys
{
    /// <summary>Each FileSelectItem member's written key.</summary>
    internal static WrittenKeys<FileSelectItem> Written { get; } = new(new Dictionary<FileSelectItem, string>
    {
        [FileSelectItem.SlotA] = "SlotA",
        [FileSelectItem.SlotB] = "SlotB",
        [FileSelectItem.SlotC] = "SlotC",
        [FileSelectItem.Copy] = "Copy",
        [FileSelectItem.Clear] = "Clear",
        [FileSelectItem.Exit] = "Exit",
    });
}

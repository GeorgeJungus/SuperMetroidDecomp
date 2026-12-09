namespace SuperMetroid.Core.Frontend.Map;

/// <summary>
/// The written key of each <see cref="MapScrollDirection"/> (#2520), written out so renaming a member never changes a
/// name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class MapScrollDirectionKeys
{
    /// <summary>Each MapScrollDirection member's written key.</summary>
    internal static WrittenKeys<MapScrollDirection> Written { get; } = new(new Dictionary<MapScrollDirection, string>
    {
        [MapScrollDirection.Left] = "Left",
        [MapScrollDirection.Right] = "Right",
        [MapScrollDirection.Up] = "Up",
        [MapScrollDirection.Down] = "Down",
    });
}

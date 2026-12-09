namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>
/// The written key of each <see cref="CollectibleBlockPairs.Pair"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class CollectibleBlockPairKeys
{
    /// <summary>Each block pair's written key.</summary>
    internal static WrittenKeys<CollectibleBlockPairs.Pair> Written { get; } = new(new Dictionary<CollectibleBlockPairs.Pair, string>
    {
        [CollectibleBlockPairs.Pair.Solid] = "Solid",
        [CollectibleBlockPairs.Pair.FirstDoor] = "FirstDoor",
        [CollectibleBlockPairs.Pair.SecondDoor] = "SecondDoor",
        [CollectibleBlockPairs.Pair.ThirdDoor] = "ThirdDoor",
    });
}

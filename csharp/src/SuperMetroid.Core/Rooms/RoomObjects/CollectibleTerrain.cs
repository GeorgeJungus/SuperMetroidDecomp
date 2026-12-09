using SuperMetroid.Core.Rooms.Artwork;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The terrain an item lying in the room shows its looks in (#2558): a tank's own blocks, which its kind pictures, or the
/// block pair an item that shows its own picture took (<see cref="CollectibleBlockPairs"/>), over which its picture shows.
/// </summary>
internal abstract partial record CollectibleTerrain
{
    /// <summary>Only the two terrains below exist.</summary>
    private CollectibleTerrain()
    {
    }

    /// <summary>Whether the item shows its own picture over the terrain it writes.</summary>
    internal abstract bool ShowsOwnPicture { get; }

    /// <summary>A tank's own blocks.</summary>
    private sealed partial record TankTerrain : CollectibleTerrain
    {
        /// <inheritdoc/>
        internal override bool ShowsOwnPicture => false;
    }

    /// <summary>The block pair an item that shows its own picture took.</summary>
    /// <param name="Pair">The pair the item took.</param>
    private sealed partial record OwnPictureTerrain(CollectibleBlockPairs.Pair Pair) : CollectibleTerrain
    {
        /// <inheritdoc/>
        internal override bool ShowsOwnPicture => true;
    }
}

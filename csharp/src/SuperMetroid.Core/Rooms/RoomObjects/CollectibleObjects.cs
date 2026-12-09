using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// The room's in-world collectibles' service (#1554): item and tank setup, the touches and shots that trigger them, the
/// pickup with its message, fanfare and inventory, and each collectible's picture where it lies. Each item is a typed
/// room object (<see cref="CollectibleObject"/>) that holds and advances its own state.
/// </summary>
internal sealed partial class CollectibleObjects
{
    /// <summary>The room's places, searched for the item a touch or a shot reaches and for the items the room holds.</summary>
    private readonly RoomObjectPlaceList _places;

    /// <summary>
    /// Publishes Samus contact with a visible item block. The item's touch setup
    /// finds the item room object sharing this block and moves it to its touched phase,
    /// which the following room-object step collects.
    /// </summary>
    public bool TryNotifyCollectibleTouch(Position16<RoomBlocks> block)
    {
        foreach (RoomObjectPlace place in _places.FromLastPlace)
        {
            if (!place.Active || place.Block != block || place.Behaviour is not CollectibleObject item)
                continue;
            // The pickup message keeps both the visible block and the item that lies on it. As the message closes,
            // Samus's movement can touch that block before the room objects' update empties and removes the item. A touch
            // finds the item by its block whatever it is doing, so it is acknowledged here without being collected again
            // or disturbing what it does as the message closes.
            if (item.Phase is CollectiblePhase.AwaitingMessage or CollectiblePhase.ResumeAfterMessage or
                CollectiblePhase.EmptyAwaitingDelete)
                return true;
            if (item.Phase is not (
                    CollectiblePhase.Visible or CollectiblePhase.VisibleTouched or
                    CollectiblePhase.ShotBlockVisible or CollectiblePhase.ShotBlockVisibleTouched))
                return false;
            item.Trigger();
            return true;
        }
        return false;
    }
}

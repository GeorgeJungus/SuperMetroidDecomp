using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Rooms.Scrolling;

/// <summary>The room's scroll triggers and scroll extensions: their setup, and Samus's touch of a trigger.</summary>
internal sealed partial class ScrollObjects
{
    /// <summary>
    /// Each scroll-trigger block's owner, the first trigger at the block in the update order, bound once when the room's
    /// objects are loaded. A trigger is never deleted or moved, and only a trigger writes a scroll-trigger block (its own),
    /// so every such block a touch can meet is a key.
    /// </summary>
    private readonly Dictionary<Position16<RoomBlocks>, ScrollTriggerObject> _owners = [];

    /// <summary>
    /// Applies the scroll trigger's touch to the already-resolved origin of its special-air trigger block.
    /// </summary>
    /// <param name="block">The room block of the trigger origin, after any scroll-extension traversal, which the room load
    /// bound to its trigger.</param>
    /// <remarks>
    /// The first touch makes the trigger's writes run on the next room-object update; further collision probes before
    /// then change nothing. The first trigger at the block in the update order takes the touch.
    /// </remarks>
    public void NotifyScrollTouch(Position16<RoomBlocks> block) => _owners[block].Touch();
}

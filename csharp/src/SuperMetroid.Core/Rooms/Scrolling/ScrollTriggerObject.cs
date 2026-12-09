using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Rooms.Scrolling;

/// <summary>
/// A room's scroll trigger (#1554): a block of special air that, once Samus touches it, applies its room's authored scroll
/// change on the next room-object update and then rests again, ready for the next touch.
/// </summary>
/// <param name="change">The room's authored scroll change.</param>
internal sealed partial class ScrollTriggerObject(RoomScrollChange change) : RoomObjectBehaviour
{
    /// <summary>Whether Samus has touched the trigger since its writes last ran; repeated touches before then change nothing.</summary>
    internal bool Triggered { get; set; }

    /// <summary>Samus touches the trigger: its writes run on the next room-object update.</summary>
    internal void Touch() => Triggered = true;
}

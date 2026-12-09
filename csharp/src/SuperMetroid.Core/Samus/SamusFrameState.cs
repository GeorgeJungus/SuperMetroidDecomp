using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.Samus;

/// <summary>
/// Samus and her state across frames: the actor, movement mode, prospective poses, colours and load appearance. What one
/// frame's movement, grapple, X-ray and death steps did is that frame's own (<see cref="SamusControlFrame"/>).
/// </summary>
internal sealed partial class SamusFrameState : IRoomSamusAccess
{
    /// <summary>
    /// Samus (#2554): the one the runtime started with, until a game's start, a saved game's load, the Zebes arrival or an
    /// attract demo initializes the Samus it plays with, as each does before its first room loads.
    /// </summary>
    public SamusState Samus
    {
        get;
        internal set => field = Ensure.NotNull(value);
    }

    /// <summary>Samus as the room's colour effects see her each time one reads her (#2391).</summary>
    IRoomSamus IRoomSamusAccess.Current => Samus.RoomView;
}

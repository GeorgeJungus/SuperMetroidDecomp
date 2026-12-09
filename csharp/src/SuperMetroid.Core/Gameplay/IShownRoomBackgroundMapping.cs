using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Samus.Abilities;

namespace SuperMetroid.Core.Gameplay;

/// <summary>
/// What each kind of background maps to (#2544): a consumer implements one method for each, and a background calls the one
/// for its kind (<c>ShownRoomBackground.Map</c>), so every kind is mapped and none is left to a fallback.
/// </summary>
/// <typeparam name="TResult">What each kind of background maps to.</typeparam>
public interface IShownRoomBackgroundMapping<out TResult>
{
    /// <summary>The value of a background showing nothing.</summary>
    TResult Nothing();
}

using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// A save station (#1554, #2484). It draws its pod once and stays still until Samus stands centred on its floor; that touch
/// asks the frontend whether to save, an accepted save flashes the pod's lights for their authored loops
/// (<see cref="StationAnimationDefinitions"/>) and then publishes the saved-game message, and the save is over once the
/// message closes or the answer is no. The pod and its flash each play on the shared animation player (#2480).
/// </summary>
/// <param name="savedAt">The load station the station saves at, as its placement named it.</param>
internal sealed partial class SaveStationObject(LoadStation savedAt) : RoomObjectBehaviour
{
    /// <summary>Where the station stands in a save, from Samus's accepted touch of its floor on.</summary>
    public SaveStationPhase SavePhase { get; private set; }

    /// <summary>Samus's accepted touch of the idle station's floor, which the station's next update takes (#2545).</summary>
    internal void Trigger() => SavePhase = SaveStationPhase.Touched;
}

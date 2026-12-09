using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Backgrounds;

namespace SuperMetroid.Core.Enemies;

/// <summary>The Ceres encounter's status and the operations the runtime runs at its fixed phase points.</summary>
internal interface ICeresEncounter
{
    /// <summary>How far Ceres's escape has progressed.</summary>
    CeresEscapeStatus CeresStatus { get; set; }

    /// <summary>Runs the getaway room's main step over the arena's turning <paramref name="floor"/>.</summary>
    void RunCeresRidleyGetawayRoomMain(SamusState samus, RoomFloor floor, int frameCounter);
}

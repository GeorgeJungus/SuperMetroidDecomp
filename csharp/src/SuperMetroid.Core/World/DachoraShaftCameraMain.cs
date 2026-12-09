using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.Samus.Movement;

namespace SuperMetroid.Core.World;

/// <summary>
/// The Dachora room's main (#2293): while the shaft's top screen stands open, a camera above and left of the shaft's
/// bounds moves right a few pixels each update, frozen time or not; Samus's next tracking starts from where it leaves the
/// camera. A shaft screen open with the camera aligned to its top does not move it.
/// </summary>
internal sealed partial class DachoraShaftCameraMain : IRoomMain
{
}

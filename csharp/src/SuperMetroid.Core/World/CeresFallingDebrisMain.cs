using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Areas.Ceres.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.World;

/// <summary>The Ceres pre-elevator hall's main (#2287): its falling debris once Ridley has escaped.</summary>
/// <param name="debris">The countdown to the next falling tile.</param>
internal sealed partial class CeresFallingDebrisMain(CeresFallingDebrisRoomMainState debris) : IRoomMain
{
}

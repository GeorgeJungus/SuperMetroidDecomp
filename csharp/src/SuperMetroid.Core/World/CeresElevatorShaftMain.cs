using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.World;

/// <summary>
/// The Ceres elevator shaft's main (#2287): its turn, which publishes a tilt for the following frame's presentation, and its
/// elevator, which may take Samus to the Ceres elevator only while main gameplay runs it.
/// </summary>
/// <param name="shaft">The shaft's turn and elevator.</param>
internal sealed partial class CeresElevatorShaftMain(CeresElevatorShaftRoomMainState shaft) : IRoomMain
{
    /// <summary>The shaft's turn and elevator, which the main steps and checks read.</summary>
    internal readonly CeresElevatorShaftRoomMainState shaft = shaft;
}

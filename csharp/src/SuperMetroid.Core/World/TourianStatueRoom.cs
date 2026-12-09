using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.World;

/// <summary>
/// The Tourian statue room as its statues' enemies read it (#2033, #2382): the room effect's water their particles splash
/// through, how far the entrance statue has sunk and the statues' shared animation state. Only the statue room, whose setup
/// unlocks the statues, has one; its load builds it before the room's room objects, whose grey door waits for the statue
/// to finish (#2486), and before its enemies, which take it as theirs, and its statue sequence lowers the statue.
/// </summary>
public sealed partial class TourianStatueRoom : ITourianStatueRoom, ITourianStatueProgress
{
    /// <summary>The live surface of the room effect's water, which the liquid step moves.</summary>
    private readonly RoomLiquidSurfaceLine _water;

    /// <summary>Builds the statue room over its effect's water, the statue standing raised.</summary>
    /// <param name="water">The live surface of the room effect's water, which the particles splash through.</param>
    internal TourianStatueRoom(RoomLiquidSurfaceLine water) => _water = Ensure.NotNull(water);
}

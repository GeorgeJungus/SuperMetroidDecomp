using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Areas.Maridia;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.World.RoomStates;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Escape;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Bosses.Crocomire;

namespace SuperMetroid.Core.World;

/// <summary>
/// The room scope while <see cref="RoomLoader.LoadRoom"/> builds it. The construction starts with the parts the load has
/// before its first step (the room's level, camera and bombs); each load step composes its part in the game's order, and
/// later steps read the parts already built here, never the previous room's. <c>Complete</c> takes the parts the
/// load's later steps built, so a finished scope is never missing one. The load runs within one host call, so no frame
/// observes a partial construction.
/// </summary>
internal sealed partial class RoomScopeConstruction(DoorDefinition door, SelectedRoom room, LoadedRoomAssets assets,
    RoomEntry entry, ScrollBoundaryCamera camera, SamusBombProjectileSystem bombProjectiles,
    RoomMainHandOvers handOvers) : IDoorEventLoad
{
    /// <summary>What the previous room's main handed on, each hand-over given only to the main that carries it.</summary>
    private readonly RoomMainHandOvers _handOvers = Ensure.NotNull(handOvers);

    /// <summary>The destination room and state definition.</summary>
    public SelectedRoom Room { get; } = Ensure.NotNull(room);

    /// <summary>The turning floor the room shows, or null when it shows none (#1649).</summary>
    public RoomFloor? Floor { get; set; }

    /// <summary>
    /// The view of the room as a turning floor that the door's room event shows from the room's first frame, or null for
    /// the ordinary room display (#2485).
    /// </summary>
    public TurningFloorTransform? ShownTurningFloor { get; private set; }

    /// <summary>Whether the room's setup has spawned the scrolling sky's drifting bands (#2485).</summary>
    private bool _setupSpawnedSkyBands;

    /// <summary>The Ceres haze, once the room's setup has composed it for a room whose setup spawns one (#2485).</summary>
    public CeresHazeState? CeresHaze { get; private set; }

    /// <summary>The Tourian statues' room, once the statue room's setup has composed it (#2485).</summary>
    public TourianStatueRoom? TourianStatueRoom { get; private set; }

    /// <summary>The room's main, once the definition step has composed the one its state names.</summary>
    public IRoomMain? Main { get; private set; }

    /// <summary>The Ceres elevator shaft's turn, once the elevator door's room event has started it (#2485).</summary>
    public CeresElevatorShaftRoomMainState? CeresElevatorShaft { get; private set; }

    /// <summary>Composes the Maridia elevatube's main and its ride, which the tube's doors start (#2287).</summary>
    internal void ComposeElevatubeMain()
    {
        Main = new MaridiaElevatubeMain(new MaridiaElevatubeRoomMainState(_handOvers.ElevatubeFraction));
    }

    /// <summary>Composes the Ceres elevator shaft's main over the turn its elevator door's room event started (#2287, #2485).</summary>
    /// <param name="shaft">The shaft's turn.</param>
    internal void ComposeElevatorShaftMain(CeresElevatorShaftRoomMainState shaft) => Main = new CeresElevatorShaftMain(shaft);

    /// <inheritdoc/>
    /// <remarks>
    /// The shaft's turn starts level, which is the view the door shows; the turn leaves its starting step for the
    /// following room's main.
    /// </remarks>
    public void ShowShaftLevelAndStartTurn()
    {
        var shaft = new CeresElevatorShaftRoomMainState(_handOvers.ShaftTurnToDebris);
        CeresElevatorShaft = shaft;
        ShownTurningFloor = shaft.Transform;
    }

    /// <summary>Records that the room's setup spawns the scrolling sky's drifting bands, which the sky's main then drifts (#2485).</summary>
    internal void ComposeSkyBands() => _setupSpawnedSkyBands = true;

    /// <summary>Composes the Ceres haze the room's setup spawns (#2485).</summary>
    /// <param name="tint">The haze's tint: red once Ceres Ridley is dead, blue before.</param>
    /// <param name="immediateViewport">Whether the room shows its first view at once, which shows the haze at once.</param>
    internal void ComposeCeresHaze(CeresHazeTint tint, bool immediateViewport) =>
        CeresHaze = new CeresHazeState(tint, immediateViewport);

    /// <summary>Composes the Tourian statues' room the statue room's setup builds over the room's effect (#2485).</summary>
    /// <param name="water">The live surface of the room effect's water, which the statues' particles splash through.</param>
    internal void ComposeTourianStatueRoom(RoomLiquidSurfaceLine water) => TourianStatueRoom = new TourianStatueRoom(water);

    /// <summary>Composes the Ceres pre-elevator hall's main and its debris countdown, carried from the previous room's main (#2287).</summary>
    internal void ComposeFallingDebrisMain() =>
        Main = new CeresFallingDebrisMain(new CeresFallingDebrisRoomMainState(_handOvers.ShaftTurnToDebris));

    /// <summary>Composes Ceres Ridley's arena's main, his getaway over the arena's turning <paramref name="floor"/> (#2287).</summary>
    internal void ComposeRidleyGetawayMain(RoomFloor floor) => Main = new CeresRidleyGetawayMain(floor);

    /// <summary>Composes the Crocomire room's main, the rumble while <paramref name="crocomire"/>'s death uncovers the hidden wall (#2287, #2486).</summary>
    internal void ComposeCrocomireRumbleMain(CrocomireEnemyState crocomire) => Main = new CrocomireRoomShakingMain(crocomire);

    /// <summary>Composes the Dachora room's main, which moves the camera toward its shaft while the shaft stands open (#2293).</summary>
    internal void ComposeDachoraShaftCameraMain() => Main = new DachoraShaftCameraMain();
}

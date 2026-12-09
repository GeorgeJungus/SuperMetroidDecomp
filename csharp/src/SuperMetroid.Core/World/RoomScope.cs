using SuperMetroid.Core.Enemies;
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
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.World.RoomStates;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus;

namespace SuperMetroid.Core.World;

/// <summary>
/// One loaded room's state, built by <see cref="RoomScopeConstruction"/> in the game's load order and replaced
/// whole by the next load. Nothing in it survives into another room; values a destination reads from its source room
/// travel through <c>RoomTransitionCarryOver</c> instead (#1329).
/// </summary>
internal sealed partial record RoomScope
{
    /// <summary>The selected room and state definition.</summary>
    public required SelectedRoom Room { get; init; }

    /// <summary>The room's loaded, read-only asset graph.</summary>
    public required LoadedRoomAssets Assets { get; init; }

    /// <summary>The room's foreground, block behaviours and background, shared by rendering and collision.</summary>
    public required RoomLevelData LevelData { get; init; }

    /// <summary>The room's terrain Samus meets (#2553): its level, whose reacting blocks reach its room objects.</summary>
    internal RoomTerrain SamusTerrain => new(LevelData, RoomObjects);

    /// <summary>The room's foreground scroll-boundary camera.</summary>
    public required ScrollBoundaryCamera Camera { get; init; }

    /// <summary>
    /// The frame each of the room's animations shows (#1406): its block animations, statues, corpses and bosses select their
    /// pictures here, and the display resolves the pictures they show from it.
    /// </summary>
    public required ArtworkFrameSelections ArtworkFrames { get; init; }

    /// <summary>The room's effect-overlay FX: liquid, rain, fog and the effect overlay picture.</summary>
    public required RoomFxOverlayState FxOverlay { get; init; }

    /// <summary>The room's colour effects.</summary>
    public required ColourEffectSystem ColourEffects { get; init; }

    /// <summary>The room's block animations: those its effect lists and the Wrecked Ship entrance treadmill a door's setup may start.</summary>
    public required RoomBlockAnimations BlockAnimations { internal get; init; }

    /// <summary>The room's Tourian statue animations and descent, or null for a room whose setup does not unlock the statues (#2287).</summary>
    public required TourianStatueSequence? TourianStatues { get; init; }

    /// <summary>The room's enemy population and the species owners that run it.</summary>
    public required RoomEnemySystem Enemies { get; init; }

    /// <summary>The room's room-object population and the family owners that run it.</summary>
    public required RoomObjectSystem RoomObjects { get; init; }

    /// <summary>
    /// The two objects carrying Samus into fresh Ceres, built with the Ceres start's room (#2553), so it begins once; the
    /// arrival belongs to this room and ends with the next room's load. Null for every other room.
    /// </summary>
    public CeresElevatorArrivalState? CeresElevatorArrival { get; init; }

    /// <summary>
    /// The block animations' step: gameplay, the door transition's scroll and every fade step take it. The X-Ray Scope's
    /// setup disables the block animations, freezing every animation until the scope ends.
    /// </summary>
    /// <param name="samus">Samus, whose X-Ray Scope holds the animations still.</param>
    /// <param name="session">The session's shared game state, whose defeated bosses the treadmills wait for.</param>
    internal void StepBlockAnimations(SamusState samus, SharedGameState session)
    {
        if (Ensure.NotNull(samus).Xray.AreBlockAnimationsSuspended)
            return;
        // The treadmills, the effect's and the one a Wrecked Ship entrance door starts, show a frame a pass only after
        // Phantoon is defeated.
        BlockAnimations.Step(Ensure.NotNull(session).HasDefeatedAnyOf(Room.Area, DefeatedBosses.AreaBoss), ArtworkFrames);
        TourianStatues?.StepBlockAnimations();
    }

    /// <summary>The owners of the colour effects the room shows, in the order they are laid over each other.</summary>
    private IEnumerable<IGameplayShadingSource> ShadingSources
    {
        get
        {
            yield return ColourEffects;
            yield return FxOverlay;
            foreach (IGameplayShadingSource boss in Enemies.DisplaySources.ShadingSources)
                yield return boss;
        }
    }
}

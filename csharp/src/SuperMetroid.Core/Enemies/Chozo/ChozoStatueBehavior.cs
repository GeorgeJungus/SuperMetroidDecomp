using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.Enemies.Chozo;

/// <summary>The Chozo statue species owner: its per-room state, behaviour and the interactions it registers.</summary>
internal sealed partial class ChozoStatueBehavior : IEnemySpecies, IEnemySpawnFactory<ChozoStatueSpawnSettings>
{
    /// <summary>Supplies room events, scroll grid and Samus-control service.</summary>
    private readonly EnemyRoomBinding _room;

    /// <summary>
    /// Wakes the statue <paramref name="statueState"/> describes once Samus triggers its hand: the statue's wait moves on
    /// (<see cref="ChozoStatueState.TriggerHand"/>), Samus's controls are taken and the site's room changes are made.
    /// Which touches the hand admits and the hand block's collision are the room object's.
    /// </summary>
    /// <param name="statueState">The state of the statue whose hand was triggered.</param>
    /// <returns>The room objects the trigger asks its room for, in the order it asks, which the room spawns at once.</returns>
    internal IReadOnlyList<RoomObjectSpawnRequest<ChozoStatueRoomObject>> ActivateChozoStatueHandTrigger(ChozoStatueState statueState)
    {
        statueState.TriggerHand();
        DisableChozoStatueSamusControls();
        return Ensure.Listed(HandWakings, statueState.Site)();
    }

    /// <summary>What each site's hand trigger does to its room, returning the room objects it asks for in order.</summary>
    private IReadOnlyDictionary<ChozoStatueSite, Func<IReadOnlyList<RoomObjectSpawnRequest<ChozoStatueRoomObject>>>> HandWakings => field ??=
        new Dictionary<ChozoStatueSite, Func<IReadOnlyList<RoomObjectSpawnRequest<ChozoStatueRoomObject>>>>
        {
            [ChozoStatueSite.LowerNorfair] = WakeLowerNorfairStatue,
            [ChozoStatueSite.WreckedShip] = WakeWreckedShipStatue,
        };

    /// <summary>Lower Norfair's hand trigger records the acid-lowered event before waking the actor, and plugs the hand.</summary>
    private IReadOnlyList<RoomObjectSpawnRequest<ChozoStatueRoomObject>> WakeLowerNorfairStatue()
    {
        _room.Services.Events.Set(StoryEvent.LowerNorfairChozoLoweredAcid);
        return [new(ChozoStatueRoomDefinitions.LowerNorfairHandBlock, ChozoStatueRoomObject.PlugCrumbleAtHand)];
    }

    /// <summary>
    /// The Wrecked Ship hand opens two pairs of the room's screens before handing the statue to its carry: two open, then
    /// the two below them open with the camera aligned to their top. The slope access's opening then queues its terrain
    /// change.
    /// </summary>
    private IReadOnlyList<RoomObjectSpawnRequest<ChozoStatueRoomObject>> WakeWreckedShipStatue()
    {
        foreach (Position16<RoomScreens> screen in ChozoStatueRoomDefinitions.WakingOpenScreens)
            _room.Services.RoomScroll.Write(screen, RoomScrollState.Open);
        foreach (Position16<RoomScreens> screen in ChozoStatueRoomDefinitions.WakingTopAlignedScreens)
            _room.Services.RoomScroll.Write(screen, RoomScrollState.OpenAlignedToTop);
        return [new(ChozoStatueRoomDefinitions.WreckedShipSlopeAccessBlock, ChozoStatueRoomObject.SlopeAccessOpening)];
    }

    /// <summary>Takes Samus's controls away while the statue holds her.</summary>
    private void DisableChozoStatueSamusControls() => _room.Services.SamusControls.DisableControls();
}

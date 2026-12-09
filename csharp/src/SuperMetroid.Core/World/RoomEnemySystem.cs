using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.Core.Rooms.Scrolling;
using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.Core.Enemies.MorphBallEye;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Enemies.SaveStation;
using SuperMetroid.Core.Enemies.BossBodies;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Escape;
using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Enemies.EffectActors;

namespace SuperMetroid.Core.World;

/// <summary>
/// Room-enemy loader, scheduler, shared animation, and draw queues. The game's
/// gameplay definitions are its own; installed artwork supplies pixels and colors.
/// </summary>
/// <remarks>
/// The room keeps a fixed set of enemy places in <see cref="EnemyPlaceOrder"/>, each fixed for the room. Multi-part enemies
/// hold their parts as references they find once, by role, where the population lists them (<c>EnemyCompositeListing</c>);
/// the rules that reproduce a reach by placement itself (a struck part's follow-up, the gunship pad's height taken from its neighbour's place, the
/// Baby Metroid's victim) are compatibility services that read the places in order. A compacted list would lose those.
/// </remarks>
public sealed partial class RoomEnemySystem : IEnemyDisplaySources
{
    /// <summary>
    /// The encounters of the room's bosses the room itself reads (#2194), which each attaches as its body sets up: the
    /// room's main, display and colours read them here, never through a boss's species.
    /// </summary>
    internal RoomBossEncounters BossEncounters { get; } = new();

    /// <summary>How the room's enemies look: the room's appearance, the boss body layer and the shading each draw shows.</summary>
    internal EnemyPresentation Presentation { get; }

    /// <summary>The room camera's distance mode, which the bosses request (#1874).</summary>
    internal RoomCameraDistance CameraDistance { get; } = new();

    /// <summary>The room camera's floor, which a boss's live fight holds (#2243).</summary>
    internal RoomCameraFloor CameraFloor { get; } = new();

    /// <summary>The room's earthquake, which every enemy, room object and effect that shakes the room starts or sustains.</summary>
    internal RoomEarthquake Earthquake { get; }

    /// <summary>
    /// The room's species as their composition built them (#2571): the contracts the phases iterate and the capabilities
    /// through which the rest of the game reaches the enemies.
    /// </summary>
    internal RoomEnemySpecies SpeciesComposition { get; }

    /// <summary>The Ceres encounter's status and runtime operations.</summary>
    internal ICeresEncounter Ceres => SpeciesComposition.Ceres;

    /// <summary>The state and hooks the room main behaviours and scrolling use.</summary>
    internal IEnemyRoomMainHooks RoomMainHooks => field ??= new EnemyRoomMainHooks(BossEncounters, CameraDistance, CameraFloor);

    /// <summary>The operations the room loader runs.</summary>
    internal IEnemyLoaderHooks LoaderHooks => SpeciesComposition.LoaderHooks;

    /// <summary>The ceiling tiles that fall in Ceres station during its escape.</summary>
    internal CeresFallingTiles CeresFallingTiles => SpeciesComposition.CeresFallingTiles;

    /// <summary>The live enemy state the display latch and drawing read.</summary>
    internal IEnemyDisplaySources DisplaySources => this;

    /// <inheritdoc/>
    IEnumerable<IDisplayLatch> IEnemyDisplaySources.DisplayLatches => SpeciesComposition.DisplayLatches;

    /// <inheritdoc />
    IEnumerable<IGameplayShadingSource> IEnemyDisplaySources.ShadingSources
    {
        get
        {
            foreach (IGameplayShadingSource species in SpeciesComposition.Shadings)
                yield return species;
            if (BossEncounters.MotherBrain is { } motherBrain)
                yield return motherBrain.Colours;
            foreach (IGameplayShadingSource boss in Presentation.BossShadings.InOrder)
                yield return boss;
        }
    }
}

using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Animation;

namespace SuperMetroid.Core.Bosses.Crocomire;

/// <summary>Crocomire's body state.</summary>
/// <remarks>
/// Every death stage starts its own values: the bridge collapse and each melt pass start the sink from rest, the sink starts
/// the pause's wait, the rumble its first step and the skeleton its speed. Only a hop's sink carries on from the stage before
/// it, continuing the rise's speed and acceleration. A rise starts from no acceleration (#1476).
/// </remarks>
public sealed partial class CrocomireEnemyState : SuperMetroid.Core.Enemies.BossBodies.IBossBodyShowing
{
    /// <summary>
    /// The state of his death (#2177): the bridge's collapse, his melting in the acid and his skeleton's return, which his
    /// body's death sequence runs and the room's main update and his body layer read.
    /// </summary>
    public CrocomireDeathState Death { get; } = new();

    /// <summary>Crocomire's body, owning the fight and death state and room-pixel coordinates; his body layer follows this actor.</summary>
    public RoomEnemyPlace Body { get; }

    /// <summary>
    /// Where he stands in his course (<see cref="CrocomireDeathStageDefinitions.Stages"/>, #2540): the fight, from his setup
    /// until the bridge gives way under him, then each stage of his death in turn to his inert corpse.
    /// </summary>
    internal ListStep<CrocomireDeathStage> DeathStage { get; set; } = ListStep<CrocomireDeathStage>.FirstOf(CrocomireDeathStageDefinitions.Stages);
}

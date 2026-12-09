using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.MorphBallEye;
using SuperMetroid.Core.Enemies.BossBodies;

namespace SuperMetroid.Core.World;

/// <summary>
/// What the room's enemies contribute to the display, by what each contribution is (#2571): the displayed states the
/// frame-boundary latch latches, the display effects that step with the room's effects, the boss body, the overlays, the
/// flown turning floor, the distortion, beam and clip the frame shows, and the owners of colour effects. Reads are live;
/// the latch that captures them stays latched. No member names a species.
/// </summary>
internal interface IEnemyDisplaySources
{
    /// <summary>The enemies' displayed states, which the accepted frame's boundary latches with the rest of the frame.</summary>
    IEnumerable<IDisplayLatch> DisplayLatches { get; }

    /// <summary>The loaded bosses' owners of colour effects gameplay's pictures show, in the order they are laid over each other (#1512).</summary>
    IEnumerable<IGameplayShadingSource> ShadingSources { get; }
}

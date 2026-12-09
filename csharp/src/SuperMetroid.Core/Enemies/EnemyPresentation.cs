using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.BossBodies;
using SuperMetroid.Core.Enemies.Corpses;

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// Enemy presentation state: the room's appearance, the boss body layer, the shared fade step count
/// (<c>SharedFadeStepCount</c>), and drawing from the installed pre-coloured sheets under each draw's shading
/// (#1512).
/// </summary>
internal sealed partial class EnemyPresentation
{
    /// <summary>The colour effects the room's bosses show on gameplay's pictures, attached as each sets up (#2194).</summary>
    internal BossShadings BossShadings { get; } = new();
}

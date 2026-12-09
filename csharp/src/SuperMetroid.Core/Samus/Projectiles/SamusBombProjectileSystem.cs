using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>
/// Samus's bombs, which projectile logic, animations, block reactions and Samus/projectile overlap handling share.
/// </summary>
/// <remarks>
/// Place order: Samus has <c>PlaceCount</c> bomb places. A placed bomb takes the lowest free place, a bomb spread
/// fills every place from the first, and the bomb update and drawing run in update order, from the last place down. The
/// bomb-jump scan alone runs from the first place up, so the last overlapping bomb in place order decides Samus's launch.
/// </remarks>
public sealed partial class SamusBombProjectileSystem
{
}

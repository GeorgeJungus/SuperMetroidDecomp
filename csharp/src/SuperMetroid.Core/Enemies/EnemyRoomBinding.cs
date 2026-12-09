using SuperMetroid.Core.Progression;
using SuperMetroid.Core.World;

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// The loaded room's bindings that <see cref="RoomEnemySystem"/> shares with the owners it composes: the room's
/// area, its enemy definition source and the game-state services its AI calls (including the enemy random source).
/// </summary>
internal sealed partial class EnemyRoomBinding
{
    /// <summary>
    /// The game-state services the room's AI calls, which the room's enemy system was built with. A host without
    /// a service supplies one that fails at the exact dependency.
    /// </summary>
    internal IRoomEnemyServices Services { get; }
}

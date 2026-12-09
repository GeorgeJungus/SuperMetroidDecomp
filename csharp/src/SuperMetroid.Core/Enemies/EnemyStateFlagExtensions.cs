namespace SuperMetroid.Core.Enemies;

/// <summary>
/// The set, clear and test operations behaviours apply to an enemy's <see cref="EnemyContact"/>,
/// <see cref="EnemyProcessing"/> and <see cref="EnemyPresence"/>.
/// </summary>
public static partial class EnemyStateFlagExtensions
{
    /// <summary>This contact with <paramref name="flags"/> set.</summary>
    public static EnemyContact With(this EnemyContact contact, EnemyContact flags) => contact | flags;

    /// <summary>This processing with <paramref name="flags"/> cleared.</summary>
    public static EnemyProcessing Without(this EnemyProcessing processing, EnemyProcessing flags) => processing & ~flags;

    /// <summary>Whether any of <paramref name="flags"/> is set.</summary>
    public static bool HasAny(this EnemyPresence presence, EnemyPresence flags) => (presence & flags) != EnemyPresence.None;

    /// <summary>This presence with <paramref name="flags"/> set.</summary>
    public static EnemyPresence With(this EnemyPresence presence, EnemyPresence flags) => presence | flags;
}

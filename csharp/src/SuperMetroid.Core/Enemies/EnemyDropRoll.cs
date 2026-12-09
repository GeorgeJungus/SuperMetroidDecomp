namespace SuperMetroid.Core.Enemies;

/// <summary>
/// What a defeated enemy's drop roll gives (#2558): a pickup of one of the five kinds, or nothing. Each is an outcome
/// the enemy's drop chances weigh (<see cref="EnemyDropChances"/>); nothing dropping leaves the death to end without a
/// pickup.
/// </summary>
internal abstract partial record EnemyDropRoll
{
    /// <summary>Nothing drops.</summary>
    internal sealed partial record NothingDrops : EnemyDropRoll;

    /// <summary>A pickup drops.</summary>
    /// <param name="Kind">The pickup that drops.</param>
    internal sealed partial record PickupDrops(EnemyPickupKind Kind) : EnemyDropRoll;
}

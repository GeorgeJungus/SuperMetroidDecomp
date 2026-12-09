namespace SuperMetroid.Core.Enemies;

/// <summary>The enemy operations the room loader runs at its fixed points.</summary>
internal interface IEnemyLoaderHooks
{
    /// <summary>Holds the pre-Phantoon room's setup's projectile place.</summary>
    void HoldPrePhantoonRoomProjectilePlace();
}

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// A species whose enemies are built the same way wherever they are set up (#2554): placed by their room's population
/// load, rebuilt by a respawn or spawned on another enemy's behalf. Its setup reads nothing of the load's surroundings.
/// </summary>
/// <typeparam name="TSettings">The settings its placements in the room give it.</typeparam>
internal interface IEnemySpawnFactory<in TSettings> : IEnemyEntityFactory where TSettings : EnemySpawnSettings
{
}

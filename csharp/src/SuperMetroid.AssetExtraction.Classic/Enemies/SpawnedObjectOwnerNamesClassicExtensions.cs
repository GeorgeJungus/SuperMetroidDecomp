using SuperMetroid.Core;
using SuperMetroid.Core.Enemies;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The members of <see cref="SpawnedObjectOwnerNames"/> only the classic game's installation uses.</summary>
internal static partial class SpawnedObjectOwnerNamesClassicExtensions
{
    extension(SpawnedObjectOwnerNames)
    {
        /// <summary>The owner manifest name <paramref name="name"/> names.</summary>
        /// <exception cref="InvalidDataException">The name names no owner.</exception>
        internal static SpawnedObjectOwner Parse(string name) => name switch
        {
            SpawnedObjectOwnerNames.SharedName => SpawnedObjectOwner.Shared,
            SpawnedObjectOwnerNames.TankGlassName => SpawnedObjectOwner.MotherBrainTankGlass,
            _ => EnemyDefinitionIdKeys.Installed.TryParse(name, out EnemyDefinitionId spawner)
                ? SpawnedObjectOwner.Of(spawner)
                : throw new InvalidDataException($"Enemy sheet manifest names unknown spawned-object owner {name}."),
        };
    }
}

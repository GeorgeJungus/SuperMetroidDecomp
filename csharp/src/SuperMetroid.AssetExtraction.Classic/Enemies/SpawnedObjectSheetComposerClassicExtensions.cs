using SuperMetroid.Core.Enemies.Drawing;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The members of <see cref="SpawnedObjectSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class SpawnedObjectSheetComposerClassicExtensions
{
    extension(SpawnedObjectSheetComposer)
    {
        /// <summary>
        /// The frames the spawned-object sheet of <paramref name="owner"/> holding the objects of <paramref name="spawners"/> and,
        /// on the shared sheet, the room-graphics spawns of <paramref name="sharedSpawners"/> and the objects of the
        /// <paramref name="common"/> spawners holds.
        /// </summary>
        internal static IEnumerable<string> FrameNames(SpawnedObjectOwner owner, IEnumerable<EnemyDefinitionId> spawners,
            IEnumerable<EnemyDefinitionId> sharedSpawners, IReadOnlyList<CommonSpawnedObjects> common)
        {
            SpawnedObjects spawned = SpawnedObjectSheetComposer.Spawned(new SpawnedObjectSheetPlan(owner, 0, 0, 0, [.. spawners], [.. sharedSpawners], common, []));
            return spawned.Projectiles.Select(EnemySheetDefinitions.ProjectileFrameName)
                .Concat(SpawnedObjectSheetComposer.EffectActorFrames(spawned.EffectActors).Select(EnemySheetDefinitions.EffectActorFrameName))
                .Concat(SpawnedObjectSheetComposer.EncounterFrames(spawners, owner == SpawnedObjectOwner.Shared).Select(EnemySheetDefinitions.EncounterFrameName))
                .Concat(SpawnedObjectSheetComposer.InListedOrder(common.SelectMany(spawner => spawner.ArrivalPoses), SpawnedObjectSheetComposer.ArrivalPoseOrder).Select(CeresElevatorArrivalPictures.SheetName));
        }
    }
}

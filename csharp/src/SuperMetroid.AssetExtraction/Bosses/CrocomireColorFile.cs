using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Crocomire.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Crocomire;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Reads and writes the installed Crocomire colour document.</summary>
public static partial class CrocomireColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static CrocomireColorCatalog Compile(CrocomireColorDocument document)
    {
        if (document.Version != CrocomireColorFormat.Version)
            throw new InvalidDataException("Crocomire colors require the supported version.");
        return new(new()
        {
            [CrocomireColorCatalog.Band.FightBody] =
                Compile(document.FightBody, CrocomireColorDefinitions.FightBodyCount, "fight body"),
            [CrocomireColorCatalog.Band.InitialWall] =
                Compile(document.InitialWall, CrocomireColorDefinitions.InitialWallCount, "initial wall"),
            [CrocomireColorCatalog.Band.InitialProjectile] =
                Compile(document.InitialProjectile, CrocomireColorDefinitions.InitialProjectileCount, "initial projectile"),
            [CrocomireColorCatalog.Band.SkeletonArm] =
                Compile(document.SkeletonArm, CrocomireColorDefinitions.SkeletonArmCount, "skeleton arm"),
            [CrocomireColorCatalog.Band.WallSpikes] =
                Compile(document.WallSpikes, CrocomireColorDefinitions.WallSpikesCount, "wall spikes"),
        });
    }

    /// <summary>Validates a band's length and RGB5 range before packing its color words.</summary>
    private static RgbColor[] Compile(PaletteRgb5[]? source, int count, string name) =>
        Rgb5Rows.Compile(source, count, $"Crocomire {name}");
}

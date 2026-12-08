using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// Extracts what enemies read past their authored data, decoded from the player's cartridge into each read's domain
/// result (#1500), and loads it as the enemy overread services.
/// </summary>
public static partial class EnemyOverreadFiles
{

    /// <summary>Builds every service, requiring an answer for every situation each one covers.</summary>
    /// <exception cref="InvalidDataException">The document is incomplete or out of range.</exception>
    internal static EnemyOverreadServices Build(EnemyOverreadDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != EnemyOverreadFormat.Version)
            throw new InvalidDataException("Enemy overread file has an unsupported version.");
        IReadOnlyList<bool> apexGrowth = document.MagdolliteApexGrowthByPlace;
        if (apexGrowth.Count != EnemyPlaceOrder.Capacity)
            throw new InvalidDataException(
                $"Enemy overread file holds Magdollite apex growth for {apexGrowth.Count} places, not {EnemyPlaceOrder.Capacity}.");
        EnemyOverreadDocument.Drift drift = document.FallingSparkUnauthoredLaunch;
        return new EnemyOverreadServices(
            new MagdolliteApexGrowth([.. apexGrowth]),
            new FallingSparkUnauthoredLaunch(SignedSixteenSixteen.FromPixels(drift.Pixels)));
    }
}

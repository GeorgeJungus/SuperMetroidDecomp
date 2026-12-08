using static SuperMetroid.Verification.Enemies.EnemyEffectsFixtureVerification;
using static SuperMetroid.Verification.Harness.SuiteTimingVerification;
using SuperMetroid.AssetExtraction.Enemies;
namespace SuperMetroid.Verification.Enemies;

using SuperMetroid.Verification.Harness;

/// <summary>Checks missing boss-effect art failures.</summary>
internal static class EnemyEffectResourcesVerification
{
    /// <summary>Confirms missing melt art fails the installation.</summary>
    internal static void VerifyEnemyEffectResources()
    {
        // Mother Brain's corpse art is staged and rotted by the extraction (#1392), which fails on missing art; the
        // runtime reads none. Crocomire's melt images are composed into his body sheet at installation (#1466) from melt art
        // every boss artwork holds; an installation whose melt sheet holds no characters fails as it loads the art, before
        // any sheet is composed. Gameplay reads only his installed body sheet.
        var noMeltArt = new SuperMetroid.AssetExtraction.Rooms.Artwork.RoomCharacterAtlas([]);
        AssertThrows<InvalidDataException>(() => CrocomireMeltingArtwork.Compile(noMeltArt, noMeltArt, MeltEffectTilemap(), MeltEffectTilemap()),
            "missing melt art fails the installation");
        Console.WriteLine("  Enemy effect resources: missing melt art fails the installation.");
    }

    /// <summary>Runs missing enemy-effect resource checks.</summary>
    [VerificationCommand("--enemy-effect-resources")]
    internal static int EnemyEffectResourcesCommand()
    {
        Suite(nameof(VerifyEnemyEffectResources), () => VerifyEnemyEffectResources());
        return 0;
    }
}

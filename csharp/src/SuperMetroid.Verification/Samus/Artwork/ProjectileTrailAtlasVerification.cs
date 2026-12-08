using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.TestSupport.RepositoryInstallation.Verification;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Samus;
namespace SuperMetroid.Verification.Samus.Artwork;

/// <summary>Checks the installed projectile trail pixels hold the standard sheet's trail characters.</summary>
internal static class ProjectileTrailAtlasVerification
{
    /// <summary>Confirms stock atlas parity and rejection of a wrongly sized trail atlas.</summary>
    internal static void VerifyProjectileTrailAtlas(ISnesAddressSpace bus)
    {
        var atlas = ProjectileTrailAtlasExtractor.Decode(bus);
        // The bound projectile page places the trail characters where the standard upload holds them.
        SpriteArtwork standard = ObjCharacterPage.Create(new SpriteArtworkId(SpriteArtworkKind.StandardObjects),
            InstalledFixtures.StandardObjects.Characters.Span);
        int iceWaveByte = ProjectileObjectPageDefinitions.IceWaveTrailFirstCharacter * SpriteArtwork.CharacterByteCount;
        int missileByte = ProjectileObjectPageDefinitions.MissileTrailFirstCharacter * SpriteArtwork.CharacterByteCount;
        AssertTrue(standard.Characters.Slice(iceWaveByte, atlas.IceAndWave.Length).SequenceEqual(atlas.IceAndWave.Span) &&
            standard.Characters.Slice(missileByte, atlas.Missile.Length).SequenceEqual(atlas.Missile.Span),
            "Stock trail atlas reproduces the standard sheet's trail characters");
        AssertThrows<InvalidDataException>(() => ProjectileTrailAtlas.Of(new byte[12]), "A trail atlas of the wrong size is rejected");
        Console.WriteLine("Trail characters: native trail characters reproduced; a wrongly sized atlas rejected.");
    }
}

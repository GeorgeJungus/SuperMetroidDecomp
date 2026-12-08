using SuperMetroid.TestSupport.RepositoryInstallation.Verification;
using SuperMetroid.AssetExtraction.Artwork;
using System.Text.Json;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Hardware;
using static SuperMetroid.Verification.Enemies.EnemyAnimationIsolationFixtureVerification;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Bosses.Crocomire.Artwork;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Enemies;
using SuperMetroid.Core.Fx;
namespace SuperMetroid.Verification.Enemies;

using SuperMetroid.Verification.Harness;
using SuperMetroid.Core.World;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

/// <summary>Constructs cartridge-free enemy-effect artwork and Crocomire state fixtures.</summary>
internal static class EnemyEffectsFixtureVerification
{
    /// <summary>Known melt phases, pure RAM and authored documents; no cartridge capability.</summary>
    internal sealed class CrocomireEffectFixture
    {
        /// <summary>Destination graphics memory checked after melt operations.</summary>
        internal SnesVram Vram { get; } = new();
        /// <summary>Enemy owner hosting the Crocomire body, tongue, and behavior.</summary>
        /// <remarks>His room's acid, whose surface his acid smoke rises from, is the system's room effect.</remarks>
        internal RoomEnemySystem Enemies { get; } = EnemySystemFixtures.New(EnemySessionFixtures.WithInstalledServices(), RoomEnemyCompatibilityFixtures.ForNewRoom(), definitions: CompiledRoomEnemyDefinitions.Instance,
            services: new VerificationRoomEnemyServices(null),
            roomFx: RoomFxOverlayState.ForDefinition(RoomFxDefinitions.AllRecords.First(record => record.Type == RoomFxType.Acid)
                with { LiquidStartLevel = 224, LiquidTargetLevel = null, LiquidLevelSpeed = default }, randomNumber: 0));
        /// <summary>Crocomire body state bound to the first two enemy places.</summary>
        internal CrocomireEnemyState Actor { get; }
        /// <summary>Seeded melt phase with recognizable graphics and the body canvases Crocomire's initialization attaches.</summary>
        internal CrocomireDeathState Effect { get; }

        /// <summary>The dissolve step band <paramref name="band"/> of the melt last showed (#1652); a pass starts every band at none.</summary>
        internal int MeltBandStep(int band) => Effect.MeltBandSteps[band];

        /// <summary>Seeds a reproducible Crocomire melt state with optional validated artwork.</summary>
        internal CrocomireEffectFixture(CrocomireMeltingArtwork? art = null)
        {
            if (art is not null)
                Enemies.BossArtwork = SuperMetroid.TestSupport.RepositoryInstallation.Verification.InstalledFixtures.BossArtwork with { CrocomireMelting = art };
            Enemies.Presentation.BindBackgrounds(BgArtworkFixtures.For(Vram));
            Enemies.VerificationServices().ReadRandom = () => 0x1234;
            // He is placed as his room's population places him; his setup builds his encounter and attaches the cleared
            // body canvases the melting body is drawn on (#1466).
            Actor = Bosses.Crocomire.CrocomirePlacement.PlaceCrocomire(Enemies, new(400, 144));
            Actor.Tongue.Position = Actor.Tongue.Position.WithWholeY(160);
            Effect = Actor.Death;
            Effect.AcidSmokeWait.LastFor(1);
            Effect.MeltDistortion = CrocomireMeltDistortion.Level(19);
        }

        /// <summary>
        /// Loads one melting tilemap through the death-sequence phase that owns it. Any other source exercises the
        /// production tilemap resolution, which rejects it before a phase advances or an actor changes.
        /// </summary>
        internal void InitializeMap(CrocomireMeltingIllustration illustration)
        {
            if (illustration is CrocomireMeltingIllustration.Flesh or CrocomireMeltingIllustration.BareSkull)
                Enemies.CrocomireBehavior.Melting.ShowCrocomireMeltImage(Actor, illustration);
            else
                _ = Enemies.CrocomireBehavior.Melting.RequireCrocomireMeltingImage(illustration);
        }

        /// <summary>Runs one Crocomire melting step, selected from the fixture's Crocomire behavior, on its actor.</summary>
        internal void Call(Func<CrocomireBehavior, Action<CrocomireEnemyState>> select) => select(Enemies.CrocomireBehavior)(Actor);

        /// <summary>Advances the production melting behavior for the bound Crocomire actor.</summary>
        internal void Dissolve() => Enemies.CrocomireBehavior.Melting.RunCrocomireMelting(Actor);
    }

    /// <summary>Compares actor, effect, slots, RAM, audio, and PLM requests after a melt operation.</summary>
    internal static void AssertCrocomireEffectMechanics(CrocomireEffectFixture expected,
        CrocomireEffectFixture actual, string context)
    {
        AssertAnimationValues(expected.Actor, actual.Actor, context);
        AssertAnimationValues(expected.Effect, actual.Effect, context);
        AssertAnimationValues(expected.Enemies, actual.Enemies, context);
        for (int slot = 0; slot < expected.Enemies.Places.InUpdateOrder.Count; slot++)
            AssertAnimationValues(expected.Enemies.Places.InUpdateOrder[slot], actual.Enemies.Places.InUpdateOrder[slot], context);
        AssertEqual(expected.Enemies.RoomEffectActors.Count, actual.Enemies.RoomEffectActors.Count, context + " live sprite objects");
        for (int spawned = 0; spawned < expected.Enemies.RoomEffectActors.Count; spawned++)
            AssertAnimationValues(expected.Enemies.RoomEffectActors[spawned], actual.Enemies.RoomEffectActors[spawned], context);
        for (int band = 0; band < CrocomireMeltingDefinitions.MeltImageBandCount; band++)
            AssertEqual(expected.MeltBandStep(band), actual.MeltBandStep(band), context + " band " + band + " step");
        AssertEqual(expected.Effect.MeltDistortion, actual.Effect.MeltDistortion, context + " melt stretch");
        AssertTrue(expected.Enemies.Audio.SoundRequests.SequenceEqual(actual.Enemies.Audio.SoundRequests), context + " audio");
        AssertTrue(expected.Enemies.Audio.MusicRequests.SequenceEqual(actual.Enemies.Audio.MusicRequests), context + " music");
        AssertTrue(expected.Enemies.LastEnemyFrame.All<CrocomireArenaChange>().SequenceEqual(actual.Enemies.LastEnemyFrame.All<CrocomireArenaChange>()), context + " room changes");
        AssertTrue(expected.Enemies.LastEnemyFrame.Events.SequenceEqual(actual.Enemies.LastEnemyFrame.Events), context + " enemy pass events");
    }

    /// <summary>Patterned planar characters: the first <paramref name="usedBytes"/> bytes of the sheet hold the pattern.</summary>
    internal static RoomCharacterAtlas EffectCharacters(int byteCount, int usedBytes, byte pattern)
    {
        var bytes = new byte[byteCount];
        bytes.AsSpan(0, usedBytes).Fill(pattern);
        return new RoomCharacterAtlas(bytes);
    }

    /// <summary>A patterned full-size Mother Brain corpse sheet.</summary>
    internal static RoomCharacterAtlas CorpseEffectArtwork(byte pattern) =>
        EffectCharacters(MotherBrainCorpseSheet.ByteCount, MotherBrainCorpseSheet.ByteCount, pattern);

    /// <summary>A valid Crocomire tilemap document with seed-dependent cell attributes.</summary>
    internal static CrocomireMeltingTilemapDocument MeltEffectTilemap(int seed = 0) => new()
    {
        Version = CrocomireMeltingArtworkFormat.TilemapVersion,
        Width = CrocomireMeltingArtworkFormat.TilemapWidth,
        Height = CrocomireMeltingArtworkFormat.TilemapHeight,
        Cells = Enumerable.Range(0, CrocomireMeltingArtworkFormat.TilemapCellCount).Select(index =>
            new CrocomireMeltingTilemapCell
            {
                TileIndex = (index + seed) % 512, Palette = seed % 8,
                Priority = seed != 0, FlipX = seed != 0, FlipY = seed != 0,
            }).ToArray(),
    };

    /// <summary>Compiles both patterned Crocomire passes and tilemap documents through the production compiler.</summary>
    internal static CrocomireMeltingArtwork MeltEffectArtwork(byte pattern = 0x55, int seed = 0) =>
        CrocomireMeltingArtwork.Compile(
            EffectCharacters(CrocomireMeltingArtworkFormat.FleshByteCount,
                CrocomireMeltingArtwork.UsedByteCount(CrocomireMeltingIllustration.Flesh), pattern),
            EffectCharacters(CrocomireMeltingArtworkFormat.BareSkullByteCount,
                CrocomireMeltingArtwork.UsedByteCount(CrocomireMeltingIllustration.BareSkull), pattern),
            MeltEffectTilemap(seed), MeltEffectTilemap(seed));
}

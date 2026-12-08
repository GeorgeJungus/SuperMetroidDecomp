using SuperMetroid.Core.Enemies.Magdollite;
using SuperMetroid.AssetExtraction.Bosses.Kraid.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Draygon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Crocomire.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Botwoon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Phantoon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Bosses.SporeSpawn.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Crocomire;
using SuperMetroid.AssetExtraction.Bosses.Torizo;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Artwork;
using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.World.Artwork;
using SuperMetroid.AssetExtraction.Enemies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Animals;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.WorkRobots;
using SuperMetroid.Core.Bosses.Kraid.Artwork;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.AssetExtraction;
using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Areas.Tourian.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Draygon;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Kraid;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.Core.Bosses.Kraid;
using SuperMetroid.Core.Bosses.MotherBrain;

namespace SuperMetroid.Verification.Enemies;

/// <summary>Builds small authored installed-enemy artwork for the checks that need every presentation domain present.</summary>
internal static class EnemyContentIdentityFixtureVerification
{
    /// <summary>Small authored presentation documents compiled by the production compilers.</summary>
    internal sealed class EnemyIdentityFixture
    {
        /// <summary>
        /// Planar characters whose first pixel holds <paramref name="seed"/>, so atlases of one size still differ.
        /// </summary>
        private static RoomCharacterAtlas Characters(int bytes, int seed = 0)
        {
            if ((uint)seed > 15) throw new ArgumentOutOfRangeException(nameof(seed), seed, "A 4bpp pixel holds 0..15.");
            var planar = new byte[bytes];
            // A 4bpp character's first row is planes 0 and 1 at bytes 0 and 1, planes 2 and 3 at bytes 16 and 17; the
            // first pixel is the top bit of each.
            for (int plane = 0; plane < 4; plane++)
                if ((seed >> plane & 1) != 0)
                    planar[plane / 2 * 16 + plane % 2] |= 0x80;
            return new RoomCharacterAtlas(planar);
        }

        /// <summary>Blank tilemap cells.</summary>
        private static RoomBackgroundTilemapCell[] Cells(int count) =>
            [.. Enumerable.Range(0, count).Select(_ => new RoomBackgroundTilemapCell
                { TileColumn = 0, TileRow = 0, Palette = 0, Priority = false, FlipX = false, FlipY = false })];

        /// <summary>The requested number of production background pages of blank cells.</summary>
        private static RoomBackgroundTilemapAtlas Map(int bytes) => RoomBackgroundTilemapAtlas.Compile(
            new RoomBackgroundTilemapDocument
            {
                Version = RoomBackgroundTilemapFormat.Version,
                Pages = [.. Enumerable.Range(0, bytes / RoomBackgroundTilemapFormat.BytesPerPage).Select(_ =>
                    new RoomBackgroundTilemapPage { Cells = Cells(RoomBackgroundTilemapFormat.CellsPerPage) })],
            }, bytes);

        /// <summary>A word sequence counting up from zero.</summary>
        private static ushort[] Words(int count) => [.. Enumerable.Range(0, count).Select(index => (ushort)index)];

        /// <summary>Five-bit palette colors whose red channel counts up from <paramref name="seed"/>.</summary>
        private static PaletteRgb5[] Colors(int count, int seed = 0) =>
            [.. Enumerable.Range(0, count).Select(index => new PaletteRgb5 { Red = (seed + index) % 32, Green = 0, Blue = 0 })];

        /// <summary>Palette rows, each seeded by its place.</summary>
        private static PaletteRgb5[][] ColorRows(int count, int colors) =>
            [.. Enumerable.Range(0, count).Select(row => Colors(colors, row))];

        /// <summary>Palette rows by key, each seeded by its place.</summary>
        private static Dictionary<string, PaletteRgb5[]> KeyedRows(IEnumerable<string> keys, int colors) =>
            keys.Select((key, row) => KeyValuePair.Create(key, Colors(colors, row))).ToDictionary();

        /// <summary>Assembles every installed enemy presentation domain.</summary>
        public ImportEnemyArtwork Build(EnemySpritemapCatalog? spritemaps = null,
            EnemyExtendedFrameCatalog? extendedFrames = null,
            EnemyProjectileSpritemapCatalog? projectileSpritemaps = null,
            MotherBrainBodyBg2FrameCatalog? motherBrainBodyBg2Frames = null)
        {
            var sheets = new Dictionary<EnemyDefinitionId, RoomCharacterAtlas>
            {
                [(EnemyDefinitionId)1] = Characters(RoomCharacterAtlasFormat.BytesPerTile),
                [(EnemyDefinitionId)2] = Characters(RoomCharacterAtlasFormat.BytesPerTile, 1),
            };
            var palettes = new Dictionary<EnemyDefinitionId, EnemyPaletteSheet>
            {
                [(EnemyDefinitionId)1] = EnemyPaletteSheetFile.Compile(new EnemyPaletteSheetDocument
                    { Version = 1, Colors = Colors(EnemyPaletteSheetFile.ColorCount) }),
                [(EnemyDefinitionId)2] = EnemyPaletteSheetFile.Compile(new EnemyPaletteSheetDocument
                    { Version = 1, Colors = Colors(EnemyPaletteSheetFile.ColorCount) }),
            };
            KraidHeadTilemapAtlas Head() => KraidHeadTilemapAtlas.Compile(new KraidHeadTilemapDocument
            {
                Version = KraidHeadTilemapFormat.Version, Width = KraidHeadTilemapFormat.Width,
                Height = KraidHeadTilemapFormat.Height, Cells = Cells(KraidWorkingMapDefinitions.HeadImageCells),
            });
            var heads = new Dictionary<KraidHeadFrame, KraidHeadTilemapAtlas>
            {
                [KraidHeadFrame.Closed] = Head(),
                [KraidHeadFrame.Opening] = Head(),
            };
            var gunship = new GunshipLiftoffArtworkCatalog(GunshipLiftoffTransferDefinitions.Frames.Select((definition, index) =>
                KeyValuePair.Create(definition.Asset, Characters(GunshipLiftoffCharacterDefinitions.ByteCount, index))).ToDictionary());
            var door = CeresDoorVisualFiles.Compile(Characters(CeresDoorVisualFormat.CharacterBytes), new CeresDoorVisualDocument
            {
                Version = 1, Normal = Colors(CeresDoorVisualDefinitions.SetupColorCount),
                Escape = Colors(CeresDoorVisualDefinitions.SetupColorCount),
                Animation = ColorRows(CeresDoorVisualDefinitions.AnimationStepCount, CeresDoorVisualDefinitions.AnimationColorCount),
            });
            var special = new MotherBrainSpecialSpriteArtworkCatalog(MotherBrainSpecialSpriteSheetDefinitions.All.ToDictionary(
                definition => definition.Sheet, definition => Characters(definition.ByteCount)));
            var torizo = new TorizoSwapArtwork(TorizoSwapArtworkDefinitions.All.ToDictionary(definition => definition.Page, definition =>
                Characters(definition.ByteCount)));
            var ceresTiles = new CeresEscapeTileArtwork(CeresEscapeTileArtworkDefinitions.All.ToDictionary(definition => definition, definition =>
                Characters(definition.ByteCount)));
            var overlay = CeresEscapeOverlays.Compile(new CeresEscapeOverlayTilemapDocument
            {
                Version = CeresWarningGlyphDefinitions.Version,
                Pages = CeresEscapeOverlayPages.All.ToDictionary(page => page.Name, page => BackgroundTileWordBytes.Tiles(Words(page.WordCount))),
            });
            var auxiliary = EnemyAuxiliaryColorFiles.Compile(new EnemyAuxiliaryColorDocument
            {
                Version = EnemyAuxiliaryColorFormat.Version,
                Palettes = EnemyAuxiliaryColorDefinitions.All.ToDictionary(definition => definition.Id,
                    definition => ColorRows(definition.FrameCount, definition.ColorCount)),
            });

            var enemies = EnemyTileSourceArtwork.FromArtworkForVerification(new EnemyTileArtworkParts
            {
                Sheets = sheets, Palettes = palettes, Spritemaps = spritemaps ?? Oam(), ExtendedFrames = extendedFrames ?? Extended(),
                GunshipLiftoff = gunship, ProjectileSpritemaps = projectileSpritemaps ?? Projectiles(),
                MagdollitePaletteCycle = MagdollitePaletteCycleFile.Compile(new MagdollitePaletteCycleDocument
                {
                    Version = MagdollitePaletteCycleFormat.Version,
                    Frames = ColorRows(MagdolliteGlowAnimations.Cycle.Count, MagdollitePaletteCycle.AnimatedColorCount),
                }),
                WorkRobotPaletteCycle = WorkRobotPaletteCycleFile.Compile(new WorkRobotPaletteCycleDocument
                {
                    Version = WorkRobotPaletteCycleFormat.Version,
                    Frames = ColorRows(WorkRobotGlowAnimations.Cycle.Count, WorkRobotPaletteDefinitions.ColorCount),
                }),
                ChozoAndTubeColors = ChozoAndTubeColorFile.Compile(new ChozoAndTubeColorDocument
                {
                    Version = ChozoAndTubeColorFormat.Version,
                    TubeCracks = Colors(ChozoAndTubeColorDefinitions.ColorCount),
                    WreckedShip = Colors(ChozoAndTubeColorDefinitions.ColorCount),
                    LowerNorfair = Colors(ChozoAndTubeColorDefinitions.ColorCount),
                }),
                DachoraColors = DachoraColorFile.Compile(new DachoraColorDocument
                {
                    Version = DachoraColorFormat.Version,
                    Normal = Colors(DachoraColorFormat.ColorsPerFrame),
                    Speed = ColorRows(DachoraColorDefinitions.AnimatedFrameCount, DachoraColorFormat.ColorsPerFrame),
                    Shine = ColorRows(DachoraColorDefinitions.AnimatedFrameCount, DachoraColorFormat.ColorsPerFrame),
                }),
                AuxiliaryColors = auxiliary,
            });

            var bosses = new BossSourceArtwork
            {
                CrocomireMelting = CrocomireMeltingArtwork.Compile(Characters(CrocomireMeltingArtworkFormat.FleshByteCount),
                    Characters(CrocomireMeltingArtworkFormat.BareSkullByteCount), MeltMap(), MeltMap()),
                KraidBackground = new KraidBackgroundArtwork(Map(KraidWorkingMapDefinitions.SourceTilemapBytes),
                    Map(KraidWorkingMapDefinitions.SourceTilemapBytes), heads, Characters(KraidSourceDefinitions.RoomBackgroundTileBytes)),
                KraidColors = KraidColorFile.Compile(new KraidColorDocument
                {
                    Version = KraidColorFormat.Version,
                    RoomBackdrop = Colors(KraidPalettes.ColorCount(KraidPaletteSource.RoomBackdrop)),
                    InitialTarget = Colors(KraidPalettes.ColorCount(KraidPaletteSource.InitialTarget)),
                    Health = Colors(KraidPalettes.ColorCount(KraidPaletteSource.Health)),
                    Secondary = Colors(KraidPalettes.ColorCount(KraidPaletteSource.Secondary)),
                    DeathArm = Colors(KraidPalettes.ColorCount(KraidPaletteSource.DeathArm)),
                }),
                CrocomireColors = CrocomireColorFile.Compile(new CrocomireColorDocument
                {
                    Version = CrocomireColorFormat.Version,
                    FightBody = Colors(CrocomireColorDefinitions.FightBodyCount),
                    InitialWall = Colors(CrocomireColorDefinitions.InitialWallCount),
                    InitialProjectile = Colors(CrocomireColorDefinitions.InitialProjectileCount),
                    SkeletonArm = Colors(CrocomireColorDefinitions.SkeletonArmCount),
                    WallSpikes = Colors(CrocomireColorDefinitions.WallSpikesCount),
                }),
                DraygonColors = DraygonColorFile.Compile(new DraygonColorDocument
                {
                    Version = DraygonColorFormat.Version,
                    Intro = Colors(DraygonColorDefinitions.IntroCount),
                    Background = Colors(DraygonColorDefinitions.BackgroundCount),
                    Sprite = Colors(DraygonColorDefinitions.SpriteCount),
                    WhiteFlash = Colors(DraygonColorDefinitions.WhiteFlashCount),
                    HealthBands = KeyedRows(SuperMetroid.Core.Bosses.Draygon.DraygonHealthBandDefinitions.HighestFirst.Select(band => band.Key),
                        DraygonColorDefinitions.HealthBandColorCount),
                }),
                PhantoonColors = PhantoonColorFile.Compile(new PhantoonColorDocument
                {
                    Version = PhantoonColorFormat.Version,
                    HealthBands = KeyedRows(PhantoonHealthBandDefinitions.HighestFirst.Select(band => band.Key), PhantoonColorFormat.HealthBandColorCount),
                    FadeOut = Colors(PhantoonColorFormat.FadeOutCount),
                    PowerOn = KeyedRows(PhantoonColorFormat.PoweredPartKeys.Values, PhantoonColorFormat.PoweredPartColourCount),
                }),
                SporeSpawnColors = SporeSpawnColorFile.Compile(new SporeSpawnColorDocument
                {
                    Version = SporeSpawnColorFormat.Version,
                    Spores = Colors(SporeSpawnColorFormat.ColorsPerFrame),
                    Health = KeyedRows(SuperMetroid.Core.Bosses.SporeSpawn.SporeSpawnHealthBandDefinitions.HighestFirst.Select(band => band.Key),
                        SporeSpawnColorFormat.ColorsPerFrame),
                    DeathSprite = ColorRows(SporeSpawnColorFormat.DeathSpriteFrameCount, SporeSpawnColorFormat.ColorsPerFrame),
                    DeathLevel = ColorRows(SporeSpawnColorFormat.DeathSceneFrameCount, SporeSpawnColorFormat.ColorsPerFrame),
                    DeathBackground = ColorRows(SporeSpawnColorFormat.DeathSceneFrameCount, SporeSpawnColorFormat.ColorsPerFrame),
                }),
                BabyMetroidColors = BabyMetroidColorFile.Compile(new BabyMetroidColorDocument
                {
                    Version = BabyMetroidColorFormat.Version,
                    Normal = ColorRows(BabyMetroidColorDefinitions.NormalFrameCount, BabyMetroidColorDefinitions.NormalColorsPerFrame),
                    Sidehopper = Colors(BabyMetroidColorDefinitions.TargetColorCount),
                    BabyMetroid = Colors(BabyMetroidColorDefinitions.TargetColorCount),
                    DeadSidehopper = Colors(BabyMetroidColorDefinitions.TargetColorCount),
                }),
                BabyMetroidCutsceneColors = BabyMetroidCutsceneColorFile.Compile(new BabyMetroidCutsceneColorDocument
                {
                    Version = BabyMetroidCutsceneColorFormat.Version,
                    Initial = Colors(BabyMetroidCutsceneColorFormat.InitialColorCount),
                    Fade = ColorRows(BabyMetroidCutsceneColorDefinitions.FadeFrameCount, BabyMetroidCutsceneColorFormat.FadeColorCount),
                }),
                BotwoonColors = BotwoonColorFile.Compile(new BotwoonColorDocument
                {
                    Version = BotwoonColorFormat.Version,
                    Health = KeyedRows(SuperMetroid.Core.Bosses.Botwoon.BotwoonHealthBandDefinitions.InOrderShown.Select(band => band.Key),
                        BotwoonColorFormat.ColorsPerPalette),
                }),
                MotherBrainDeathColors = MotherBrainDeathColorFile.Compile(new MotherBrainDeathColorDocument
                {
                    Version = MotherBrainDeathColorFormat.Version,
                    BodyFade = [.. Enumerable.Range(0, MotherBrainDeathColorFile.BodyFadeFrameCount).Select(row => new MotherBrainBodyColoursDocument
                    {
                        Body = Colors(MotherBrainDeathColorFormat.BodyColorCount, row),
                        BackLegs = Colors(MotherBrainDeathColorFormat.BodyColorCount, row),
                    })],
                    CorpseFade = ColorRows(MotherBrainDeathColorFile.CorpseFadeFrameCount, MotherBrainDeathColorFormat.CorpseColorCount),
                }),
                ZebetiteColors = ZebetiteColorFile.Compile(new ZebetiteColorDocument
                {
                    Version = ZebetiteColorFile.Version,
                    Frames = ColorRows(ZebetiteColorFormat.FrameCount, ZebetiteColorFormat.ColorsPerFrame),
                }),
                NorfairRidleyColors = NorfairRidleyColorFile.Compile(new NorfairRidleyColorDocument
                {
                    Version = NorfairRidleyColorFormat.Version,
                    Initial = Colors(NorfairRidleyColorFormat.InitialColorCount),
                    Reveal = ColorRows(NorfairRidleyRevealDefinitions.RevealStepCount, NorfairRidleyColorFormat.RevealColorCount),
                }),
                PhantoonBg2Frames = PhantoonBg2FrameCatalog.Compile(Bg2(PhantoonBg2FrameDefinitions.Frames, PhantoonBg2FrameDefinitions.Version)),
                DraygonBg2Frames = DraygonBg2FrameCatalog.Compile(Bg2(DraygonBg2FrameDefinitions.Frames, DraygonBg2FrameDefinitions.Version)),
                CrocomireBg2Frames = CrocomireBg2FrameCatalog.Compile(Bg2(CrocomireBg2FrameDefinitions.Frames, CrocomireBg2FrameDefinitions.Version)),
                MotherBrainBodyBg2Frames = motherBrainBodyBg2Frames ?? MotherBrainBodyBg2FrameCatalog.Compile(
                    Bg2(MotherBrainBodyBg2FrameDefinitions.Frames, MotherBrainBodyBg2FrameDefinitions.Version)),
                MotherBrainCorpse = Characters(RoomCharacterAtlasFormat.BytesPerTile),
                MotherBrainEscapeText = Characters(RoomCharacterAtlasFormat.BytesPerTile),
                MotherBrainSpecialSprites = special,
                CrocomireSkeleton = CrocomireSkeletonArtwork.Load(Characters(CrocomireSkeletonCharacterDefinitions.TotalByteCount)),
                TorizoSwaps = torizo,
            };

            var areas = new AreaSourceArtwork
            {
                CeresDoor = door,
                TourianStatueColors = TourianStatueColorFile.Compile(new TourianStatueColorDocument
                {
                    Version = TourianStatueColorFormat.Version,
                    Base = Colors(TourianStatueColorFormat.BaseColorCount),
                    Statue = Colors(TourianStatueColorFormat.StatueColorCount),
                    Eye = KeyedRows(EnemySourceDefinitions.TourianStatueEyeRowOrder.Select(statue => statue.ToString()),
                        TourianStatueColorDefinitions.EyeColorCount),
                    Grey = Colors(TourianStatueColorDefinitions.GreyColorCount),
                }),
                CeresEscapeTiles = ceresTiles,
                CeresEscapeOverlayTilemaps = overlay,
            };
            return new ImportEnemyArtwork(enemies, bosses, areas);
        }

        /// <summary>A blank Crocomire melt tilemap.</summary>
        private static CrocomireMeltingTilemapDocument MeltMap() => new()
        {
            Version = CrocomireMeltingArtworkFormat.TilemapVersion,
            Width = CrocomireMeltingArtworkFormat.TilemapWidth, Height = CrocomireMeltingArtworkFormat.TilemapHeight,
            Cells = [.. Enumerable.Range(0, CrocomireMeltingArtworkFormat.TilemapCellCount).Select(_ => new CrocomireMeltingTilemapCell
                { TileIndex = 0, Palette = 0, Priority = false, FlipX = false, FlipY = false })],
        };

        /// <summary>Two OAM parts that differ in place, character and palette.</summary>
        private static SpriteVisualPart[] Parts()
        {
            var first = new SpriteVisualPart
            {
                OffsetX = 0, OffsetY = 0, Size = 8, TileColumn = 0, TileRow = 0,
                Palette = 1, Depth = ActorDepth.BehindRoomInFrontOfFloor, FlipX = false, FlipY = false,
            };
            return [first, first with { OffsetX = 1, TileColumn = 1, Palette = 2 }];
        }

        /// <summary>The parts of <see cref="Parts"/> as the projectile compositions name them, each character by its place (#2563).</summary>
        private static EnemyProjectilePartDocument[] ProjectileParts() =>
            [.. Parts().Select(part => new EnemyProjectilePartDocument
            {
                OffsetX = part.OffsetX, OffsetY = part.OffsetY, Character = part.TileRow * EnemySpritemapCompiler.TileColumns + part.TileColumn,
                Size = part.Size, Depth = part.Depth, Palette = part.Palette, FlipX = part.FlipX, FlipY = part.FlipY,
            })];

        /// <summary>Spritemap frames, each displayed as itself.</summary>
        public EnemySpritemapDocument OamDocument()
        {
            var definitions = EnemySpritemapDefinitions.Frames;
            return new EnemySpritemapDocument
            {
                Version = EnemySpritemapSchema.Revision,
                Frames = definitions.ToDictionary(frame => frame.Name, _ => Parts()),
                DisplayFrames = definitions.ToDictionary(frame => frame.Name, frame => frame.Name),
            };
        }
        /// <summary>Compiles the fixture OAM data.</summary>
        public EnemySpritemapCatalog Oam() => EnemySpritemapDocuments.Compile(OamDocument());

        /// <summary>Extended sprite components, two to a frame, each frame displayed as itself.</summary>
        public EnemyExtendedFrameDocument ExtendedDocument()
        {
            var definitions = EnemyExtendedFrameDefinitions.Frames;
            return new EnemyExtendedFrameDocument
            {
                Version = EnemyExtendedFrameSchema.Revision,
                // A frame drawn only on BG2 has no sprite piece, as the loader requires (#1638).
                Frames = definitions.ToDictionary(frame => frame.Name, frame => EnemyExtendedFrameBounds.IsBg2Only(frame)
                    ? Array.Empty<EnemyExtendedVisualComponent>()
                    : [new EnemyExtendedVisualComponent { OffsetX = 0, OffsetY = 0, Parts = Parts() },
                        new EnemyExtendedVisualComponent { OffsetX = 1, OffsetY = 0, Parts = Parts() }]),
                DisplayFrames = definitions.ToDictionary(frame => frame.Name, frame => frame.Name),
            };
        }
        /// <summary>Compiles the fixture extended frames.</summary>
        public EnemyExtendedFrameCatalog Extended() => EnemyExtendedFrameDocuments.Compile(ExtendedDocument());

        /// <summary>Ordinary and instruction-program projectile OAM frames.</summary>
        public EnemyProjectileSpritemapDocument ProjectileDocument() => new()
        {
            Version = EnemyProjectileSpritemapDocuments.Version,
            Frames = EnemyProjectileSpritemapDefinitions.Frames.ToDictionary(frame => frame.Name, _ => ProjectileParts()),
            ProgramFrames = EnemyProjectilePresentationFrameSets.All.ToArray().ToDictionary(frame => frame.Name, _ => ProjectileParts()),
        };
        /// <summary>Compiles both projectile frame namespaces into one installed catalog.</summary>
        public EnemyProjectileSpritemapCatalog Projectiles() => EnemyProjectileSpritemapDocuments.Compile(ProjectileDocument());

        /// <summary>Two BG2 writes to every frame, at the family's document revision.</summary>
        private static EnemyBg2FrameDocument Bg2(ImmutableArray<EnemyFrameName> definitions, int version) => new()
        {
            Version = version,
            Frames = definitions.ToDictionary(frame => frame.Name, _ => new[]
            {
                new EnemyBg2WriteDocument { X = 0, Y = 0, Tiles = RoomBackgroundTilemapCellWords.Cells(1, 2) },
                new EnemyBg2WriteDocument { X = 1, Y = 1, Tiles = RoomBackgroundTilemapCellWords.Cells(3, 4) },
            }),
        };
    }
}

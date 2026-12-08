using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using static SuperMetroid.Verification.Harness.RetailPresentationFixtureVerification;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.TestSupport.RepositoryInstallation.Verification;
using SuperMetroid.Core.Progression;

using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction;
namespace SuperMetroid.Verification.Frontend.Pause;

/// <summary>Builds a constructed pause presentation from retail source data and isolated fixture visuals.</summary>
internal static class PauseMenuFixtureVerification
{
    /// <summary>
    /// Translates constructed cartridge visuals into the installed pause contract without mutating shared retail catalog data:
    /// the import's read of a constructed installation, whose game catalog the pause binds (#1616).
    /// </summary>
    internal static ImportAreaMapPresentation CreateConstructedPausePresentation(
        CartridgeImportAddressSpace bus)
    {
        ImportAreaMapPresentation stock = RetailImportPresentationFixture();
        ScreenContent game = stock.Game;
        byte[] Read(int address, int count) => RomDataReader.ReadFixedBank(
            bus, address, count);
        // The decoded documents are shared: the fixture edits copies of them.
        MapPresentationDocuments documents = SuperMetroid.TestSupport.RepositoryInstallation.Verification.CartridgeImportContent.Decoded.MapDocuments;
        T Copy<T>(T document) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.Verification.VerificationJson.Info<T>(ArtworkJson.Options)), global::SuperMetroid.Verification.VerificationJson.Info<T>(ArtworkJson.Options)) ?? throw new InvalidDataException(typeof(T).Name);

        // The pause colours come from the constructed ROM, as the import reads them; the other screens' are stock's.
        var pauseColors = new SnesCgram();
        CartridgePaletteImporter.LoadToCgram(pauseColors, bus, MapSourceDefinitions.Artwork.PauseColors);
        MapStaticPalettes stockPalettes = stock.Palettes;
        var palettes = new MapStaticPalettes(pauseColors.Colors.ToArray(), stockPalettes.FileSelect.ToArray(),
            AreaIds.Zebes
                .ToDictionary(area => area, area => stockPalettes.World(area).ToArray()));
        var areas = AreaIds.All.ToDictionary(area => area, area => area == AreaId.Crateria ? AreaMapImporter.Load(bus, area) : game.Get(area));
        var backdrops = PauseBackdropPresentation.FromTilemaps(
            AreaIds.All.ToDictionary(area => area, _ => BackgroundTileWordBytes.Tiles(Read(0xb6e000, 0x0800))),
            BackgroundTileWordBytes.Tiles(Read((int)PauseMenuSourceDefinitions.PauseButtonTilemap, PauseBackdropDefinitions.ButtonCells * 2)));
        var hud = new byte[HudTileAtlasFormat.ByteCount];
        Read(MapSourceDefinitions.Artwork.HudCharacters, HudTileAtlasFormat.CharacterByteCount).CopyTo(hud, 0);

        var singlePart = new SpriteVisualPart { OffsetX = 0, OffsetY = 0,
            TileColumn = 0, TileRow = 0, Size = 8, Depth = SuperMetroid.Core.Assets.ActorDepth.BehindRoom, Palette = null,
            FlipX = false, FlipY = false };
        // The map sprites' compositions and page are the cartridge's (#1636, #1638).
        MapSpriteDocument sprites = Copy(documents.MapSprites);
        foreach (string name in new[] { "Indicator.Small", "Indicator.Middle", "Indicator.Large" })
            sprites.Frames[name] = [singlePart];
        // The selectors' and the reserve strip's documents are the cartridge's (#1638).
        PauseSelectorDocument selectors = Copy(documents.PauseSelectors);
        selectors.Anchors[PauseEquipmentControls.MorphBall.Anchor] = new(0x90, 0x70);
        selectors.Anchors[PauseEquipmentControls.Bombs.Anchor] = new(0xa0, 0x80);
        foreach (string name in selectors.Frames.Keys.ToArray()) selectors.Frames[name] = [singlePart];
        PauseSelectorSourcePresentation constructedSelectors = PauseSelectorSourcePresentation.Compile(selectors);
        // The original synthetic ROM supplied zero-part reserve-strip maps. Keep
        // that fixture isolation while reserve state and digits still execute.
        PauseReserveTankDocument reserveTanks = Copy(documents.PauseReserveTanks);
        foreach (string name in reserveTanks.Frames.Keys.ToArray()) reserveTanks.Frames[name] = [];
        PauseReserveTankSourcePresentation constructedTanks = PauseReserveTankSourcePresentation.Compile(reserveTanks);
        // Every part comes from the stock catalog's same-named property unless the fixture constructs it above.
        var parts = new ScreenContent
        {
            Maps = new AreaMapPresentation(areas, game.Maps.HighlightCycle, game.Maps.Labels, game.Maps.Stations, game.Maps.Landmarks,
                game.Maps.SaveMarkers, game.Maps.Arrows),
            Backdrops = palettes.Backdrops(),
            PauseSelectors = constructedSelectors.Presentation,
            PauseReserveTanks = constructedTanks.Presentation,
            EscapeTimer = game.EscapeTimer,
            GameplayHud = game.GameplayHud,
            GameOver = game.GameOver,
            GameOptions = game.GameOptions,
            FileSelect = game.FileSelect,
            EscapeTypewriter = game.EscapeTypewriter,
            IntroNarration = game.IntroNarration,
            EndingText = game.EndingText,
            TitleBackdrop = game.TitleBackdrop,
            TitleGradient = game.TitleGradient,
            MotherBrainRainbowBeamColours = game.MotherBrainRainbowBeamColours,
            CeresHaze = game.CeresHaze,
            PowerBombGlowColors = game.PowerBombGlowColors,
            CeresRidleyGetawayBoostDelays = game.CeresRidleyGetawayBoostDelays,
        };
        // The screens and the HUD are pictured from the constructed ROM's characters (#1466).
        return InstalledFixtures.Record(new ImportAreaMapPresentation(parts,
            new ImportPresentationCharacters(new MapCharacterArtwork(
                new global::SuperMetroid.AssetExtraction.Frontend.Map.MapTileCharacters(Read(MapSourceDefinitions.Artwork.MapCharacters, MapTileAtlasFormat.ByteCount)), new HudTileAtlas(hud),
                new global::SuperMetroid.AssetExtraction.Frontend.Map.MapTileCharacters(Read(MapSourceDefinitions.Artwork.PauseInterfaceCharacters, PauseTileAtlasFormat.ByteCount))),
                MapSpriteArtwork.Compile(sprites, MapSpriteExtractor.Characters(SuperMetroid.TestSupport.RepositoryInstallation.Verification.CartridgeImportContent.Decoded.Cartridge)), stock.EscapeTimerTiles, stock.BlockAnimationAtlas, stock.WorldCharacters,
                stock.IntroFont, stock.EndingFont, stock.TitleGraphics),
            new ImportPresentationColours(stock.SamusColours, stock.TitlePalette,
                palettes, stock.CeresRidleyColors, stock.CeresRidleyFloorColors,
                stock.MotherBrainHealthPalette, stock.MotherBrainRoomColors,
                stock.RoomFxPaletteBlends, stock.RoomPaletteFx, stock.MotherBrainRainbowColours, stock.HighlightColours),
            new ImportPresentationDocuments(stock.FileSelect,
                new PauseScreenArtwork(backdrops, stock.Pause.Wireframes, stock.Pause.EquipmentBase, stock.Pause.EquipmentLabels,
                    stock.Pause.ReserveUi), stock.RoomFxPages, stock.Messages, stock.GameplayHud, stock.Screens,
                new ImportMenuDocuments(constructedSelectors, constructedTanks, stock.GameOverSource, stock.GameOptions, stock.EndingTextPresentation),
                stock.StaffCredits)));
    }
}

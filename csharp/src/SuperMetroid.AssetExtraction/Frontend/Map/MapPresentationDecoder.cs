using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.Core.Map.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause;
using SuperMetroid.Core.Frontend.FileSelect.Artwork;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Bosses.Ridley.Artwork;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Frontend.GameOver.Artwork;
using SuperMetroid.Core.Frontend.Options.Artwork;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Ending;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Options.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction.Samus;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// Decodes the map and menu presentation the import composes sheets and pictures from, straight from the cartridge: the
/// screens' content, as the game reads it from the installation, with the characters, the colours and the documents only
/// the import reads.
/// </summary>
internal static partial class MapPresentationDecoder
{
    /// <summary>Compiles <paramref name="documents"/>, with the character pages read from <paramref name="bus"/>.</summary>
    /// <exception cref="InvalidDataException">A document or page does not decode.</exception>
    internal static ImportAreaMapPresentation Decode(MapPresentationDocuments documents, ISnesAddressSpace bus)
    {
        Ensure.NotNull(documents);
        Ensure.NotNull(bus);
        var characters = new ImportPresentationCharacters(
            new MapCharacterArtwork(
                new MapTileCharacters(RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Artwork.MapCharacters, MapTileAtlasFormat.ByteCount)),
                HudCharacters(bus),
                new MapTileCharacters(RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Artwork.PauseInterfaceCharacters, PauseTileAtlasFormat.ByteCount))),
            MapSpriteArtwork.Compile(documents.MapSprites, MapSpriteExtractor.Characters(bus)),
            EscapeTimerTileAtlasExtractor.Characters(bus),
            RoomFxBlockAnimationAtlasExtractor.Atlas(bus),
            MapScreenExtractor.Characters(bus),
            IntroFontAtlasExtractor.Characters(bus),
            EndingFontAtlasExtractor.Characters(bus),
            TitleGraphicsExtractor.Characters(bus));
        var colours = new ImportPresentationColours(
            new SamusMapColourTables(
                SamusVisorColorFile.Compile(documents.SamusVisor),
                SamusHurtColorFile.Compile(documents.SamusHurt),
                SamusSuitColorFile.Compile(documents.SamusSuit),
                SamusFullBodyCycleColorFile.Compile(documents.SamusFullBodyCycle).ToColours(),
                SamusChargeColorFile.Compile(documents.SamusCharge).ToColours(),
                SamusHyperBeamColorFile.Compile(documents.SamusHyperBeam).ToColours(),
                CrystalFlashColorFile.Compile(documents.CrystalFlash)),
            TitlePaletteFile.Compile(documents.TitlePalette),
            MapStaticPalettesFile.Compile(documents.StaticPalettes),
            CeresRidleyColorFile.Compile(documents.CeresRidley),
            CeresRidleyMode7ColorFile.Compile(documents.CeresRidleyFloor),
            MotherBrainHealthPaletteFile.Compile(documents.MotherBrainHealth),
            MotherBrainRoomColorFile.Compile(documents.MotherBrainRoom),
            RoomFxPaletteBlendFile.Compile(documents.RoomFxBlends),
            RoomPaletteFxPresentationFile.Compile(documents.RoomPaletteFx),
            MotherBrainRainbowPaletteFile.Compile(documents.MotherBrainRainbow),
            MapPaletteCycleFile.Compile(documents.HighlightColours));
        var imported = new ImportPresentationDocuments(
            FileSelectSourcePresentation.Compile(documents.FileSelect.Layout, documents.FileSelect.Artwork),
            new PauseScreenArtwork(
                PauseBackdropPresentation.Compile(documents.PauseBackdrops),
                PauseWireframePresentation.Compile(documents.PauseWireframes),
                PauseEquipmentBasePresentation.Compile(documents.PauseEquipmentBase),
                PauseEquipmentLabelPresentation.Compile(documents.PauseEquipmentLabels),
                PauseReserveUiFile.Compile(documents.PauseReserveUi)),
            RoomFxLayer3Pages.Compile(documents.RoomFxLayer3),
            new GameplayMessageArtwork(
                GameplayMessageTitlePresentation.Compile(documents.MessageTitles),
                GameplayMessagePanelPresentation.Compile(documents.MessagePanels),
                GameplayMessageNoticePresentation.Compile(documents.MessageNotices)),
            GameplayHudPresentationFile.Compile(documents.GameplayHud),
            MapScreenPresentation.Compile(documents.Screens),
            new ImportMenuDocuments(
                PauseSelectorSourcePresentation.Compile(documents.PauseSelectors),
                PauseReserveTankSourcePresentation.Compile(documents.PauseReserveTanks),
                GameOverSourcePresentation.Compile(documents.GameOver),
                GameOptionsSourcePresentation.Compile(documents.GameOptions),
                EndingTextPresentation.Compile(documents.EndingText)),
            CreditsPresentation.Compile(documents.Credits));
        return new ImportAreaMapPresentation(Screens(documents), characters, colours, imported);
    }

    /// <summary>The screens' content the game reads, compiled from the documents the installation holds.</summary>
    internal static ScreenContent Screens(MapPresentationDocuments documents)
    {
        Ensure.NotNull(documents);
        var areas = new Dictionary<AreaId, IAreaMapView>();
        foreach (AreaId area in AreaIds.All)
            areas.Add(area, AreaMapPresentationFile.Stock(AreaMapPresentationFile.Cells(documents.Areas[area]), area,
                documents.StationCells[area].ToHashSet()));
        SceneColours scene = SceneColourFiles.Compile(documents.SceneColours);
        return new ScreenContent
        {
            Maps = new AreaMapPresentation(areas, MapHighlightTimingFile.Compile(documents.HighlightTiming),
                WorldMapLabelFile.Compile(documents.Labels), MapStationLayoutFile.Compile(documents.Stations),
                MapLandmarkFile.Compile(documents.Landmarks), MapSaveMarkerFile.Compile(documents.SaveMarkers),
                MapArrowFile.Compile(documents.Arrows)),
            Backdrops = scene.Menus,
            PauseSelectors = PauseSelectorLayoutFile.Compile(documents.PauseSelectorLayout),
            PauseReserveTanks = PauseReserveTankLayoutFile.Compile(documents.PauseReserveTankLayout),
            EscapeTimer = EscapeTimerPresentationFile.Compile(documents.EscapeTimer),
            GameplayHud = GameplayHudLayoutFile.Compile(documents.GameplayHudLayout),
            GameOver = GameOverLayoutFile.Compile(documents.GameOverLayout),
            GameOptions = GameOptionsLayoutFile.Compile(documents.GameOptionsLayout),
            FileSelect = FileSelectSourcePresentation.CompileLayout(documents.FileSelect.Layout),
            EscapeTypewriter = EscapeTypewriterPresentationFile.Compile(documents.EscapeTypewriter),
            IntroNarration = IntroNarrationFile.Compile(documents.IntroNarration),
            EndingText = EndingTextPresentation.CompileTypewriter(documents.EndingTypewriter),
            TitleBackdrop = scene.TitleBackdrop,
            TitleGradient = TitleGradientFile.Compile(documents.TitleGradient),
            MotherBrainRainbowBeamColours = MotherBrainBeamColourFile.Compile(documents.MotherBrainBeam),
            CeresHaze = scene.CeresHaze,
            PowerBombGlowColors = PowerBombGlowColorFile.Compile(documents.PowerBombGlow),
            CeresRidleyGetawayBoostDelays = CeresRidleyGetawayBoostDelayFiles.Compile(documents.CeresRidleyGetawayBoostDelays),
        };
    }

    /// <summary>The HUD's 2-bpp characters, in a page the size of the 4-bpp atlases.</summary>
    private static HudTileAtlas HudCharacters(ISnesAddressSpace bus)
    {
        var bytes = new byte[HudTileAtlasFormat.ByteCount];
        RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Artwork.HudCharacters, HudTileAtlasFormat.CharacterByteCount).CopyTo(bytes, 0);
        return new HudTileAtlas(bytes);
    }
}

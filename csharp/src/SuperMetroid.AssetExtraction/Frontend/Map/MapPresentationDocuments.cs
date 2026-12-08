using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Ending;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Options.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title;
using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction.Progression;
using SuperMetroid.AssetExtraction.Samus;
using SuperMetroid.Core;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The map and menu presentation decoded from the cartridge as documents: those the game binds, which the Classic
/// installation writes (<see cref="MapGameFiles"/>), and those only the import composes sheets and pictures from. Both the
/// installation and the import's presentation (<see cref="MapPresentationDecoder"/>) are made from these, so neither reads
/// the other's output.
/// </summary>
internal sealed partial record MapPresentationDocuments
{
    /// <summary>Each area's map, as the cartridge draws it.</summary>
    internal required IReadOnlyDictionary<AreaId, IAreaMapView> Areas { get; init; }

    /// <summary>Each area's cells a map station reveals, in row-major order.</summary>
    internal required IReadOnlyDictionary<AreaId, int[]> StationCells { get; init; }

    /// <summary>The map highlight cycle's colours, which the import pre-colours the map sprites' highlight from.</summary>
    internal required MapPaletteCycleDocument HighlightColours { get; init; }

    /// <summary>The map highlight cycle's timing, the game's part of it.</summary>
    internal required MapHighlightTimingDocument HighlightTiming { get; init; }

    /// <summary>The pause, file-select and world-map screens' colours.</summary>
    internal required MapStaticPalettesDocument StaticPalettes { get; init; }

    /// <summary>The title screen's colours.</summary>
    internal required TitlePaletteDocument TitlePalette { get; init; }

    /// <summary>The scene colours the game shows, taken from the screens' colours.</summary>
    internal required SceneColourDocument SceneColours { get; init; }

    /// <summary>The world map's area labels.</summary>
    internal required WorldMapLabelDocument Labels { get; init; }

    /// <summary>The map stations' labels.</summary>
    internal required MapStationLayoutDocument Stations { get; init; }

    /// <summary>The map's landmarks.</summary>
    internal required MapLandmarkDocument Landmarks { get; init; }

    /// <summary>The map's save markers.</summary>
    internal required MapSaveMarkerDocument SaveMarkers { get; init; }

    /// <summary>The map's scroll arrows.</summary>
    internal required MapArrowDocument Arrows { get; init; }

    /// <summary>The map sprites' frames.</summary>
    internal required MapSpriteDocument MapSprites { get; init; }

    /// <summary>The world map's and file-select map's screens.</summary>
    internal required MapScreenDocument Screens { get; init; }

    /// <summary>The pause backdrops.</summary>
    internal required PauseBackdropDocument PauseBackdrops { get; init; }

    /// <summary>The pause screen's wireframes.</summary>
    internal required PauseWireframeDocument PauseWireframes { get; init; }

    /// <summary>The equipment page's base cells.</summary>
    internal required PauseEquipmentBaseDocument PauseEquipmentBase { get; init; }

    /// <summary>The equipment page's labels.</summary>
    internal required PauseEquipmentLabelDocument PauseEquipmentLabels { get; init; }

    /// <summary>The reserve tank interface.</summary>
    internal required PauseReserveUiDocument PauseReserveUi { get; init; }

    /// <summary>The pause selectors' artwork.</summary>
    internal required PauseSelectorDocument PauseSelectors { get; init; }

    /// <summary>The pause selectors' layout, the game's part of their artwork.</summary>
    internal required PauseSelectorLayoutDocument PauseSelectorLayout { get; init; }

    /// <summary>The reserve tanks' artwork.</summary>
    internal required PauseReserveTankDocument PauseReserveTanks { get; init; }

    /// <summary>The reserve tanks' layout, the game's part of their artwork.</summary>
    internal required PauseReserveTankLayoutDocument PauseReserveTankLayout { get; init; }

    /// <summary>The escape timer's layout.</summary>
    internal required EscapeTimerPresentationDocument EscapeTimer { get; init; }

    /// <summary>The gameplay HUD's cells.</summary>
    internal required GameplayHudPresentationDocument GameplayHud { get; init; }

    /// <summary>The gameplay HUD's layout, decoded from its cells.</summary>
    internal required GameplayHudLayoutDocument GameplayHudLayout { get; init; }

    /// <summary>The game-over screen's artwork.</summary>
    internal required GameOverPresentationDocument GameOver { get; init; }

    /// <summary>The game-over screen's layout, the game's part of its artwork.</summary>
    internal required GameOverPlacementDocument GameOverLayout { get; init; }

    /// <summary>The options menu's artwork.</summary>
    internal required GameOptionsPresentationDocument GameOptions { get; init; }

    /// <summary>The options menu's layout, the game's part of its artwork.</summary>
    internal required GameOptionsPlacementDocument GameOptionsLayout { get; init; }

    /// <summary>The file-select screen's layout and artwork.</summary>
    internal required FileSelectExtraction FileSelect { get; init; }

    /// <summary>The gameplay messages' titles.</summary>
    internal required GameplayMessageTitleDocument MessageTitles { get; init; }

    /// <summary>The gameplay messages' panels.</summary>
    internal required GameplayMessagePanelDocument MessagePanels { get; init; }

    /// <summary>The gameplay messages' notices.</summary>
    internal required GameplayMessageNoticeDocument MessageNotices { get; init; }

    /// <summary>The escape warnings' typewriter programs.</summary>
    internal required EscapeTypewriterDocument EscapeTypewriter { get; init; }

    /// <summary>The opening narration.</summary>
    internal required IntroNarrationDocument IntroNarration { get; init; }

    /// <summary>The ending's text.</summary>
    internal required EndingTextDocument EndingText { get; init; }

    /// <summary>The ending's typewriter text, the game's part of its text.</summary>
    internal required EndingTypewriterDocument EndingTypewriter { get; init; }

    /// <summary>The staff credits.</summary>
    internal required CreditsPresentationDocument Credits { get; init; }

    /// <summary>The title screen's gradient.</summary>
    internal required TitleGradientDocument TitleGradient { get; init; }

    /// <summary>The room palette effects' colours.</summary>
    internal required RoomPaletteFxPresentationDocument RoomPaletteFx { get; init; }

    /// <summary>Mother Brain's colours for each health band.</summary>
    internal required MotherBrainHealthPaletteDocument MotherBrainHealth { get; init; }

    /// <summary>Mother Brain's rainbow, grey and normal colour frames.</summary>
    internal required MotherBrainRainbowPaletteDocument MotherBrainRainbow { get; init; }

    /// <summary>Mother Brain's great beam's colours.</summary>
    internal required MotherBrainBeamColourDocument MotherBrainBeam { get; init; }

    /// <summary>Mother Brain's room colours.</summary>
    internal required MotherBrainRoomColorDocument MotherBrainRoom { get; init; }

    /// <summary>The room effects' BG3 tilemap pages.</summary>
    internal required RoomFxLayer3TilemapDocument RoomFxLayer3 { get; init; }

    /// <summary>The room effects' colour blends.</summary>
    internal required RoomFxPaletteBlendDocument RoomFxBlends { get; init; }

    /// <summary>The Power Bomb's glow colours.</summary>
    internal required PowerBombGlowColorDocument PowerBombGlow { get; init; }

    /// <summary>Samus's visor colours.</summary>
    internal required SamusVisorColorDocument SamusVisor { get; init; }

    /// <summary>Samus's hurt colours.</summary>
    internal required SamusHurtColorDocument SamusHurt { get; init; }

    /// <summary>Samus's suit colours.</summary>
    internal required SamusSuitColorDocument SamusSuit { get; init; }

    /// <summary>Samus's full-body cycle colours.</summary>
    internal required SamusFullBodyCycleColorDocument SamusFullBodyCycle { get; init; }

    /// <summary>Samus's charge colours.</summary>
    internal required SamusChargeColorDocument SamusCharge { get; init; }

    /// <summary>Samus's Hyper Beam colours.</summary>
    internal required SamusHyperBeamColorDocument SamusHyperBeam { get; init; }

    /// <summary>The Crystal Flash's colours.</summary>
    internal required CrystalFlashColorDocument CrystalFlash { get; init; }

    /// <summary>Ceres Ridley's colours.</summary>
    internal required CeresRidleyColorDocument CeresRidley { get; init; }

    /// <summary>Ceres Ridley's Mode 7 floor colours.</summary>
    internal required CeresRidleyMode7ColorDocument CeresRidleyFloor { get; init; }

    /// <summary>Ceres Ridley's getaway boost delays.</summary>
    internal required CeresRidleyGetawayBoostDelayDocument CeresRidleyGetawayBoostDelays { get; init; }

    /// <summary>Decodes every document from the cartridge.</summary>
    /// <exception cref="InvalidDataException">The cartridge does not hold the presentation as expected.</exception>
    internal static MapPresentationDocuments Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var areas = new Dictionary<AreaId, IAreaMapView>();
        var stationCells = new Dictionary<AreaId, int[]>();
        foreach (AreaId area in AreaIds.All)
        {
            ImportedAreaMap map = AreaMapImporter.Load(bus, area);
            areas.Add(area, map);
            stationCells.Add(area, [.. Enumerable.Range(0, AreaMapSize.WidthInMapTiles * AreaMapSize.HeightInMapTiles)
                .Where(i => map.IsRevealedByMapStation(new(checked((ushort)(i % AreaMapSize.WidthInMapTiles)),
                    checked((ushort)(i / AreaMapSize.WidthInMapTiles)))))]);
        }
        MapPaletteCycleDocument highlightColours = MapPaletteCycleExtractor.Document(bus);
        MapStaticPalettesDocument staticPalettes = MapStaticPalettesExtractor.Document(bus);
        TitlePaletteDocument titlePalette = TitlePaletteExtractor.Document(bus);
        PauseSelectorDocument pauseSelectors = PauseSelectorExtractor.Document(bus);
        PauseReserveTankDocument pauseReserveTanks = PauseReserveTankExtractor.Document(bus);
        GameplayHudPresentationDocument gameplayHud = GameplayHudPresentationExtractor.Document(bus);
        GameOverPresentationDocument gameOver = GameOverPresentationExtractor.Document(bus);
        GameOptionsPresentationDocument gameOptions = GameOptionsPresentationExtractor.Document(bus);
        EndingTextDocument endingText = EndingTextExtractor.Document(bus);
        var labels = new Dictionary<string, Offset16<ScreenPixels>>();
        foreach (AreaId area in AreaIds.Zebes)
        {
            int address = MapSourceDefinitions.FileSelectMap.LabelPositions + AreaNumberCodec.Encode(area) * 4;
            labels.Add(AreaIdKeys.Installed.Of(area), new(RomDataReader.ReadWordFixedBank(bus, address),
                RomDataReader.ReadWordFixedBank(bus, address + 2)));
        }
        return new MapPresentationDocuments
        {
            Areas = areas,
            StationCells = stationCells,
            HighlightColours = highlightColours,
            HighlightTiming = MapHighlightTimingFile.Document(MapPaletteCycleFile.Compile(highlightColours)),
            StaticPalettes = staticPalettes,
            TitlePalette = titlePalette,
            SceneColours = SceneColourFiles.Document(TitlePaletteFile.Compile(titlePalette), MapStaticPalettesFile.Compile(staticPalettes)),
            Labels = new() { Version = WorldMapLabelFormat.Version, Areas = labels },
            Stations = MapStationLayoutExtractor.Document(bus),
            Landmarks = MapLandmarkExtractor.Document(bus),
            SaveMarkers = MapSaveMarkerExtractor.Document(bus),
            Arrows = MapArrowExtractor.Document(bus),
            MapSprites = MapSpriteExtractor.Document(bus),
            Screens = MapScreenExtractor.Document(bus),
            PauseBackdrops = PauseBackdropExtractor.Document(bus),
            PauseWireframes = PauseWireframeExtractor.Document(bus),
            PauseEquipmentBase = PauseEquipmentBaseExtractor.Document(bus),
            PauseEquipmentLabels = PauseEquipmentLabelExtractor.Document(bus),
            PauseReserveUi = PauseReserveUiExtractor.Document(bus),
            PauseSelectors = pauseSelectors,
            PauseSelectorLayout = PauseSelectorLayoutFile.Document(pauseSelectors),
            PauseReserveTanks = pauseReserveTanks,
            PauseReserveTankLayout = PauseReserveTankLayoutFile.Document(pauseReserveTanks),
            EscapeTimer = EscapeTimerPresentationExtractor.Document(),
            GameplayHud = gameplayHud,
            GameplayHudLayout = GameplayHudLayoutFile.Document(GameplayHudPresentationFile.Compile(gameplayHud)),
            GameOver = gameOver,
            GameOverLayout = GameOverLayoutFile.Document(gameOver),
            GameOptions = gameOptions,
            GameOptionsLayout = GameOptionsLayoutFile.Document(gameOptions),
            FileSelect = FileSelectPresentationExtractor.Extract(bus),
            MessageTitles = GameplayMessageTitleExtractor.Document(bus),
            MessagePanels = GameplayMessagePanelExtractor.Document(bus),
            MessageNotices = GameplayMessageNoticeExtractor.Document(bus),
            EscapeTypewriter = EscapeTypewriterExtractor.Document(bus),
            IntroNarration = IntroNarrationExtractor.Document(bus),
            EndingText = endingText,
            EndingTypewriter = EndingTextPresentation.TypewriterDocument(endingText),
            Credits = CreditsPresentationExtractor.Document(bus),
            TitleGradient = TitleGradientExtractor.Document(bus),
            RoomPaletteFx = RoomPaletteFxPresentationExtractor.Document(bus),
            MotherBrainHealth = MotherBrainHealthPaletteExtractor.Document(bus),
            MotherBrainRainbow = MotherBrainRainbowPaletteExtractor.Document(bus),
            MotherBrainBeam = MotherBrainBeamColourFile.Document(MotherBrainBeamColourExtractor.Colours(bus)),
            MotherBrainRoom = MotherBrainRoomColorExtractor.Document(bus),
            RoomFxLayer3 = RoomFxLayer3TilemapExtractor.Document(bus),
            RoomFxBlends = RoomFxPaletteBlendExtractor.Document(bus),
            PowerBombGlow = PowerBombGlowColorExtractor.Document(bus),
            SamusVisor = SamusVisorColorExtractor.Document(bus),
            SamusHurt = SamusHurtColorExtractor.Document(bus),
            SamusSuit = SamusSuitColorExtractor.Document(bus),
            SamusFullBodyCycle = SamusFullBodyCycleColorExtractor.Document(bus),
            SamusCharge = SamusChargeColorExtractor.Document(bus),
            SamusHyperBeam = SamusHyperBeamColorExtractor.Document(bus),
            CrystalFlash = CrystalFlashColorExtractor.Document(bus),
            CeresRidley = CeresRidleyColorExtractor.Document(bus),
            CeresRidleyFloor = CeresRidleyMode7ColorExtractor.Document(bus),
            CeresRidleyGetawayBoostDelays = CeresRidleyGetawayBoostDelayFiles.Document(bus),
        };
    }
}

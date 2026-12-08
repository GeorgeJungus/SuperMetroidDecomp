using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.Core.Map.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Ending;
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
using SuperMetroid.Core.Frontend.Artwork;
using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.AssetExtraction.Frontend.Options.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction.Samus;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// Reads the installed map and menu presentation (#1409), as the player may have edited it in place, compiled into the
/// screens' content the game binds. It reads no palette document (#1544): the colours it shows that no picture holds are
/// the scene colours (<see cref="SceneColourFiles"/>), and of the map highlight cycle it reads each frame's hold alone
/// (<see cref="MapHighlightTimingFile"/>, #1693). The installation holds only the documents the game binds
/// (<see cref="MapGameFiles"/>): the import decodes its own presentation from the cartridge
/// (<see cref="MapPresentationDecoder"/>).
/// </summary>
public static partial class MapPresentationFiles
{
    /// <summary>
    /// Reads all areas atomically into the content the game binds; a file that does not decode fails loudly, naming the
    /// file. Each file is framed into the content's identity in a fixed order, the same order <see cref="MapGameFiles"/>
    /// writes them in.
    /// </summary>
    public static InstalledScreenContent Load(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        Dictionary<AreaId, HashSet<int>> stationCells = ReadStationCells(directory);
        var areas = new Dictionary<AreaId, IAreaMapView>();
        using var identity = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (AreaId area in AreaIds.All)
        {
            string file = AreaMapCatalogFormat.FileName(area);
            byte[] mapBytes = File.ReadAllBytes(Path.Combine(directory, file));
            areas.Add(area, Compile(directory, file, $"{area} map presentation", mapBytes,
                s => AreaMapPresentationFile.Stock(AreaMapPresentationFile.ReadCells(s, area), area, stationCells[area])));
            // Hash framed contents in fixed area order, the station cells with the map they reveal.
            AppendFramed(mapBytes);
            byte[] stationPlane = new byte[AreaMapSize.WidthInMapTiles * AreaMapSize.HeightInMapTiles];
            foreach (int cell in stationCells[area]) stationPlane[cell] = 1;
            AppendFramed(stationPlane);
        }
        // Each resource below is framed into the identity in this fixed order. No character page is among them (#1636).
        MapHighlightCycle cycle = Resource(MapHighlightTimingFile.FileName, "map highlight cycle", s => MapHighlightTimingFile.Read(s));
        SceneColours sceneColours = Resource(SceneColourFiles.FileName, "scene colours", s => SceneColourFiles.Read(s));
        WorldMapLabelPositions labels = Resource(WorldMapLabelFormat.FileName, "world-map labels", s => WorldMapLabelFile.Read(s));
        MapStationPositions stations = Resource(MapStationLayoutFormat.FileName, "map station labels", s => MapStationLayoutFile.Read(s));
        MapLandmarkPositions landmarks = Resource(MapLandmarkFormat.FileName, "map landmarks", s => MapLandmarkFile.Read(s));
        MapSaveMarkerPositions saveMarkers = Resource(MapSaveMarkerFormat.FileName, "save markers", s => MapSaveMarkerFile.Read(s));
        MapArrowPresentation arrows = Resource(MapArrowFormat.FileName, "map arrows", s => MapArrowFile.Read(s));
        PauseSelectorPresentation pauseSelectors = Resource(PauseSelectorFormat.FileName, "pause selector layout", s => PauseSelectorLayoutFile.Read(s));
        PauseReserveTankPresentation pauseReserveTanks = Resource(PauseReserveTankFormat.FileName, "reserve tank layout", s => PauseReserveTankLayoutFile.Read(s));
        EscapeTimerPresentation escapeTimer = Resource(EscapeTimerLayoutDefinitions.FileName, "escape timer presentation", s => EscapeTimerPresentationFile.Load(s));
        GameplayHudPresentation gameplayHud = Resource(GameplayHudDocumentDefinitions.FileName, "gameplay HUD layout", s => GameplayHudLayoutFile.Read(s));
        GameOverPresentation gameOver = Resource(GameOverPresentationFormat.FileName, "game-over layout", s => GameOverLayoutFile.Read(s));
        GameOptionsPresentation gameOptions = Resource(GameOptionsPresentationFormat.FileName, "options-menu layout", s => GameOptionsLayoutFile.Read(s));
        FileSelectPresentation fileSelect = Resource(FileSelectPresentationFormat.FileName, "file-select presentation", s => FileSelectSourcePresentation.ReadLayout(s));
        EscapeTypewriterPresentation escapeTypewriter = Resource(EscapeTypewriterDocumentDefinitions.FileName, "escape typewriter", s => EscapeTypewriterPresentationFile.Load(s));
        IntroNarrationPresentation introNarration = Resource(IntroNarrationFile.FileName, "intro narration", s => IntroNarrationFile.Read(s));
        EndingTypewriterText endingText = Resource(EndingTextDefinitions.FileName, "ending typewriter text", s => EndingTextPresentation.ReadTypewriter(s));
        TitleGradientPresentation titleGradient = Resource(TitleGradientFile.FileName, "title gradient", s => TitleGradientFile.Read(s));
        MotherBrainRainbowBeamColours motherBrainBeam = Resource(MotherBrainBeamColourFile.FileName, "Mother Brain beam colours", s => MotherBrainBeamColourFile.Read(s));
        InstalledPowerBombGlowColors powerBombGlowColors = Resource(PowerBombGlowColorFile.FileName, "Power Bomb glow colours", s => PowerBombGlowColorFile.Read(s));
        CeresRidleyGetawayBoostDelays ceresRidleyGetawayBoostDelays = Resource(CeresRidleyGetawayBoostDelayFormat.FileName, "Ceres Ridley getaway boost delays", s => CeresRidleyGetawayBoostDelayFiles.Read(s));
        return new InstalledScreenContent { ContentIdentity = Convert.ToHexString(identity.GetHashAndReset()),
            Maps = new AreaMapPresentation(areas, cycle, labels, stations, landmarks, saveMarkers, arrows), Backdrops = sceneColours.Menus, PauseSelectors = pauseSelectors, PauseReserveTanks = pauseReserveTanks, EscapeTimer = escapeTimer, GameplayHud = gameplayHud, GameOver = gameOver, GameOptions = gameOptions, FileSelect = fileSelect, EscapeTypewriter = escapeTypewriter, IntroNarration = introNarration, EndingText = endingText, TitleBackdrop = sceneColours.TitleBackdrop, TitleGradient = titleGradient, MotherBrainRainbowBeamColours = motherBrainBeam, CeresHaze = sceneColours.CeresHaze, PowerBombGlowColors = powerBombGlowColors, CeresRidleyGetawayBoostDelays = ceresRidleyGetawayBoostDelays };

        // Each installed file is read and compiled once, as installed.
        T Resource<T>(string file, string description, Func<Stream, T> compile) where T : class
        {
            byte[] bytes = File.ReadAllBytes(Path.Combine(directory, file));
            AppendFramed(bytes);
            return Compile(directory, file, description, bytes, compile);
        }

        void AppendFramed(ReadOnlySpan<byte> bytes)
        {
            Span<byte> length = stackalloc byte[sizeof(int)];
            BinaryPrimitives.WriteInt32LittleEndian(length, bytes.Length);
            identity.AppendData(length);
            identity.AppendData(bytes);
        }
    }

    /// <summary>
    /// Compiles the installed <paramref name="bytes"/> read from <paramref name="file"/>, attributing a failure to the file
    /// and retaining the codec error instead of reporting only a directory.
    /// </summary>
    private static T Compile<T>(string directory, string file, string description, byte[] bytes, Func<Stream, T> compile)
        where T : class
    {
        try
        {
            using var stream = new MemoryStream(bytes, writable: false);
            return compile(stream);
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"Invalid {description} '{Path.GetFullPath(Path.Combine(directory, file))}': {error.Message}", error);
        }
    }

    /// <summary>Reads and validates the seven station masks as distinct in-bounds row-major map cells.</summary>
    private static Dictionary<AreaId, HashSet<int>> ReadStationCells(string directory)
    {
        Dictionary<string, int[]> masks;
        try
        {
            masks = JsonAssetDocument.Read<Dictionary<string, int[]>>(
                File.ReadAllBytes(Path.Combine(directory, AreaMapCatalogFormat.StationRevealFile)), ArtworkJson.Options)
                ?? throw new InvalidDataException("Station reveal content is null.");
        }
        catch (JsonException error) { throw new InvalidDataException("Invalid station reveal content.", error); }
        if (masks.Count != AreaIds.All.Count) throw new InvalidDataException("Station reveal content requires all seven areas.");
        var stationCells = new Dictionary<AreaId, HashSet<int>>();
        foreach (AreaId area in AreaIds.All)
        {
            if (!masks.TryGetValue(AreaIdKeys.Installed.Of(area), out int[]? cells) || cells is null ||
                cells.Any(cell => (uint)cell >= AreaMapSize.WidthInMapTiles * AreaMapSize.HeightInMapTiles) ||
                cells.Distinct().Count() != cells.Length)
                throw new InvalidDataException($"Invalid or duplicate station reveal cells for {area}.");
            stationCells.Add(area, cells.ToHashSet());
        }
        return stationCells;
    }
}

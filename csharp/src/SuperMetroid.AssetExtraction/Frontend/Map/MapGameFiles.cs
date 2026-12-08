using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.Core.Map.Artwork;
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
using SuperMetroid.Core;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The map presentation's installed files: the documents the game binds, encoded as the Classic installation holds them,
/// and the content identity the game's read of them (<see cref="MapPresentationFiles.Load"/>) computes.
/// </summary>
internal sealed partial class MapGameFiles
{
    /// <summary>JSON options: indented output, for the station reveal cells.</summary>
    private static readonly JsonSerializerOptions IndentedJson = new() { WriteIndented = true };

    private MapGameFiles(IReadOnlyList<KeyValuePair<string, byte[]>> files, string contentIdentity)
    {
        Files = files;
        ContentIdentity = contentIdentity;
    }

    /// <summary>Each installed file's name and bytes.</summary>
    internal IReadOnlyList<KeyValuePair<string, byte[]>> Files { get; }

    /// <summary>
    /// The identity the game's read computes from these files: each area's map with the cells its station reveals, then each
    /// resource the game binds, framed in a fixed order.
    /// </summary>
    internal string ContentIdentity { get; }

    /// <summary>Encodes the documents the game binds.</summary>
    internal static MapGameFiles Encode(MapPresentationDocuments documents)
    {
        Ensure.NotNull(documents);
        var files = new List<KeyValuePair<string, byte[]>>();
        using var identity = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (AreaId area in AreaIds.All)
        {
            using var map = new MemoryStream();
            AreaMapPresentationFile.Write(map, documents.Areas[area]);
            byte[] bytes = map.ToArray();
            files.Add(KeyValuePair.Create(AreaMapCatalogFormat.FileName(area), bytes));
            AppendFramed(bytes);
            byte[] stationPlane = new byte[AreaMapSize.WidthInMapTiles * AreaMapSize.HeightInMapTiles];
            foreach (int cell in documents.StationCells[area]) stationPlane[cell] = 1;
            AppendFramed(stationPlane);
        }
        files.Add(KeyValuePair.Create(AreaMapCatalogFormat.StationRevealFile, JsonSerializer.SerializeToUtf8Bytes(
            AreaIds.All.ToDictionary(area => AreaIdKeys.Installed.Of(area), area => documents.StationCells[area]),
            AssetExtractionJson.Info<Dictionary<string, int[]>>(IndentedJson))));
        // Each resource below is framed into the identity in the order the game's read reads it.
        Resource(MapHighlightTimingFile.FileName, MapHighlightTimingFile.Write(documents.HighlightTiming));
        Resource(SceneColourFiles.FileName, SceneColourFiles.Write(documents.SceneColours));
        Resource(WorldMapLabelFormat.FileName, Streamed(json => WorldMapLabelFile.Write(json, documents.Labels)));
        Resource(MapStationLayoutFormat.FileName, Streamed(json => MapStationLayoutFile.Write(json, documents.Stations)));
        Resource(MapLandmarkFormat.FileName, Streamed(json => MapLandmarkFile.Write(json, documents.Landmarks)));
        Resource(MapSaveMarkerFormat.FileName, Streamed(json => MapSaveMarkerFile.Write(json, documents.SaveMarkers)));
        Resource(MapArrowFormat.FileName, Streamed(json => MapArrowFile.Write(json, documents.Arrows)));
        Resource(PauseSelectorFormat.FileName, PauseSelectorLayoutFile.Write(documents.PauseSelectorLayout));
        Resource(PauseReserveTankFormat.FileName, PauseReserveTankLayoutFile.Write(documents.PauseReserveTankLayout));
        Resource(EscapeTimerLayoutDefinitions.FileName, Streamed(json => EscapeTimerPresentationExtractor.Write(json, documents.EscapeTimer)));
        Resource(GameplayHudDocumentDefinitions.FileName, GameplayHudLayoutFile.Write(documents.GameplayHudLayout));
        Resource(GameOverPresentationFormat.FileName, GameOverLayoutFile.Write(documents.GameOverLayout));
        Resource(GameOptionsPresentationFormat.FileName, GameOptionsLayoutFile.Write(documents.GameOptionsLayout));
        Resource(FileSelectPresentationFormat.FileName, Streamed(json => FileSelectSourcePresentation.Write(json, documents.FileSelect.Layout)));
        Resource(EscapeTypewriterDocumentDefinitions.FileName, Streamed(json => EscapeTypewriterExtractor.Write(json, documents.EscapeTypewriter)));
        Resource(IntroNarrationFile.FileName, Streamed(json => IntroNarrationFile.Write(json, documents.IntroNarration)));
        Resource(EndingTextDefinitions.FileName, EndingTextPresentation.WriteTypewriter(documents.EndingTypewriter));
        Resource(TitleGradientFile.FileName, Streamed(json => TitleGradientFile.Write(json, documents.TitleGradient)));
        Resource(MotherBrainBeamColourFile.FileName, MotherBrainBeamColourFile.Write(documents.MotherBrainBeam));
        Resource(PowerBombGlowColorFile.FileName, PowerBombGlowColorFile.Write(documents.PowerBombGlow));
        Resource(CeresRidleyGetawayBoostDelayFormat.FileName, CeresRidleyGetawayBoostDelayFiles.Write(documents.CeresRidleyGetawayBoostDelays));
        return new MapGameFiles(files, Convert.ToHexString(identity.GetHashAndReset()));

        void Resource(string name, byte[] bytes)
        {
            files.Add(KeyValuePair.Create(name, bytes));
            AppendFramed(bytes);
        }

        void AppendFramed(ReadOnlySpan<byte> bytes)
        {
            Span<byte> length = stackalloc byte[sizeof(int)];
            BinaryPrimitives.WriteInt32LittleEndian(length, bytes.Length);
            identity.AppendData(length);
            identity.AppendData(bytes);
        }
    }

    /// <summary>The bytes a writer puts on a stream.</summary>
    private static byte[] Streamed(Action<Stream> write)
    {
        using var stream = new MemoryStream();
        write(stream);
        return stream.ToArray();
    }

    /// <summary>Writes every file into fresh staging, creating each anew so no existing file is overwritten.</summary>
    internal void Write(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        Directory.CreateDirectory(directory);
        foreach ((string name, byte[] bytes) in Files)
        {
            using var file = new FileStream(Path.Combine(directory, name), FileMode.CreateNew, FileAccess.Write);
            file.Write(bytes);
        }
    }
}

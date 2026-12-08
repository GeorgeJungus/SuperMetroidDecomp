using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>Four editable 3x2 Samus-eye BG2 rectangles; blink timing stays in code.</summary>
public sealed partial class IntroEyeTilemapPresentation
{
    /// <summary>The four installed 3-by-2 eye patches, each its six row-major tiles, by the look it shows.</summary>
    internal readonly Dictionary<IntroEyeFrame, BackgroundTile[]> frames;

    /// <summary>Retains the four installed eye rectangles as loaded.</summary>
    private IntroEyeTilemapPresentation(Dictionary<IntroEyeFrame, BackgroundTile[]> frames) => this.frames = frames;

    /// <summary>Gets the six tiles of the eye drawing that shows <paramref name="eye"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="eye"/> is no eye drawing.</exception>
    internal ReadOnlySpan<BackgroundTile> FrameTiles(IntroEyeFrame eye) =>
        frames.TryGetValue(eye, out BackgroundTile[]? tiles) ? tiles : throw new ArgumentOutOfRangeException(nameof(eye));

    /// <summary>Loads and validates the four ordered Samus portrait eye rectangles.</summary>
    internal static IntroEyeTilemapPresentation Compile(IntroEyeTilemapDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != IntroEyeTilemapFormat.Version ||
            document.Frames is not { Length: IntroEyeTilemapFormat.FrameCount })
            throw new InvalidDataException("Opening eye tilemap requires four ordered frames.");

        // Each installed drawing names the eye it shows by its stable ID.
        var frames = new Dictionary<IntroEyeFrame, BackgroundTile[]>();
        foreach (IntroEyeTilemapFrame? source in document.Frames)
        {
            if (source is null || source.Cells is not { Length: IntroEyeTilemapFormat.CellsPerFrame } ||
                IntroEyeTilemapFormat.Eyes.Where(eye => IntroEyeTilemapFormat.FrameId(eye) == source.Id).ToArray() is not [IntroEyeFrame frame] ||
                frames.ContainsKey(frame))
                throw new InvalidDataException($"Opening eye drawing {source?.Id} needs the stable ID of an eye not already drawn, and six cells.");
            var tiles = new BackgroundTile[IntroEyeTilemapFormat.CellsPerFrame];
            frames.Add(frame, tiles);
            for (int cellIndex = 0; cellIndex < tiles.Length; cellIndex++)
            {
                tiles[cellIndex] = source.Cells[cellIndex].Placement($"Opening eye frame {frame} cell {cellIndex}");
            }
        }
        if (IntroEyeTilemapFormat.Eyes.Any(eye => !frames.ContainsKey(eye)))
            throw new InvalidDataException("Opening eye tilemap requires a drawing of every eye.");
        return new IntroEyeTilemapPresentation(frames);
    }
}

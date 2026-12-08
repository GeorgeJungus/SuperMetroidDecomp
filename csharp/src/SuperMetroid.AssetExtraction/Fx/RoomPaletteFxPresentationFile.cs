using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.AssetExtraction.Fx.PaletteFx;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>Reads and writes the installed room palette-effect colour document.</summary>
public static partial class RoomPaletteFxPresentationFile
{
    /// <summary>Validates the installed palette-FX frames and keeps every RGB5 colour as installed, by the record colour it is.</summary>
    /// <param name="document">The document.</param>
    /// <returns>A color source holding the complete installed colour set.</returns>
    /// <exception cref="InvalidDataException">The schema version, required frame geometry, or a color component is invalid.</exception>
    internal static RoomPaletteFxPresentation Compile(RoomPaletteFxPresentationDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != RoomPaletteFxPresentationFormat.Version)
        {
            throw new InvalidDataException(
                $"Room palette-FX presentation requires version " +
                $"{RoomPaletteFxPresentationFormat.Version}.");
        }

        var colors = new Dictionary<PaletteFxColorKey, RgbColor>();
        if (document.Programs is null || document.Programs.Count != RoomPaletteFxPrograms.All.Count)
            throw new InvalidDataException($"Room palette-FX presentation requires exactly {RoomPaletteFxPrograms.All.Count} colour programs.");
        foreach (RoomPaletteFxProgram program in RoomPaletteFxPrograms.All)
        {
            document.Programs.TryGetValue(program.Key, out PaletteRgb5[][]? frames);
            foreach (RoomPaletteFxRun run in program.Runs)
                ValidateAndCompile(run.Owner, frames, run.Frames, colors);
        }
        return new RoomPaletteFxPresentation(colors);
    }

    /// <summary>Validates one color family's frame geometry and stores each RGB5 sample by its record color.</summary>
    private static void ValidateAndCompile(
        string owner,
        PaletteRgb5[][]? frames,
        PaletteFxColorFrames colorFrames,
        Dictionary<PaletteFxColorKey, RgbColor> destination)
    {
        int frameCount = colorFrames.FrameCount;
        int colorCount = colorFrames.ColorsPerFrame;
        if (frames is null || frames.Length != frameCount)
        {
            throw new InvalidDataException(
                $"Room palette-FX {owner} requires exactly {frameCount} frames.");
        }

        for (int frame = 0; frame < frames.Length; frame++)
        {
            PaletteRgb5[]? frameColors = frames[frame];
            if (frameColors is null || frameColors.Length != colorCount)
            {
                throw new InvalidDataException(
                    $"Room palette-FX {owner} frame {frame} requires exactly " +
                    $"{colorCount} colors.");
            }

            for (int index = 0; index < frameColors.Length; index++)
            {
                PaletteRgb5? color = frameColors[index];
                if (color is null || (uint)color.Red > 31 || (uint)color.Green > 31 ||
                    (uint)color.Blue > 31)
                {
                    throw new InvalidDataException(
                        $"Room palette-FX {owner} frame {frame} color {index} " +
                        "requires RGB components from 0 to 31.");
                }

                destination.Add(
                    colorFrames.Color(frame, index),
                    color.ToRgbColor());
            }
        }
    }
}

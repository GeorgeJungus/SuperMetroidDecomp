using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Enemies.WorkRobots;
using SuperMetroid.AssetExtraction.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Reads and writes the installed Work Robot palette cycle document.</summary>
public static partial class WorkRobotPaletteCycleFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static WorkRobotPaletteCycle Compile(WorkRobotPaletteCycleDocument document)
    {
        if (document.Version != WorkRobotPaletteCycleFormat.Version ||
            document.Frames is null ||
            document.Frames.Length != WorkRobotGlowAnimations.Cycle.Count)
            throw new InvalidDataException("Work Robot palette cycle requires six version-one frames.");

        var compiled = new RgbColor[WorkRobotGlowAnimations.Cycle.Count][];
        for (int frame = 0; frame < compiled.Length; frame++)
        {
            PaletteRgb5[]? source = document.Frames[frame];
            if (source is null || source.Length != WorkRobotPaletteDefinitions.ColorCount)
                throw new InvalidDataException($"Work Robot palette frame {frame} requires four RGB5 colors.");
            compiled[frame] = new RgbColor[source.Length];
            for (int color = 0; color < source.Length; color++)
            {
                PaletteRgb5? rgb = source[color];
                if (rgb is null || (uint)rgb.Red > 31 || (uint)rgb.Green > 31 ||
                    (uint)rgb.Blue > 31)
                    throw new InvalidDataException(
                        $"Work Robot palette frame {frame} color {color} requires RGB5 channels 0..31.");
                compiled[frame][color] = rgb.ToRgbColor();
            }
        }
        return new WorkRobotPaletteCycle(new InstalledColourRows(compiled, WorkRobotGlowAnimations.Cycle.Count,
            WorkRobotPaletteDefinitions.ColorCount, "Work Robot palette cycle"));
    }
}

using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed Samus charge colour document.</summary>
public static partial class SamusChargeColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static InstalledSamusChargeColors Compile(SamusChargeColorDocument document)
    {
        if (document.Version != SamusChargeColorFormat.Version)
            throw new InvalidDataException("Samus charge colors require the supported version.");
        return new(CompileCharge(document.ChargedBeam, "charged beam"),
            CompileCharge(document.PseudoScrew, "pseudo-Screw"),
            CompileHyper(document.HyperShot));
    }

    /// <summary>Requires every suit, each keyed by its name, and six complete RGB5 rows per suit before building the charge or pseudo-Screw view.</summary>
    private static Dictionary<SamusSuit, RgbColor[][]> CompileCharge(Dictionary<string, PaletteRgb5[][]>? source, string name)
    {
        if (source is null || source.Count != SamusSuitListLayout.Order.Length)
            throw new InvalidDataException($"{name} requires three suits, each keyed by its name.");
        var result = new Dictionary<SamusSuit, RgbColor[][]>();
        foreach (SamusSuit suit in SamusSuitListLayout.Order)
        {
            PaletteRgb5[][]? phases = source.TryGetValue(SamusSuitKeys.Installed.Of(suit), out PaletteRgb5[][]? held) ? held : null;
            if (phases is null || phases.Length != SamusChargeColorFormat.PhasesPerSuit)
                throw new InvalidDataException($"{name} suit {suit} requires six phases.");
            result[suit] = new RgbColor[phases.Length][];
            for (int phase = 0; phase < phases.Length; phase++)
                result[suit][phase] = CompileColors(phases[phase],
                    $"{name} suit {suit}, phase {phase}");
        }
        return result;
    }

    /// <summary>Reads the reverse Hyper-shot playback view into full-body cycle order.</summary>
    /// <remarks>Shot playback reverses the full-body cycle. Inputs remain asset-local: edits to the
    /// shot asset do not alter the separately supplied full-body cycle.</remarks>
    private static InstalledSamusHyperBeamColors CompileHyper(PaletteRgb5[][]? source)
    {
        if (source is null || source.Length != SamusChargeColorFormat.HyperFrameCount)
            throw new InvalidDataException("Hyper shot requires ten frames.");
        var cycleOrder = new PaletteRgb5[source.Length][];
        for (int frame = 0; frame < source.Length; frame++)
            cycleOrder[source.Length - 1 - frame] = source[frame];
        return SamusHyperBeamColorFile.FromFrames(cycleOrder);
    }

    /// <summary>Requires all sixteen palette slots and five-bit RGB channels before packing a row as BGR555.</summary>
    private static RgbColor[] CompileColors(PaletteRgb5[]? source, string name)
    {
        if (source is null || source.Length != SamusChargeColorFormat.ColorsPerPalette)
            throw new InvalidDataException($"{name} requires sixteen colors.");
        var result = new RgbColor[source.Length];
        for (int index = 0; index < source.Length; index++)
        {
            PaletteRgb5? rgb = source[index];
            if (rgb is null || (uint)rgb.Red > 31 || (uint)rgb.Green > 31 ||
                (uint)rgb.Blue > 31)
                throw new InvalidDataException($"{name} color {index} requires RGB5 channels 0..31.");
            result[index] = rgb.ToRgbColor();
        }
        return result;
    }
}

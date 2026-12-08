using SuperMetroid.Core.Progression;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed ordinary beam palette document.</summary>
/// <remarks>
/// The cartridge's stock beam colours are five contiguous sixteen-word little-endian BGR555 runs: Power, Ice, Wave,
/// Plasma and Spazer. Run <c>r = 0..4</c>, colour <c>c = 0..15</c> is at offset <c>32*r + 2*c</c> from the first; the
/// twelve beam combinations select runs through the beam palette pointer table. All 80 words match the original data.
/// Every run begins 14336, 32767; Power, Wave, Plasma and Spazer have six zero words at colour indices 9..14, while Ice
/// has none. The palette load copies exactly sixteen colours from the selected pointer; out-of-range beam selections are
/// physical pointer-table reads, not extra colour runs.
/// </remarks>
public static partial class BeamPaletteFile
{
    /// <summary>Twelve legal beam-combination pointers precede the palette data: one palette per retail combination.</summary>
    public const int SelectionCount = 12;

    /// <summary>Supported revision of the beam-palette JSON schema: the twelve retail selections and the Chainsaw's.</summary>
    public const int Version = 2;

    /// <summary>
    /// The selections the document holds: the twelve retail combinations, then the Chainsaw beam's (Spazer, Plasma and
    /// Wave, $0D), whose palette the cartridge reads through the pointer table past its end (<see cref="BeamPaletteExtractor"/>).
    /// </summary>
    public static IReadOnlyList<SamusBeamCombination> Selections { get; } =
        [.. BeamTileAtlasDefinitions.Equippable, SuperMetroid.Core.Samus.Projectiles.ChainsawBeamGraphicsDefinitions.Selection];

    /// <summary>Returns the canonical JSON key for an ordinary beam combination: the combination's written-out installed key.</summary>
    /// <param name="selection">A selection the document holds (<see cref="Selections"/>).</param>
    /// <returns><c>beam-{key}</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The document holds no palette for the selection.</exception>
    public static string Key(SamusBeamCombination selection)
    {
        if (!Selections.Contains(selection)) throw new ArgumentOutOfRangeException(nameof(selection), selection, "Beam palettes cover the retail combinations and the Chainsaw's only.");
        return $"beam-{SamusBeamCombinationKeys.Installed.Of(selection)}";
    }

    /// <summary>Validates and compiles every selection's palette <paramref name="document"/> holds.</summary>
    /// <exception cref="InvalidDataException">The version, a selection or a colour is invalid.</exception>
    internal static InstalledBeamPalettes Compile(BeamPaletteDocument document)
    {
        if (document.Version != Version || document.Palettes is null ||
            document.Palettes.Count != Selections.Count)
            throw new InvalidDataException($"Beam palettes require version {Version} and all {Selections.Count} selections.");
        var compiled = new Dictionary<SamusBeamCombination, RgbColor[]>();
        foreach (SamusBeamCombination selection in Selections)
        {
            if (!document.Palettes.TryGetValue(BeamPaletteFile.Key(selection), out var colors) ||
                colors is null || colors.Length != BeamPaletteDefinitions.ColorCount)
                throw new InvalidDataException($"Missing or incomplete beam palette {selection}.");
            compiled[selection] = new RgbColor[colors.Length];
            for (int i = 0; i < colors.Length; i++)
            {
                var color = colors[i];
                if (color is null || (uint)color.Red > 31 || (uint)color.Green > 31 || (uint)color.Blue > 31)
                    throw new InvalidDataException("Beam colors require RGB components from zero through 31.");
                compiled[selection][i] = color.ToRgbColor();
            }
        }
        return new InstalledBeamPalettes(compiled);
    }
}

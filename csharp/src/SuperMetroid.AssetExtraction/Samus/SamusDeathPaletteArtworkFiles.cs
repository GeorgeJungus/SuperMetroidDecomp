using SuperMetroid.Core.Samus.Death;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Decodes Samus's fatal-damage colours (#1637): her suited and suitless death colours only pre-colour her death shades, so
/// they are never installed; what the game itself works with, the death step each explosion frame shows and the colour the room whitens to at each whiteout step, is installed
/// by purpose in the death-step document, which the player edits in place.
/// </summary>
public static partial class SamusDeathPaletteArtworkFiles
{
    /// <summary>Installed JSON filename for the explosion's death steps and the whiteout colours, named by purpose.</summary>
    public const string StepFileName = "samus-death-steps.json";
    /// <summary>
    /// Schema revision of the installed death-step document: 2 installs the death steps by purpose (#1637), and 3 writes each
    /// whiteout colour as <c>#rrggbb</c> (#2564).
    /// </summary>
    internal const int StepFormatVersion = 4;
    /// <summary>Strict camel-case JSON settings for the colour artwork and the death steps.</summary>
    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        TypeInfoResolver = InstalledDocumentElements.Resolver,
        WriteIndented = true,
    };

    /// <summary>
    /// Decodes three ten-row suited families, ten suitless rows, twenty-two whiteout shades, and nine explosion death steps
    /// from bank $9B. Suited order is Power, Varia, Gravity.
    /// </summary>
    internal static InstalledSamusDeathPalettes Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        Dictionary<string, RgbColor[][]> suited = SamusSuitListLayout.BySuit(suit =>
        {
            var steps = new RgbColor[SamusShadeDefinitions.Death.ExplosionShadeCount][];
            for (int palette = 0; palette < steps.Length; palette++)
            {
                steps[palette] = ReadPalette(bus, SuitedAddress(bus, SamusSuitListLayout.Order[suit], palette));
            }
            return steps;
        });
        var suitless = new RgbColor[SamusShadeDefinitions.Death.ExplosionShadeCount][];
        for (int palette = 0; palette < suitless.Length; palette++)
        {
            suitless[palette] = ReadPalette(bus, SuitlessAddress(bus, palette));
        }
        var whiteout = new RgbColor[SamusShadeDefinitions.Death.WhiteoutShadeCount];
        for (int shade = 0; shade < whiteout.Length; shade++)
            whiteout[shade] = Color(bus.ReadCartridgeWord(WhiteoutAddress(shade)));
        // The cartridge's explosion records follow the explosion's pictures in the order its animation shows them.
        var selectors = new Dictionary<SamusDeathExplosionFrame, int>();
        for (int record = 0; record < SamusDeathSheetDefinitions.Explosion.Count; record++)
        {
            SamusDeathExplosionFrame frame = SamusDeathSheetDefinitions.Explosion[record];
            int selector = bus.ReadCartridgeByte(SamusSourceDefinitions.DeathExplosionTimingAndPaletteIndices.Value + record * 2 + 1);
            if (selectors.TryGetValue(frame, out int known) && known != selector)
                throw new InvalidDataException($"Samus's death explosion shows its {frame} picture in two death steps.");
            selectors[frame] = selector;
        }
        return new InstalledSamusDeathPalettes(
            SamusSuitListLayout.Order.ToDictionary(suit => suit, suit => suited.TryGetValue(SamusSuitKeys.Installed.Of(suit), out RgbColor[][]? steps)
                ? steps : throw new InvalidDataException($"The cartridge's death colours lack the {suit} suit.")),
            suitless, whiteout, selectors);
    }

    /// <summary>The colour of one of the cartridge's colour words, which must be a fifteen-bit colour.</summary>
    private static RgbColor Color(ushort word) =>
        RgbColor.IsColorWord(word) ? RgbColor.FromWord(word)
            : throw new InvalidDataException($"Samus death-palette color ${word:X4} sets bit 15.");

    /// <summary>Decodes all colors in one native sixteen-entry death palette row.</summary>
    private static RgbColor[] ReadPalette(ISnesAddressSpace bus, int address)
    {
        var colors = new RgbColor[InstalledSamusDeathPalettes.ColorCount];
        for (int color = 0; color < colors.Length; color++)
            colors[color] = Color(bus.ReadCartridgeWord(SamusSourceDefinitions.PaletteBank.Value |
                unchecked((ushort)(address + color * sizeof(ushort)))));
        return colors;
    }

    /// <summary>
    /// Where the cartridge holds <paramref name="suit"/>'s colours at death step <paramref name="step"/> in bank $9B, its
    /// colour zero's word, named by the suit's list of step pointers.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The suit is none Samus wears, or the step is past the death's.</exception>
    internal static int SuitedAddress(ISnesAddressSpace bus, SamusSuit suit, int step)
    {
        Ensure.NotNull(bus);
        int place = SamusSuitListLayout.Order.IndexOf(suit);
        if (place < 0)
            throw new ArgumentOutOfRangeException(nameof(suit), suit, "Samus has no such suit.");
        if ((uint)step >= SamusShadeDefinitions.Death.ExplosionShadeCount)
            throw new ArgumentOutOfRangeException(nameof(step));
        return SamusSourceDefinitions.PaletteBank.Value | bus.ReadCartridgeWord(SamusSourceDefinitions.SuitPointers.Value +
            place * SamusShadeDefinitions.Death.ExplosionShadeCount * sizeof(ushort) + step * sizeof(ushort));
    }

    /// <summary>Where the cartridge holds her suitless body's colours at death step <paramref name="step"/> in bank $9B.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/> is past the death's steps.</exception>
    internal static int SuitlessAddress(ISnesAddressSpace bus, int step)
    {
        Ensure.NotNull(bus);
        if ((uint)step >= SamusShadeDefinitions.Death.ExplosionShadeCount)
            throw new ArgumentOutOfRangeException(nameof(step));
        return SamusSourceDefinitions.PaletteBank.Value |
            bus.ReadCartridgeWord(SamusSourceDefinitions.SuitlessPointers.Value + step * sizeof(ushort));
    }

    /// <summary>Where the cartridge holds the colour of whiteout step <paramref name="step"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/> is past the whiteout's steps.</exception>
    internal static int WhiteoutAddress(int step) => (uint)step < SamusShadeDefinitions.Death.WhiteoutShadeCount
        ? SamusSourceDefinitions.DeathWhiteoutShades.Value + step * sizeof(ushort)
        : throw new ArgumentOutOfRangeException(nameof(step));

    /// <summary>
    /// The installed death steps by purpose: the death step each explosion frame shows her suit and suitless body in, and the
    /// colour the room and every other sprite whiten to at each whiteout step, written as <c>#rrggbb</c> (#2564).
    /// </summary>
    internal sealed partial record StepDocument(int Version, Dictionary<string, int> ExplosionSteps, string[] Whiteout);
}

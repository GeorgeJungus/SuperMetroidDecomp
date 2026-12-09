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
                int pointer = bus.ReadCartridgeWord((SamusSourceDefinitions.SuitPointers.Value +
                    suit * SamusShadeDefinitions.Death.ExplosionShadeCount * sizeof(ushort) +
                    palette * sizeof(ushort)));
                steps[palette] = ReadPalette(bus, pointer);
            }
            return steps;
        });
        var suitless = new RgbColor[SamusShadeDefinitions.Death.ExplosionShadeCount][];
        for (int palette = 0; palette < suitless.Length; palette++)
        {
            int pointer = bus.ReadCartridgeWord((SamusSourceDefinitions.SuitlessPointers.Value + palette * sizeof(ushort)));
            suitless[palette] = ReadPalette(bus, pointer);
        }
        var whiteout = new RgbColor[SamusShadeDefinitions.Death.WhiteoutShadeCount];
        for (int shade = 0; shade < whiteout.Length; shade++)
            whiteout[shade] = Color(bus.ReadCartridgeWord((SamusSourceDefinitions.DeathWhiteoutShades.Value + shade * sizeof(ushort))));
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
    private static RgbColor[] ReadPalette(ISnesAddressSpace bus, int pointer)
    {
        var colors = new RgbColor[InstalledSamusDeathPalettes.ColorCount];
        for (int color = 0; color < colors.Length; color++)
            colors[color] = Color(bus.ReadCartridgeWord((SamusSourceDefinitions.PaletteBank.Value |
                unchecked((ushort)(pointer + color * sizeof(ushort))))));
        return colors;
    }
}

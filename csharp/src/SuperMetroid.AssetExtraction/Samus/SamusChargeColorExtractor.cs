using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Exports charge-body and Hyper-shot colors in native playback order.</summary>
public static partial class SamusChargeColorExtractor
{
    /// <summary>Exports charged-beam and pseudo-Screw body palettes by suit, plus Hyper-shot flash palettes in native playback order.</summary>
    /// <param name="bus">Non-null import-capable cartridge source for bank-$91 suit/phase pointer lists and their bank-$9B sixteen-color payloads.</param>
    /// <returns>A new UTF-8 JSON buffer with three suits, six phases per charge/pseudo-Screw family, and ten Hyper-shot frames; all colors use RGB5 channels 0..31.</returns>
    /// <remarks>Suit order is Power, Varia, Gravity. Hyper-shot pointers are read in descending table-offset order $14..$02, not ascending source order. Full palette rows include color zero; bit 15 is not represented. Charge thresholds, phase cadence, and projectile behavior are not exported.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="bus"/> lacks cartridge import access.</exception>
    internal static SamusChargeColorDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        Dictionary<string, PaletteRgb5[][]> charged = SamusSuitListLayout.BySuit(place => ReadSixPhaseList(SamusChargeKind.ChargedBeam, place));
        Dictionary<string, PaletteRgb5[][]> pseudo = SamusSuitListLayout.BySuit(place => ReadSixPhaseList(SamusChargeKind.PseudoScrew, place));
        var hyper = new PaletteRgb5[SamusChargeColorFormat.HyperFrameCount][];
        for (int frame = 0; frame < hyper.Length; frame++)
            hyper[frame] = ReadColors(HyperShotAddress(bus, frame));
        return new SamusChargeColorDocument
        {
            Version = SamusChargeColorFormat.Version,
            ChargedBeam = charged,
            PseudoScrew = pseudo,
            HyperShot = hyper,
        };

        PaletteRgb5[][] ReadSixPhaseList(SamusChargeKind kind, int place)
        {
            var phases = new PaletteRgb5[SamusChargeColorFormat.PhasesPerSuit][];
            for (int phase = 0; phase < phases.Length; phase++)
                phases[phase] = ReadColors(Address(bus, new SamusChargeShade(kind, SamusSuitListLayout.Order[place], phase)));
            return phases;
        }

        PaletteRgb5[] ReadColors(int address)
        {
            byte[] source = RomDataReader.ReadFixedBank(bus, address,
                SamusChargeColorFormat.ColorsPerPalette * sizeof(ushort));
            var result = new PaletteRgb5[SamusChargeColorFormat.ColorsPerPalette];
            for (int index = 0; index < result.Length; index++)
            {
                int word = LittleEndianBytes.Word(source[index * 2], source[index * 2 + 1]);
                result[index] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(word));
            }
            return result;
        }
    }

    /// <summary>
    /// Where the cartridge holds <paramref name="palette"/>'s colours, its colour zero's word: the suit's list of six phase
    /// pointers in bank $91, named by the family's table, and the phase's pointer in it into bank $9B.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The palette names no charge family, no suit Samus wears or no phase.</exception>
    internal static int Address(ISnesAddressSpace bus, SamusChargeShade palette)
    {
        Ensure.NotNull(bus);
        int top = palette.Kind switch
        {
            SamusChargeKind.ChargedBeam => SamusSourceDefinitions.BeamChargePointers.Value,
            SamusChargeKind.PseudoScrew => SamusSourceDefinitions.PseudoScrewPointers.Value,
            _ => throw new ArgumentOutOfRangeException(nameof(palette), palette, "No such charge family."),
        };
        int place = SamusSuitListLayout.Order.IndexOf(palette.Suit);
        if (place < 0)
            throw new ArgumentOutOfRangeException(nameof(palette), palette, "Samus has no such suit.");
        if ((uint)palette.Step >= SamusChargeColorFormat.PhasesPerSuit)
            throw new ArgumentOutOfRangeException(nameof(palette), palette, "No such charge phase.");
        int list = RomDataReader.ReadWordFixedBank(bus, top + place * sizeof(ushort));
        int pointer = RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.PoseBank.Value | (list + palette.Step * sizeof(ushort)));
        return SamusSourceDefinitions.PaletteBank.Value | pointer;
    }

    /// <summary>
    /// Where the cartridge holds the Hyper shot's flash colours shown at <paramref name="frame"/>, its colour zero's word: the
    /// list is read backward from its last pointer, skipping the padding word before its first.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="frame"/> is past the flash's frames.</exception>
    internal static int HyperShotAddress(ISnesAddressSpace bus, int frame)
    {
        Ensure.NotNull(bus);
        if ((uint)frame >= SamusChargeColorFormat.HyperFrameCount)
            throw new ArgumentOutOfRangeException(nameof(frame));
        int tableOffset = (SamusChargeColorFormat.HyperFrameCount - frame) * sizeof(ushort);
        return SamusSourceDefinitions.PaletteBank.Value |
            RomDataReader.ReadWordFixedBank(bus, SamusSourceDefinitions.HyperBeamShotPointers.Value + tableOffset);
    }

    /// <summary>The cartridge's catalog, decoded in memory.</summary>
    internal static InstalledSamusChargeColors Decode(ISnesAddressSpace bus) => SamusChargeColorFile.Compile(Document(bus));
}

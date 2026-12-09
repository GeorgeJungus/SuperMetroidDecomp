using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Exports the four cartridge-authored full-body palette cycles without their timing rules.</summary>
public static partial class SamusFullBodyCycleColorExtractor
{
    /// <summary>Exports Speed Booster, Screw Attack, stored-shine, and active-Shinespark full-body color families without their state/timing rules.</summary>
    /// <param name="bus">Non-null import-capable cartridge source for bank-$9B palette rows selected by compiled family/suit/shade pointers.</param>
    /// <returns>A new UTF-8 JSON buffer with four families, three suits per family, four shades per suit, and sixteen RGB5 colors per shade.</returns>
    /// <remarks>Suits are ordered Power, Varia, Gravity; colors retain complete row order including transparent color zero, with channels 0..31 and bit 15 omitted. Extracted shades are artwork selections, not a replacement for native playback cadence.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="bus"/> lacks cartridge import access.</exception>
    internal static SamusFullBodyCycleColorDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new SamusFullBodyCycleColorDocument
        {
            Version = SamusFullBodyCycleColorFormat.Version,
            SpeedBooster = ReadFamily(SamusFullBodyCycleFamily.SpeedBooster),
            ScrewAttack = ReadFamily(SamusFullBodyCycleFamily.ScrewAttack),
            StoredShine = ReadFamily(SamusFullBodyCycleFamily.StoredShine),
            ActiveShinespark = ReadFamily(SamusFullBodyCycleFamily.ActiveShinespark),
        };

        Dictionary<string, PaletteRgb5[][]> ReadFamily(SamusFullBodyCycleFamily family) => SamusSuitListLayout.BySuit(suit =>
            {
                var shades = new PaletteRgb5[SamusFullBodyCycleColorFormat.ShadesPerSuit][];
                for (int shade = 0; shade < shades.Length; shade++)
                {
                    byte[] source = RomDataReader.ReadFixedBank(bus,
                        Address(new SamusFullBodyCycleShade(family, SamusSuitListLayout.Order[suit], shade)),
                        SamusFullBodyCycleColorFormat.ColorsPerPalette * sizeof(ushort));
                    var colors = new PaletteRgb5[SamusFullBodyCycleColorFormat.ColorsPerPalette];
                    for (int index = 0; index < colors.Length; index++)
                    {
                        int word = LittleEndianBytes.Word(source[index * 2], source[index * 2 + 1]);
                        colors[index] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(word));
                    }
                    shades[shade] = colors;
                }
                return shades;
            });
    }

    /// <summary>
    /// Where the cartridge holds <paramref name="palette"/>'s colours in bank $9B, its colour zero's word: its family's first
    /// shade, then a suit's and a shade's stride on from it.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The palette names no family, no suit Samus wears or no shade.</exception>
    internal static int Address(SamusFullBodyCycleShade palette)
    {
        int place = SamusSuitListLayout.Order.IndexOf(palette.Suit);
        if (place < 0)
            throw new ArgumentOutOfRangeException(nameof(palette), palette, "Samus has no such suit.");
        if ((uint)palette.Shade >= SamusFullBodyCycleColorFormat.ShadesPerSuit)
            throw new ArgumentOutOfRangeException(nameof(palette), palette, "No such cycle shade.");
        int pointer = checked((ushort)(palette.Family switch
        {
            SamusFullBodyCycleFamily.SpeedBooster => SamusSourceDefinitions.SpeedBoosterCyclePalettes,
            SamusFullBodyCycleFamily.StoredShine => SamusSourceDefinitions.StoredShineCyclePalettes,
            SamusFullBodyCycleFamily.ActiveShinespark => SamusSourceDefinitions.ActiveShinesparkCyclePalettes,
            SamusFullBodyCycleFamily.ScrewAttack => SamusSourceDefinitions.ScrewAttackCyclePalettes,
            _ => throw new ArgumentOutOfRangeException(nameof(palette), palette, "No such cycle family."),
        } + place * SamusSourceDefinitions.CyclePaletteSuitStride + palette.Shade * SamusSourceDefinitions.CyclePaletteShadeStride));
        return SamusSourceDefinitions.PaletteBank.Value | pointer;
    }

    /// <summary>The cartridge's catalog, decoded in memory.</summary>
    internal static InstalledSamusFullBodyCycleColors Decode(ISnesAddressSpace bus) => SamusFullBodyCycleColorFile.Compile(Document(bus));
}

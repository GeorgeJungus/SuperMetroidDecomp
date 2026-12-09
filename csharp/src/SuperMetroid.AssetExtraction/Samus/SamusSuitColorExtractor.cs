using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Exports the three ordinary suit palettes; selection and palette timing stay compiled.</summary>
public static partial class SamusSuitColorExtractor
{
    /// <summary>Exports the ordinary Power, Varia, and Gravity suit OBJ palette rows, not suit-up effects or transient palette cycles.</summary>
    /// <param name="bus">Non-null import-capable cartridge source for $9B:9400, $9B:9520, and $9B:9800 respectively.</param>
    /// <returns>A new UTF-8 JSON buffer with three named sixteen-color arrays including color zero; each RGB5 channel is 0..31.</returns>
    /// <remarks>Only lower-fifteen-bit color channels are represented. Equipped-suit priority, CGRAM installation, and palette timing remain runtime mechanics.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="bus"/> lacks cartridge import access.</exception>
    internal static SamusSuitColorDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new SamusSuitColorDocument
        {
            Version = SamusSuitColorFile.Version,
            Power = Read(Address(SamusSuit.Power)),
            Varia = Read(Address(SamusSuit.Varia)),
            Gravity = Read(Address(SamusSuit.Gravity)),
        };

        PaletteRgb5[] Read(int address)
        {
            byte[] source = RomDataReader.ReadFixedBank(bus, address,
                SamusSuitColorFormat.ColorsPerSuit * sizeof(ushort));
            var result = new PaletteRgb5[SamusSuitColorFormat.ColorsPerSuit];
            for (int index = 0; index < result.Length; index++)
            {
                int color = LittleEndianBytes.Word(source[index * 2], source[index * 2 + 1]);
                result[index] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(color));
            }
            return result;
        }
    }

    /// <summary>Where the cartridge holds <paramref name="suit"/>'s ordinary palette: its colour zero's word.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="suit"/> is no suit Samus wears.</exception>
    internal static int Address(SamusSuit suit) => suit switch
    {
        SamusSuit.Power => SamusSourceDefinitions.PowerSuitPalette.Value,
        SamusSuit.Varia => SamusSourceDefinitions.VariaSuitPalette.Value,
        SamusSuit.Gravity => SamusSourceDefinitions.GravitySuitPalette.Value,
        _ => throw new ArgumentOutOfRangeException(nameof(suit), suit, "Samus has no such suit."),
    };

    /// <summary>The cartridge's catalog, decoded in memory.</summary>
    internal static InstalledSamusSuitColors Decode(ISnesAddressSpace bus) => SamusSuitColorFile.Compile(Document(bus));
}

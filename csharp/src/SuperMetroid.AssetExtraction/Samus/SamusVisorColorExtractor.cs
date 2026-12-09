using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Exports authored visor RGB5 colors without exposing their phase selectors.</summary>
public static partial class SamusVisorColorExtractor
{
    /// <summary>Exports the six consecutive authored visor colors at $9B:A3C0 used by normal-room animation and X-ray Scope presentation.</summary>
    /// <param name="bus">Non-null import-capable cartridge source for the twelve-byte visor color band.</param>
    /// <returns>A new UTF-8 JSON buffer with six colors in native byte-offset order, represented as RGB5 channels 0..31.</returns>
    /// <remarks>Bit 15 is omitted. This is a single-color selection band, not six complete suit palettes; visor phase/timer selectors and X-ray activation behavior stay compiled.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="bus"/> lacks cartridge import access.</exception>
    internal static SamusVisorColorDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        byte[] source = RomDataReader.ReadFixedBank(bus, Address(0), SamusVisorColorFormat.ColorCount * sizeof(ushort));
        var colors = new PaletteRgb5[SamusVisorColorFormat.ColorCount];
        for (int index = 0; index < colors.Length; index++)
        {
            int word = unchecked(LittleEndianBytes.Word(source[index * 2], source[index * 2 + 1]));
            colors[index] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(word));
        }
        return new SamusVisorColorDocument
        {
            Version = SamusVisorColorFile.Version,
            Widening = colors[..(colors.Length / 2)],
            Cycle = colors[(colors.Length / 2)..],
        };
    }


    /// <summary>
    /// Where the cartridge holds visor colour <paramref name="colour"/> of the six, the X-ray widening's three first and the
    /// visor's cycle's three after them.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="colour"/> is past the six.</exception>
    internal static int Address(int colour) => (uint)colour < SamusVisorColorFormat.ColorCount
        ? SamusSourceDefinitions.VisorColors.Value + colour * sizeof(ushort)
        : throw new ArgumentOutOfRangeException(nameof(colour));

    /// <summary>The cartridge's catalog, decoded in memory.</summary>
    internal static InstalledSamusVisorColors Decode(ISnesAddressSpace bus) => SamusVisorColorFile.Compile(Document(bus));
}

using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Extracts Crystal Flash display colors; native duration words are not editable.</summary>
public static partial class CrystalFlashColorExtractor
{
    /// <summary>The bytes of one body record: its colour pointer and its timer word.</summary>
    private const int BodyRecordBytes = 4;

    /// <summary>Exports Crystal Flash's ten body-color selections and six bubble-color selections in native pointer-record order.</summary>
    /// <param name="bus">Non-null import-capable cartridge source for body pointer/timer records at $91:DC00, bubble pointers at $91:DC28, and their bank-$9B color payloads.</param>
    /// <returns>A new UTF-8 JSON buffer with ten ten-color Body rows and six six-color Bubble rows, expressed as RGB5 channels 0..31.</returns>
    /// <remarks>The two bands partition OBJ palette six into body colors 0..9 and bubble colors 10..15. Bit 15 is omitted from channel output; adjacent duration words, phase progression, activation costs, and recovery behavior are not exported.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="bus"/> lacks cartridge import access.</exception>
    internal static CrystalFlashColorDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var body = new PaletteRgb5[CrystalFlashColorFormat.BodyFrameCount][];
        for (int frame = 0; frame < body.Length; frame++)
        {
            body[frame] = ReadColors(BodyAddress(bus, frame), CrystalFlashColorFormat.BodyColorCount);
        }
        var bubble = new PaletteRgb5[CrystalFlashColorFormat.BubbleFrameCount][];
        for (int frame = 0; frame < bubble.Length; frame++)
        {
            bubble[frame] = ReadColors(BubbleAddress(bus, frame), CrystalFlashColorFormat.BubbleColorCount);
        }
        return new CrystalFlashColorDocument
        {
            Version = CrystalFlashColorFile.Version,
            Body = body,
            Bubble = bubble,
        };

        PaletteRgb5[] ReadColors(int address, int count)
        {
            byte[] source = RomDataReader.ReadFixedBank(bus, address, count * sizeof(ushort));
            var result = new PaletteRgb5[count];
            for (int index = 0; index < count; index++)
            {
                int word = LittleEndianBytes.Word(source[index * 2], source[index * 2 + 1]);
                result[index] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(word));
            }
            return result;
        }
    }


    /// <summary>Where the cartridge holds the body colours of crystal flash frame <paramref name="frame"/>, named by its record.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="frame"/> is past the flash's frames.</exception>
    internal static int BodyAddress(ISnesAddressSpace bus, int frame)
    {
        Ensure.NotNull(bus);
        if ((uint)frame >= CrystalFlashColorFormat.BodyFrameCount)
            throw new ArgumentOutOfRangeException(nameof(frame));
        return SamusSourceDefinitions.PaletteBank.Value | RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.CrystalFlashBodyRecords.Value + frame * BodyRecordBytes);
    }

    /// <summary>Where the cartridge holds the bubble colours of crystal flash frame <paramref name="frame"/>, named by its pointer.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="frame"/> is past the bubble's frames.</exception>
    internal static int BubbleAddress(ISnesAddressSpace bus, int frame)
    {
        Ensure.NotNull(bus);
        if ((uint)frame >= CrystalFlashColorFormat.BubbleFrameCount)
            throw new ArgumentOutOfRangeException(nameof(frame));
        return SamusSourceDefinitions.PaletteBank.Value | RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.BubblePointers.Value + frame * sizeof(ushort));
    }

    /// <summary>The cartridge's catalog, decoded in memory.</summary>
    internal static InstalledCrystalFlashColors Decode(ISnesAddressSpace bus) => CrystalFlashColorFile.Compile(Document(bus));
}

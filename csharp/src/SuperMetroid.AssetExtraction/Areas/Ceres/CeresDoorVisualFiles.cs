using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using System.Buffers.Binary;
using System.Security.Cryptography;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Areas.Ceres.Artwork;
using SuperMetroid.AssetExtraction.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>Decodes the Ceres-door actor's direct tile DMA and authored RGB5 rows.</summary>
public static partial class CeresDoorVisualFiles
{
    /// <summary>Decodes the Ceres door's tile DMA and its normal, escape and animated appearances.</summary>
    /// <param name="bus">Supported-cartridge address space containing the Ceres door tile and palette sources.</param>
    internal static CeresDoorSourceArtwork Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var tiles = new RoomCharacterAtlas(RomDataReader.ReadFixedBank(bus,
            CeresSourceDefinitions.Door.Characters, CeresDoorVisualFormat.CharacterBytes));
        return Compile(tiles, new CeresDoorVisualDocument
        {
            Version = 1,
            Normal = ReadColors(bus, CeresSourceDefinitions.Door.NormalColors,
                CeresDoorVisualDefinitions.SetupColorCount),
            Escape = ReadColors(bus, CeresSourceDefinitions.Door.EscapeColors,
                CeresDoorVisualDefinitions.SetupColorCount),
            Animation = Enumerable.Range(0, CeresDoorVisualDefinitions.AnimationStepCount)
                .Select(row => ReadColors(bus,
                    CeresSourceDefinitions.Door.AnimationColors +
                        row * CeresSourceDefinitions.Door.AnimationRowBytes,
                    CeresDoorVisualDefinitions.AnimationColorCount)).ToArray(),
        });
    }

    /// <summary>Checks the door's colours and binds them to its characters.</summary>
    /// <exception cref="InvalidDataException">The colours are invalid.</exception>
    internal static CeresDoorSourceArtwork Compile(RoomCharacterAtlas tiles, CeresDoorVisualDocument document)
    {
        if (document.Version != 1 || document.Animation is null ||
            document.Animation.Length != CeresDoorVisualDefinitions.AnimationStepCount)
            throw new InvalidDataException("Ceres-door visuals require version 1 and eight animation rows.");
        RgbColor[] normal = Compile(document.Normal, CeresDoorVisualDefinitions.SetupColorCount,
            "normal");
        RgbColor[] escape = Compile(document.Escape, CeresDoorVisualDefinitions.SetupColorCount,
            "escape");
        RgbColor[][] animation = document.Animation.Select((row, index) =>
            Compile(row, CeresDoorVisualDefinitions.AnimationColorCount,
                $"animation row {index}")).ToArray();
        return new CeresDoorSourceArtwork(tiles, new CeresDoorVisuals(normal, escape, animation));
    }

    /// <summary>Decodes packed cartridge RGB5 words and rejects colors with an unsupported high bit.</summary>
    private static PaletteRgb5[] ReadColors(ISnesAddressSpace bus, int sourceAddress,
        int count)
    {
        byte[] source = RomDataReader.ReadFixedBank(bus, sourceAddress,
            count * sizeof(ushort));
        var colors = new PaletteRgb5[count];
        for (int index = 0; index < count; index++)
        {
            int word = BinaryPrimitives.ReadUInt16LittleEndian(source.AsSpan(index * 2));
            if (!RgbColor.IsColorWord(checked((ushort)word)))
                throw new InvalidDataException(
                    $"Ceres-door color ${sourceAddress + index * 2:X6} has an unrepresentable high bit.");
            colors[index] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(word));
        }
        return colors;
    }

    /// <summary>Validates a palette's size and RGB5 channel bounds before packing its colors.</summary>
    private static RgbColor[] Compile(PaletteRgb5[]? source, int expectedCount, string name)
    {
        if (source is null || source.Length != expectedCount)
            throw new InvalidDataException($"Ceres-door {name} needs {expectedCount} RGB5 colors.");
        var result = new RgbColor[source.Length];
        for (int index = 0; index < source.Length; index++)
        {
            PaletteRgb5? color = source[index];
            if (color is null || (uint)color.Red > 31 || (uint)color.Green > 31 ||
                (uint)color.Blue > 31)
                throw new InvalidDataException($"Ceres-door {name} color {index} must be RGB5.");
            result[index] = color.ToRgbColor();
        }
        return result;
    }
}

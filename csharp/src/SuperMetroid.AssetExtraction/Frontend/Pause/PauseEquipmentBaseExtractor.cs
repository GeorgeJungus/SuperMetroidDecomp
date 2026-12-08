using System.Buffers.Binary;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Decodes the equipment page's base cells.</summary>
public static partial class PauseEquipmentBaseExtractor
{
    /// <summary>Converts the fixed native equipment-page tilemap into semantic map/interface atlas cells and serializes the versioned template.</summary>
    /// <param name="bus">Supported-cartridge address space containing the equipment-page base tilemap.</param>
    internal static PauseEquipmentBaseDocument Document(ISnesAddressSpace bus)
    {
        byte[] source = RomDataReader.ReadFixedBank(bus, PauseMenuSourceDefinitions.EquipmentPage,
            PauseEquipmentBaseDefinitions.Cells * sizeof(ushort));
        var cells = new PauseBackdropCell[PauseEquipmentBaseDefinitions.Cells];
        for (int index = 0; index < cells.Length; index++)
            cells[index] = PauseTileWords.FromWord(BinaryPrimitives.ReadUInt16LittleEndian(source.AsSpan(index * 2)),
                $"EquipmentBase.{index}");
        return new() { Version = PauseEquipmentBaseDefinitions.Version, Cells = cells };
    }
}

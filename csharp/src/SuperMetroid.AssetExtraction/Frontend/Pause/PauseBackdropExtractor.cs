using SuperMetroid.AssetExtraction.CartridgeTables;
using System.Buffers.Binary;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Map;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Decodes the pause backdrop of each area and its button row.</summary>
public static partial class PauseBackdropExtractor
{
    /// <summary>Combines the native pause frame with each area label, converts every tile word to semantic atlas coordinates, and serializes the shared button strip.</summary>
    /// <param name="bus">Supported-cartridge address space containing the pause frame, area-label pointers, and button tilemap.</param>
    internal static PauseBackdropDocument Document(ISnesAddressSpace bus)
    {
        byte[] frame = RomDataReader.ReadFixedBank(bus, PauseMenuSourceDefinitions.PauseFrameTilemap, PauseBackdropDefinitions.ByteCount);
        var areas = new Dictionary<string, PauseBackdropCell[]>();
        foreach (AreaId area in AreaIds.All)
        {
            byte[] image = frame.ToArray();
            int label = RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.PauseAreaLabelPointers.AddWithinBank(SuperMetroid.AssetExtraction.Progression.AreaNumberCodec.Encode(area) * 2));
            RomDataReader.ReadFixedBank(bus, SnesAddress.InBank(PauseMenuSourceDefinitions.PauseAreaLabelBank.Bank, label), PauseBackdropDefinitions.LabelWords * 2)
                .CopyTo(image, PauseBackdropDefinitions.LabelCell * 2);
            areas.Add(AreaIdKeys.Installed.Of(area), Cells(image, AreaIdKeys.Installed.Of(area)));
        }
        var buttons = Cells(RomDataReader.ReadFixedBank(bus, PauseMenuSourceDefinitions.PauseButtonTilemap,
            PauseBackdropDefinitions.ButtonCells * 2), "Buttons");
        return new() { Version = PauseBackdropDefinitions.Version, Areas = areas, Buttons = buttons };

        static PauseBackdropCell[] Cells(byte[] image, string name)
        {
            var cells = new PauseBackdropCell[image.Length / sizeof(ushort)];
            for (int index = 0; index < cells.Length; index++)
            {
                var word = new MapTileWord(BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(index * 2)));
                int character = word.CharacterIndex;
                if (character >= PauseBackdropDefinitions.AtlasTileCount * 2)
                    throw new InvalidDataException($"Pause backdrop {name} cell {index} references an unloaded character {character}.");
                cells[index] = new()
                {
                    Atlas = character < PauseBackdropDefinitions.AtlasTileCount ? PauseAtlas.Map : PauseAtlas.Interface,
                    TileColumn = character % PauseBackdropDefinitions.AtlasColumns,
                    TileRow = character % PauseBackdropDefinitions.AtlasTileCount / PauseBackdropDefinitions.AtlasColumns,
                    Palette = word.PaletteIndex, Priority = word.HasPriority,
                    FlipX = (word.Mirroring & PictureFlip.Horizontal) != PictureFlip.None,
                    FlipY = (word.Mirroring & PictureFlip.Vertical) != PictureFlip.None,
                };
            }
            return cells;
        }
    }
}

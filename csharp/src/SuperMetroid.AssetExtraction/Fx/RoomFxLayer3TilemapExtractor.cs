using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using System.Buffers.Binary;
using SuperMetroid.Core.Fx;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Rooms;

namespace SuperMetroid.AssetExtraction.Fx;

/// <summary>Decodes the room effects' BG3 tilemap pages.</summary>
public static partial class RoomFxLayer3TilemapExtractor
{
    /// <summary>Builds the six named room-FX BG3 pages after checking their native tilemap-pointer identities.</summary>
    /// <param name="bus">Non-null cartridge import address space supplying the FX pointer table and bank-$8A tilemap sources.</param>
    /// <remarks>Liquid words come from compiled stock definitions; spore attributes and calculated rain/fog fields are combined with imported tilemap data. Scrolling and FX timing are not exported.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="bus"/> is null.</exception>
    /// <exception cref="InvalidDataException">A native pointer does not select its compiled source or the assembled tilemap document fails validation.</exception>
    internal static RoomFxLayer3TilemapDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var pages = new Dictionary<string, RoomBackgroundTilemapCell[]>();
        foreach (RoomFxType type in RoomFxLayer3TilemapFormat.Types)
        {
            int source = RoomFxLayer3TilemapSources.Page(type).Value;
            int pointer = RomDataReader.ReadWordFixedBank(bus,
                RoomFxLayer3SourceDefinitions.Layer3TilemapPointers.AddWithinBank(RoomFxRecordWords.Types.Word(type)));
            if ((RoomFxBankSourceDefinitions.Tilemaps | pointer) != source)
                throw new InvalidDataException(
                    $"Room-FX {type} tilemap pointer ${pointer:X4} does not select ${source:X6}.");
            byte[] native = type is RoomFxType.Lava or RoomFxType.Acid or RoomFxType.Water
                ? RoomFxLiquidTilemapDefinitions.ComposePage(type)
                : RomDataReader.ReadFixedBank(bus, source,
                    RoomFxLayer3TilemapFormat.PageByteCount);
            var cells = new RoomBackgroundTilemapCell[RoomFxLayer3TilemapFormat.CellsPerPage];
            for (int index = 0; index < cells.Length; index++)
            {
                int raw = BinaryPrimitives.ReadUInt16LittleEndian(native.AsSpan(index * sizeof(ushort)));
                if (type == RoomFxType.Spores)
                    raw = (ushort)(new SnesBgTilemapWord(checked((ushort)raw)).CharacterIndex | RoomFxSporeTilemapDefinitions.Attributes(index));
                if (type is RoomFxType.Rain or RoomFxType.Fog)
                    raw = (ushort)((raw & ~RoomFxAtmosphereTilemapDefinitions.CalculatedMask(type)) |
                        RoomFxAtmosphereTilemapDefinitions.CalculatedFields(type, index));
                cells[index] = RoomBackgroundTilemapCell.Of(checked((ushort)raw));
            }
            pages.Add(RoomFxTypeKeys.Installed.Of(type), cells);
        }
        return new RoomFxLayer3TilemapDocument
        {
            Version = RoomFxLayer3TilemapFormat.Version,
            Pages = pages,
        };
    }
}

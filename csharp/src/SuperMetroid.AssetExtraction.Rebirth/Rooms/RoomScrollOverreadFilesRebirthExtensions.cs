using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Rooms.Scrolling;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomScrollOverreadFiles"/> only the Godot game's assets use.</summary>
internal static partial class RoomScrollOverreadFilesRebirthExtensions
{
    extension(RoomScrollOverreadFiles)
    {
        /// <summary>Every explicit layout's cells past its screens, decoded from the cartridge.</summary>
        /// <param name="bus">Cartridge source for the reads.</param>
        internal static ScrollCellsPastRoomScreens<RoomScrollState> Decode(ISnesAddressSpace bus) =>
            new(RoomScrollOverreadFiles.Cells(Ensure.NotNull(bus)).ToDictionary(layout => layout.Key, layout => (IReadOnlyList<RoomScrollState>)[.. layout.Value]));
    }
}

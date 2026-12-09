using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core;
using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// Installs the typed terrain of every retail room level (#1469): each level's grid of terrain blocks, behaviours and
/// background appearances, and the terrain past its grid, decoded once from the cartridge by
/// <see cref="RoomLevelStreamDecoder"/>. The family is not artwork: editing the installed artwork cannot
/// alter terrain, behaviours, slopes, hazards or the terrain beyond a room.
/// </summary>
/// <remarks>
/// Each level is one little-endian file: the grid's width and height in blocks, how many decoded blocks follow the grid,
/// and how many blocks the level space holds past the grid (all four as 32-bit integers); then each foreground block as
/// its collision kind, block number, mirroring and behaviour; each background block as its block number and mirroring;
/// and each following block as its collision kind, block number and mirroring. A collision kind is written as its
/// position in the collision-kind document's <c>collisionKinds</c>, which names the kinds; mirroring is written as
/// <c>MirroringCodes</c>'s position of its value.
/// <para>
/// A foreground block's behaviour is written as the reading its collision kind takes of it (#1709, #1722), one byte per
/// named field: a reacting kind (shootable, bombable, special, spike and grapple blocks, and their air siblings) writes its
/// reaction as its position in the collision-kind document's <c>reactions</c> list for the kind's family, which names
/// the reactions; a slope writes its shape as its position in the document's <c>slopeShapes</c> list, which names the
/// shapes (#1805), then its mirroring's code; an extension writes its offset as a
/// signed byte, -128 through 127; air, unrevealed air, solid and door blocks write nothing and hold
/// <see cref="RoomBlockBehavior.None"/>. Where each door block leads is its room's own and installed by name beside the
/// levels (<see cref="RoomDoorBlockExtractor"/>, #2090). The load rebuilds every
/// other reading from the one written, as the game reads one behaviour under every kind
/// (<see cref="SuperMetroid.Core.Compatibility.BlockParameterCarryOver{TBehavior, TReading}"/>).
/// </para>
/// </remarks>
public static partial class RoomLevelStreamFiles
{
    /// <summary>Every retail level's typed terrain and where each room's door blocks lead, decoded from the cartridge.</summary>
    /// <exception cref="InvalidDataException">A compressed level is invalid or malformed.</exception>
    internal static InstalledRoomLevelStreams Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        IImportCartridgeSource cartridge = bus;
        var levels = new Dictionary<RoomLevelId, InstalledRoomLevel>(RoomVisualLayoutFiles.RetailLevels.Count);
        var doorLinks = new Dictionary<RoomLevelId, IReadOnlyDictionary<Position16<RoomBlocks>, int>>();
        foreach ((RoomLevelId level, int width) in RoomVisualLayoutFiles.RetailLevels.OrderBy(item => item.Key.Name, StringComparer.Ordinal))
        {
            byte[] stream = RomDataReader.Decompress(cartridge, RoomLevelSourceDefinitions.Addresses[level]);
            levels.Add(level, RoomLevelStreamDecoder.Decode(level, stream, width, RoomVisualLayoutFiles.RetailLevelAreas[level]));
            doorLinks.Add(level, RoomLevelStreamDecoder.DoorLinks(level, stream, width));
        }
        return new InstalledRoomLevelStreams(levels, RoomVisualLayoutSourceDefinitions.All, RoomDoorBlockExtractor.Decode(doorLinks),
            RoomDoorBlockExtractor.RetailUses);
    }
}

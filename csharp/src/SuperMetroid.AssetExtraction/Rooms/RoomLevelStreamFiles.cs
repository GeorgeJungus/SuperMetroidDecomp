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
/// <see cref="MirroringCodes"/>'s position of its value.
/// <para>
/// A foreground block's behaviour is written as the reading its collision kind takes of it (#1709, #1722), one byte per
/// named field: a reacting kind (shootable, bombable, special, spike and grapple blocks, and their air siblings) writes its
/// reaction as its position in the collision-kind document's <c>reactions</c> list for the kind's family, which names
/// the reactions; a slope writes its shape as its position in the document's <c>slopeShapes</c> list, which names the
/// shapes (#1805), then its mirroring's code; an extension writes its offset as a
/// signed byte, -128 through 127; air, unrevealed air, solid and door blocks write nothing and hold
/// <see cref="RoomBlockBehavior.None"/>. Where each door block leads is its room's own and installed by name beside the
/// levels (<see cref="RoomDoorBlockFiles"/>, #2090). The load rebuilds every
/// other reading from the one written, as the game reads one behaviour under every kind
/// (<see cref="SuperMetroid.Core.Compatibility.BlockParameterCarryOver{TBehavior, TReading}"/>).
/// </para>
/// </remarks>
public static partial class RoomLevelStreamFiles
{
    /// <summary>The reaction families in the order the level stream files list them (#2567).</summary>
    private static readonly IReadOnlyList<BlockReactionFamily> FamilyOrder = Ensure.EveryMemberOnce<BlockReactionFamily>(
    [
        BlockReactionFamily.Shootable,
        BlockReactionFamily.Bombable,
        BlockReactionFamily.Special,
        BlockReactionFamily.SpecialAir,
        BlockReactionFamily.Spike,
        BlockReactionFamily.Grapple,
    ]);

    /// <summary>
    /// The family's document naming the collision kinds, in the order the level files write them by position; the levels
    /// are the retail rooms' (#1693), each in its own file.
    /// </summary>
    internal const string CollisionKindsFileName = "room-level-streams.json";
    /// <summary>
    /// Collision-kind document schema version this loader accepts; version 3 installs typed blocks instead of decompressed
    /// level data, 4 names the collision kinds alone, with no level list, hash or cartridge digest (#1693), 5 writes each
    /// block's behaviour as the reading its collision kind takes instead of the game's behaviour byte (#1709), and 6 names
    /// each reacting kind's reactions, written by position, instead of a list code and an entry, and names unrevealed air
    /// (#1722), 7 names the slope shapes, written by position, and writes each reacting block's reaction as its room's
    /// area resolves it (#1805), 8 writes nothing for a door block, whose door the room door-blocks document names
    /// (#2090), and 9 writes whether each appearance shows a block or nothing, and a block's number only for a block
    /// (#2100).
    /// </summary>
    internal const int FormatVersion = 9;

    /// <summary>The collision kinds in the order the level files write them by position.</summary>
    internal static readonly ImmutableArray<RoomCollisionType> CollisionKinds = [.. Ensure.EveryMemberOnce(RoomCollisionTypeKeys.ListedOrder)];

    /// <summary>Each mirroring in the order the level files write it by position.</summary>
    internal static readonly ImmutableArray<BlockMirroring> MirroringCodes =
        [BlockMirroring.None, BlockMirroring.Horizontal, BlockMirroring.Vertical, BlockMirroring.Horizontal | BlockMirroring.Vertical];

    /// <summary>The slope shapes in the order the level files write them by position.</summary>
    internal static readonly IReadOnlyList<SlopeShape> SlopeShapes = SlopeShapeDefinitions.All;

    /// <summary>The reaction families the collision-kind document names the reactions of.</summary>
    internal static readonly ImmutableArray<BlockReactionFamily> Families = [.. FamilyOrder];

    /// <summary>Serializer settings shared by the collision-kind document's writes and reads.</summary>
    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true,
        WriteIndented = true,
    };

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
        return new InstalledRoomLevelStreams(levels, RoomVisualLayoutSourceDefinitions.All, RoomDoorBlockFiles.Decode(doorLinks),
            RoomDoorBlockFiles.RetailUses);
    }

    /// <summary>What an appearance shows (#2100).</summary>
    internal enum Shown
    {
        /// <summary>A block, whose number follows.</summary>
        Block,
        /// <summary>Nothing.</summary>
        Nothing,
    }

    /// <summary>The byte a level file writes before an appearance for what it shows (#2556).</summary>
    internal static readonly Dictionary<Shown, byte> ShownCodes = new()
    {
        [Shown.Block] = 0,
        [Shown.Nothing] = 1,
    };
}

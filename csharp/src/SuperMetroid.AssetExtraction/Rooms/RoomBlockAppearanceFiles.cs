using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.LevelData;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The installed record of the appearance inputs each block of a tileset's rooms depends on (#1466), one file per tileset
/// beside the block sheets: for every block, by the name its pictures begin with (<see cref="RoomBlockPictureNames.OfBlock"/>),
/// the inputs its picture changes with; or no entry at all for a block no room of the tileset shows, which the sheet does
/// not picture (#1636). It holds no characters,
/// tile positions or colours; those are drawn into the block sheet, which a player edits in place.
/// </summary>
public static partial class RoomBlockAppearanceFiles
{
    /// <summary>
    /// The schema revision: revision 2 records a collectible slot only on the blocks a collectible writes where it lies,
    /// alone, and only in tilesets whose rooms place one (#1513); revision 4 records no collectible slot at all, a
    /// collectible's pictures being named by its kind and frame, and names an encounter's look by the encounter and the
    /// look, not by a step of its artwork sequence (#1538); revision 5 names a Tourian statue's pictures by the statue's
    /// animation, not by the animated-tile object that copied them (#1584); revision 6 records no inputs, as null, for a
    /// block no room of the tileset shows, which has no picture (#1636); revision 7 records no blocks at all over the
    /// tileset's artwork, as null, for a tileset no room of which shows its blocks over it, Ceres Ridley's arena's (#1648);
    /// revision 8 names a block animation's frames by its block animation, not by the hardware's tiles (#1726); revision 9
    /// records each block's inputs once, Ceres Ridley's arena's among them, with no second record over other artwork (#1791);
    /// revision 10 records the tileset's block count and the inputs of only the blocks its rooms show, by block, so a block
    /// no room shows has no entry rather than a null one (#2558); revision 11 keys each block's inputs by the name its
    /// pictures begin with, not by a bare index (#2565).
    /// </summary>
    internal const int Version = 11;

    /// <summary>One tileset's record.</summary>
    /// <param name="Version">The schema revision.</param>
    /// <param name="Tileset">The tileset's installed name.</param>
    /// <param name="Count">How many blocks the tileset holds.</param>
    /// <param name="Blocks">
    /// The inputs of each block a room shows, by the name the block's pictures begin with; a block no room shows has no entry.
    /// </param>
    internal sealed partial record BlockAppearancesDocument(int Version, string Tileset, int Count, Dictionary<string, string[]> Blocks);

    /// <summary>Strict camel-case record fields.</summary>
    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = false,
        RespectNullableAnnotations = true,
        TypeInfoResolver = InstalledDocumentElements.Resolver,
        RespectRequiredConstructorParameters = true,
    };
}

using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Rooms;

namespace SuperMetroid.Core.World.RoomStates;

/// <summary>
/// The level, scroll grid and installed graphics a selected room state loads.
/// </summary>
/// <remarks>
/// This is the data-only portion of a room load. It deliberately runs no room-specific setup; that behaviour belongs to
/// each room's own code.
/// </remarks>
public sealed partial class LoadedRoomAssets
{
    /// <summary>The tileset the room's state chooses, which names the installed block pictures and their colours.</summary>
    public TilesetDefinition Tileset { get; }

    /// <summary>The installed pre-coloured room artwork: block sheets and library background images (#1392).</summary>
    public InstalledRoomArtwork Pictures { get; }

    /// <summary>The pre-coloured pictures of the tileset's blocks the room's planes draw from (#1392).</summary>
    public RoomBlockSheet BlockSheet => Pictures.Get(Tileset);
}

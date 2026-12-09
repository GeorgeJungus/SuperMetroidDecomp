using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Rooms.Scrolling;

/// <summary>
/// One room's scroll grid: a <see cref="RoomScrollState"/> for each of its screens, row by row, kept among the session's
/// scroll cells (<see cref="ScrollCellsKeptAcrossRooms{TCell, TArea}"/>), whose cells past the room's own keep what earlier
/// rooms left there.
/// </summary>
/// <remarks>
/// Cells are screen-sized (256x256 pixels), not 16x16 room blocks. Closed cells form a camera boundary; open ones are
/// traversable, and those open with the camera aligned to the screen's top align the camera vertically differently. Scroll
/// triggers, doors, enemies and scripted events change cells during play.
/// </remarks>
public sealed partial class RoomScrollGrid
{
    /// <summary>How many scroll cells the game keeps: no room has more screens.</summary>
    public const int KeptCellCount = 50;

    /// <summary>The session's kept scroll cells, of which this room's are the first.</summary>
    internal ScrollCellsKeptAcrossRooms<RoomScrollState, AreaId> KeptCells { get; }

    /// <summary>Gets the room size in 256-pixel scroll cells.</summary>
    public Extent16<RoomScreens> Size { get; }

    /// <summary>The room's screens, row by row and each row from left to right, as the room's cells are kept.</summary>
    public IEnumerable<Position16<RoomScreens>> Screens
    {
        get
        {
            for (int row = 0; row < Size.Y; row++)
            {
                for (int column = 0; column < Size.X; column++)
                    yield return new Position16<RoomScreens>(column, row);
            }
        }
    }

    /// <summary>Updates one of the room's screens, as enemies, room objects and the title demonstrations do.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The screen lies outside the room, or the state is not a scroll state.</exception>
    public void SetRoomScreen(Position16<RoomScreens> screen, RoomScrollState state)
    {
        if (screen.X >= Size.X || screen.Y >= Size.Y)
            throw new ArgumentOutOfRangeException(nameof(screen));
        KeptCells.Write(Size.RowMajorIndex(screen), state);
    }
}

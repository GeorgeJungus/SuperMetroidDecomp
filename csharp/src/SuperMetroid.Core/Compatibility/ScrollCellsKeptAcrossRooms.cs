namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// The scroll cells the game keeps for the room being played, which outlive every room (#1551). The game keeps one set
/// of fifty cells for every room. A room whose scroll data is an explicit table loads all fifty: its own cells, and past
/// them the cells its load writes after its screens (<see cref="ScrollCellsPastRoomScreens{TCell}"/>). A room whose scroll data is the
/// implicit layout writes only its own width-by-height cells, so every cell past them keeps what an earlier room, its
/// scroll triggers, doors or enemies left there. A scroll check past the fifty cells reads the stored explored maps
/// (<c>StoredExploredMaps&lt;TArea&gt;</c>). The camera's scroll-boundary checks read a cell past the room's own at the
/// room's bottom and right edges, so a cell an earlier room left decides whether the camera keeps following Samus or
/// stops at the edge.
/// </summary>
/// <remarks>
/// Loaded when each room's scroll data is set up during the room load; written by scroll triggers, door setups, enemies
/// and scripted events whenever they change a cell; consulted by the camera's scroll-boundary checks during Samus's
/// scrolling on every update, and by enemies that read a cell. The session's first room finds every cell cleared.
/// Evidence: the scroll loaders (<c>$82:E878</c> copies fifty bytes from an explicit table whatever the room's size;
/// <c>$82:E88D</c> writes only the room's cells for an implicit layout) and the camera's scroll steps (<c>$80:A641</c>,
/// <c>$80:A6BB</c>, <c>$80:A893</c>, <c>$80:A936</c>), which index the cells at <c>$7E:CD20</c> by a row times the room
/// width plus a column and tell a cleared cell, a blue cell and every other value apart; in the 13% movie Samus falls
/// into a three-by-two implicit room whose cell below the bottom row still holds the room before's blue, so the camera
/// keeps following her.
/// </remarks>
/// <typeparam name="TCell">A scroll cell's state.</typeparam>
/// <typeparam name="TArea">An area of the game, by which the stored explored maps are kept.</typeparam>
public sealed partial class ScrollCellsKeptAcrossRooms<TCell, TArea>
    where TCell : struct, Enum
    where TArea : struct, Enum
{
    /// <summary>Every kept cell, by its place in the rows of the room being played.</summary>
    private readonly TCell[] _cells;

    /// <summary>Sets kept cell <paramref name="cell"/> to <paramref name="state"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The cell lies outside the kept cells.</exception>
    public void Write(int cell, TCell state) => _cells[KeptCell(cell)] = state;

    /// <summary>Requires <paramref name="cell"/> to be a kept cell.</summary>
    private int KeptCell(int cell) =>
        (uint)cell < (uint)_cells.Length
            ? cell
            : throw new ArgumentOutOfRangeException(nameof(cell), cell, $"The game keeps {_cells.Length} scroll cells.");
}

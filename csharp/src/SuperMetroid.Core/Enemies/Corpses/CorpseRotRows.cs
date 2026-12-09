namespace SuperMetroid.Core.Enemies.Corpses;

/// <summary>
/// A rotting corpse's pixel rows as its own rot has left them (#1539): for each of the corpse's rows, the corpse row it
/// shows, or nothing once the rot has cleared it. Immutable: the corpse's frames are drawn whole through it.
/// </summary>
internal sealed partial class CorpseRotRows
{
    /// <summary>The corpse row each row shows, or none.</summary>
    private readonly int?[] rows;

    /// <summary>Keeps a copy of the rows.</summary>
    /// <exception cref="ArgumentException">There are no rows, or one shows a row the corpse does not have.</exception>
    private CorpseRotRows(int?[] rows)
    {
        if (rows.Length == 0)
            throw new ArgumentException("A rotting corpse has at least one pixel row.", nameof(rows));
        foreach (int? row in rows)
        {
            if (row is int shown && (shown < 0 || shown >= rows.Length))
                throw new ArgumentException($"A rotting corpse's row shows row {shown} of {rows.Length}.", nameof(rows));
        }
        this.rows = [.. rows];
    }

    /// <summary>The rows <paramref name="shown"/> says each row shows.</summary>
    internal static CorpseRotRows Of(int?[] shown) => new(Ensure.NotNull(shown));
}

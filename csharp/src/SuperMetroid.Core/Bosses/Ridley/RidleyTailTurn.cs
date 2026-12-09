namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>
/// How far a link of Ridley's tail turns, in steps of the turn and never negative (#2238): the step a swinging link
/// turns
/// each update, how far a link swings before it starts the next one, and how far apart the tail's links are kept. It counts
/// without wrapping, as the swings it measures stay far inside a turn.
/// </summary>
public readonly partial record struct RidleyTailTurn : IComparable<RidleyTailTurn>
{
    /// <summary>A turn of <paramref name="steps"/> steps of the turn.</summary>
    private RidleyTailTurn(int steps) => Steps = Ensure.AtLeastZero(steps);

    /// <summary>The turn in steps of the turn, zero or more.</summary>
    public int Steps { get; }

    /// <inheritdoc />
    public int CompareTo(RidleyTailTurn other) => Steps.CompareTo(other.Steps);

    /// <inheritdoc />
    public override string ToString() => $"{Steps}/256 turn";
}

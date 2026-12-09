namespace SuperMetroid.Core.Bosses.Ridley;

/// <summary>
/// The direction of one link of Ridley's tail, in steps of a 256th of a turn counted from straight down without
/// wrapping: counterclockwise is positive, clockwise negative. The step within the turn (<c>Direction</c>) aims
/// the link; the whole count orders the swing limits and whip targets across the turn boundary, so a whip target a
/// whole turn round still lies beyond a limit that points the same way, and a link swings the whole turn to reach it.
/// </summary>
public readonly partial record struct RidleyTailAngle : IComparable<RidleyTailAngle>
{
    /// <summary>Holds the angle in steps from straight down.</summary>
    private RidleyTailAngle(int stepsFromStraightDown) => StepsFromStraightDown = stepsFromStraightDown;

    /// <summary>The angle in steps of the turn from straight down, counterclockwise positive, counted without
    /// wrapping.</summary>
    internal int StepsFromStraightDown { get; }

    /// <summary>The link pointing straight down from its anchor.</summary>
    public static RidleyTailAngle StraightDown => default;

    /// <summary>The angle turned <paramref name="steps"/> steps of the turn counterclockwise.</summary>
    public RidleyTailAngle TurnedCounterclockwise(int steps) => new(StepsFromStraightDown + steps);

    /// <summary>The angle turned <paramref name="turn"/> counterclockwise.</summary>
    public RidleyTailAngle TurnedCounterclockwise(RidleyTailTurn turn) => TurnedCounterclockwise(turn.Steps);

    /// <summary>The angle turned <paramref name="steps"/> steps of the turn clockwise.</summary>
    public RidleyTailAngle TurnedClockwise(int steps) => new(StepsFromStraightDown - steps);

    /// <summary>The angle turned <paramref name="turn"/> clockwise.</summary>
    public RidleyTailAngle TurnedClockwise(RidleyTailTurn turn) => TurnedClockwise(turn.Steps);

    /// <summary>Whether <paramref name="left"/> lies at or clockwise of <paramref name="right"/>.</summary>
    public static bool operator <=(RidleyTailAngle left, RidleyTailAngle right) => left.CompareTo(right) <= 0;

    /// <summary>Whether <paramref name="left"/> lies at or counterclockwise of <paramref name="right"/>.</summary>
    public static bool operator >=(RidleyTailAngle left, RidleyTailAngle right) => left.CompareTo(right) >= 0;

    /// <summary>Orders angles from clockwise to counterclockwise.</summary>
    public int CompareTo(RidleyTailAngle other) => StepsFromStraightDown.CompareTo(other.StepsFromStraightDown);

    /// <inheritdoc />
    public override string ToString() => $"{StepsFromStraightDown}/256 turn from straight down";
}

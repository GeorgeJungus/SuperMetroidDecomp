namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// How Samus's speeds behave past the ends of their range. A speed is a magnitude, its direction held apart, whose
/// whole pixels and fraction each count 0 through 65535 steps. Slowing a speed past zero continues it from the top of
/// that range rather than stopping it, and the game compares a speed part with a threshold by the sign of their
/// difference within the range. A speed in the upper half of the range therefore reads as having passed zero and as
/// below every threshold: a rise that reads as past its apex, a moonfall that lands without a bounce, a fraction more
/// than half a pixel above a cap's that reads as under it.
/// </summary>
/// <remarks>
/// A whole speed is compared with its limit part by part: the whole pixels first, and the fraction only to settle a tie
/// in whole pixels (<c>ReadsPastLimit</c>), or each part on its own against a cap with no tie-break at all
/// (<c>ReadsAtCap</c>). Consulted wherever Samus's movement tests a speed against a threshold during her update:
/// the horizontal base speed against its maximum after each acceleration, the dash's extra speed against its cap before
/// each acceleration, the vertical speed's apex and landing tests, and the enemies that read her speed.
/// Evidence: the original speed tests subtract the threshold from each sixteen-bit part and branch on the result's sign
/// (the sign of a difference that wraps past half the range flips), never comparing the two parts as one number; the
/// Samus horizontal-speed check caps a running speed at its maximum and the dash's extra speed at two and seven pixels,
/// and the speed-limit check compares both tests with those part-wise sign tests at every boundary of the range.
/// </remarks>
internal static partial class SamusSpeedMagnitude
{
    /// <summary>The steps one speed part counts through before it continues from zero.</summary>
    private const int PartRange = 65536;

    /// <summary>The half of the range a difference must stay within to keep its sign.</summary>
    private const int HalfRange = PartRange / 2;

    /// <summary>
    /// Whether <paramref name="part"/>, a whole speed or fraction, has been slowed past zero: it lies in the upper half of
    /// its range, where only a speed that wrapped below zero ever arrives.
    /// </summary>
    /// <param name="part">The speed part, 0 through 65535; other values are rejected.</param>
    internal static bool HasPassedZero(int part) => Ensure.BetweenInclusive(0, PartRange - 1, part) >= HalfRange;
}

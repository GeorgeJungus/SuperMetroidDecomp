namespace SuperMetroid.Core.Rendering;

/// <summary>
/// A plane rippled sideways by a sine wave (#1468): every screen line shows the plane at <c>BaseScroll</c>, and
/// each line from <see cref="FirstLine"/> up to <c>EndLine</c> is pushed sideways by the wave at that line. The
/// backend's shader evaluates the wave line by line; nothing keeps a table of lines.
/// </summary>
/// <remarks>
/// The wave's angle at screen line <c>y</c> is <c>Phase</c> advanced by <c>y</c> of <c>Period</c>'s whole
/// turn, in the angle's 256 steps rounded down. Its displacement is the game's signed sine sample at that angle
/// (<c>Trigonometry.SignedSine</c>) scaled by <c>Amplitude</c>, rounded toward zero, so the ripple has the
/// shape the game's other sine motion has.
/// </remarks>
/// <param name="BaseScroll">
/// The horizontal scroll every line shows before its displacement, any whole number of pixels: the plane repeats across
/// its width, so a scroll and the same scroll a whole number of plane widths on show the same lines.
/// </param>
/// <param name="Amplitude">The wave's peak displacement.</param>
/// <param name="Phase">The wave's angle at screen line zero.</param>
/// <param name="Period">The screen lines of one whole cycle of the wave, at least one.</param>
/// <param name="FirstLine">The first screen line the wave displaces, 0 through the screen's height.</param>
/// <param name="EndLine">The screen line after the last the wave displaces, <paramref name="FirstLine"/> through the screen's height.</param>
public sealed partial record ScrollWave(int BaseScroll, UnsignedSixteenSixteen Amplitude, TrigonometryAngle Phase, int Period, int FirstLine, int EndLine) : LineScroll
{
    /// <summary>The first screen line the wave displaces.</summary>
    public int FirstLine
    {
        get;
        init => field = Ensure.BetweenInclusive(0, ScreenGeometry.ScreenHeightPixels, value);
    } = Ensure.BetweenInclusive(0, ScreenGeometry.ScreenHeightPixels, FirstLine);
}

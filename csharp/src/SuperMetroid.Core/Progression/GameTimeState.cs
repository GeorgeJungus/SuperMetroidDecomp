namespace SuperMetroid.Core.Progression;

/// <summary>
/// The gameplay clock the game keeps and saves in each slot. It counts accepted gameplay updates at the clock's assumed
/// rate, independent of wall-clock refresh rate, and saturates at its largest reading (<see cref="GameClockReading"/>).
/// </summary>
/// <remarks>
/// The clock is one saturating count of accepted updates (#2543), its reading (<see cref="GameClockReading"/>); the frames,
/// seconds, minutes and hours it shows and a save keeps are derived from that count, so play never leaves the clock's
/// domain (#1692), and the clock loads only a reading.
/// </remarks>
public sealed partial class GameTimeState
{
    /// <summary>
    /// The longest play time, in whole minutes, the clock reaches in play: 99 hours and 59 minutes, where it saturates
    /// (#1627).
    /// </summary>
    public const int LongestPlayMinutes = GameClockReading.MaximumUpdates / (GameClockReading.UnitsPerNextUnit * GameClockReading.UnitsPerNextUnit);
}

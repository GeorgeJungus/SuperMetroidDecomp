using SuperMetroid.Core.Earthquakes;

namespace SuperMetroid.Core.Fx;

/// <summary>
/// The room's earthquake and its one owner: the shake every producer starts, changes, sustains or keeps going, the
/// frames it has left, and the foreground, background and enemy-projectile displacement it shows each update.
/// </summary>
/// <remarks>
/// A producer gives the earthquake a shake and a length (<see cref="Start"/>), runs it on with the shake it already has
/// (<see cref="RunFor"/>), changes its shake without touching its length (<see cref="ChangeShake"/>), sustains it
/// (<c>Sustain</c>), starts a shake that lasts until another producer gives it a length (<see cref="ShakeIndefinitely"/>)
/// or keeps it going indefinitely (<see cref="KeepShaking"/>). The shake and its length are
/// separate: a later producer may replace either while the other runs on, so a room shaken by a Super Missile between
/// Kraid's rise setup and his rise shakes with the missile's shake for the length of the rise.
/// </remarks>
internal sealed partial class RoomEarthquake
{
    /// <summary>
    /// How the earthquake runs (#2560): for a length, whose frames left <c>Advance</c> counts down while time is not
    /// frozen and whose count selects the side it shows, or continuously (<see cref="KeepShaking"/>), standing at a place in
    /// the sides it shows in turn (<see cref="RoomEarthquakeDefinitions.ShakeSides"/>) and moving on one each frame it
    /// shakes until a producer gives it a new length.
    /// </summary>
    private Run _run = new Run.ForLength(default);

    /// <summary>
    /// The shake the earthquake shows while it runs: the one its last producer gave it, or
    /// <see cref="RoomEarthquakeDefinitions.UnshakenRoomShake"/> in a room no producer has shaken yet, which the Zebes
    /// escape's continuous shaking shows until a producer gives one.
    /// </summary>
    public EarthquakeShake Shake { get; private set; } = RoomEarthquakeDefinitions.UnshakenRoomShake;

    /// <summary>Starts the earthquake: <paramref name="shake"/> for <paramref name="frames"/> frames, replacing what ran.</summary>
    /// <param name="shake">The shake to show.</param>
    /// <param name="frames">The frames to shake, up to <see cref="WrappingCountdown.LongestStart"/>; zero stops the earthquake.</param>
    internal void Start(EarthquakeShake shake, int frames)
    {
        Shake = shake;
        RunFor(frames);
    }

    /// <summary>
    /// Runs the earthquake for <paramref name="frames"/> frames with the shake it already has, replacing its length and
    /// ending a continuous shake.
    /// </summary>
    /// <param name="frames">The frames to shake, up to <see cref="WrappingCountdown.LongestStart"/>; zero stops the earthquake.</param>
    internal void RunFor(int frames)
    {
        _run = new Run.ForLength(WrappingCountdown.Start(frames));
    }

    /// <summary>Stops the earthquake; its shake stays for a producer that runs it on.</summary>
    internal void Stop() => RunFor(0);

    /// <summary>Changes the shake the earthquake shows, leaving its length running.</summary>
    internal void ChangeShake(EarthquakeShake shake) => Shake = shake;

    /// <summary>
    /// Shakes the room with <paramref name="shake"/> until a producer gives the earthquake a length (#2013): the Zebes
    /// escape's room quakes and Mother Brain's escape rumble. The sides alternate from the first of them, the far side, as
    /// those quakes have always shown it.
    /// </summary>
    internal void ShakeIndefinitely(EarthquakeShake shake)
    {
        Shake = shake;
        _run = new Run.Continuous(CyclingSequence<EarthquakeSide>.StartOf(RoomEarthquakeDefinitions.ShakeSides));
    }

    /// <summary>
    /// Keeps the room shaking without re-arming its length every frame (#1415): the Zebes escape's outdoor rooms do this
    /// on every update. The earthquake then shakes until a producer gives it a new length, its sides alternating on from
    /// where the frames it had left put them.
    /// </summary>
    internal void KeepShaking()
    {
        if (_run is Run.ForLength length)
            _run = new Run.Continuous(length.Remaining.PlaceIn(RoomEarthquakeDefinitions.ShakeSides));
    }

    /// <summary>How the earthquake runs (#2560), one value: each case carries only what it counts.</summary>
    private abstract partial record Run
    {
        /// <summary>The earthquake shakes for a length.</summary>
        /// <param name="Remaining">The frames it has left.</param>
        internal sealed partial record ForLength(WrappingCountdown Remaining) : Run;

        /// <summary>The earthquake shakes until a producer gives it a length.</summary>
        /// <param name="Sides">Where it stands in the sides it shows in turn.</param>
        internal sealed partial record Continuous(CyclingSequence<EarthquakeSide> Sides) : Run;
    }
}

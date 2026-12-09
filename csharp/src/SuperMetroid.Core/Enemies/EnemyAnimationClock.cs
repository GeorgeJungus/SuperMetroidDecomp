using SuperMetroid.Core.Animation;

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// An enemy occupant's animation clock (#1624): how long the frame its animation shows holds before the animation takes
/// its next step, and whether this update showed a new frame. The occupant's species state holds what plays and where it
/// stands (its <see cref="AnimationPlayback{TSegment}"/>, which counts its own repeated phases' plays, #2006); this clock
/// times that playback, and starting an animation restarts it (<see cref="Restart"/>). The occupant's behaviour keeps its
/// own timers in its species state; nothing but the animation counts on this clock.
/// </summary>
/// <remarks>
/// Lifetime: the occupant's. A new clock is stopped: a place gets one when a new occupant is bound, whose spawn starts it,
/// or when its occupant is killed, and keeps a deleted occupant's clock with the rest of what that occupant left. A frame
/// shown for good, an animation resting at its end and an animation's end stop the clock (#2454, #2532): the frame shown
/// stays, and the animation takes no step until its owner starts or steps it again, as an owner that chooses another
/// picture does. An owner whose animation must take no step stops the clock itself (<see cref="Stop"/>); one whose
/// animation must wait a while where it stands, its hold kept, suspends it (<c>Suspend</c>).
/// <para>
/// The hold is a plain count of updates (#2532). A running clock always holds one update or more: every start, hold,
/// shown frame and pause lasts at least an update, a lengthening adds updates, and the update the hold runs out on is the
/// one its owner shows the animation's next frame, pauses, holds the frame or stops the clock on.
/// </para>
/// </remarks>
public sealed partial class EnemyAnimationClock
{
    /// <summary>
    /// Updates left before the animation takes its next step: one or more while the clock runs, and none from the update
    /// the hold runs out until its owner shows, pauses or holds the frame again. A stopped or suspended clock keeps the
    /// count it had, which a lengthening still adds to.
    /// </summary>
    internal int Hold { get; set; }

    /// <summary>
    /// Whether the animation showed a new frame on this update: the clock's own record of its last step, set when a step
    /// shows a frame and cleared on each update its frame holds or its clock waits, and once its animation halts
    /// (<see cref="Halt"/>). A boss body shows its part's frame on the update the part shows a new one; the draw pass asks
    /// the part's clock, because only the draw pass knows whether it reaches the part.
    /// </summary>
    public bool ShowsNewFrame { get; internal set; }

    /// <summary>
    /// Whether the clock is stopped (#2213): its animation takes no step, and shows no new frame, until its owner starts or
    /// steps it again. A new clock is stopped. Lengthening a stopped hold leaves it stopped.
    /// </summary>
    public bool IsStopped { get; private set; } = true;

    /// <summary>Starts the clock for a newly started animation: its first step plays on the next update.</summary>
    internal void Restart() => Run(1);

    /// <summary>
    /// Brings the animation's next step to the next update: the playback goes on from where it stands, or from where its
    /// owner has just placed it.
    /// </summary>
    internal void StepOnNextUpdate() => Run(1);

    /// <summary>
    /// Stops the clock (#2213): the frame shown stays and the animation waits, without counting, until its owner starts or
    /// steps it again.
    /// </summary>
    internal void Stop() => IsStopped = true;

    /// <summary>
    /// Halts the animation for good as its occupant stops animating (#2562): the clock stops and shows no new frame, so a
    /// boss body its part showed keeps its last frame.
    /// </summary>
    internal void Halt()
    {
        Stop();
        ShowsNewFrame = false;
    }

    /// <summary>Runs the clock again with <paramref name="hold"/> updates, one or more, left before the animation's next step.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="hold"/> is below one.</exception>
    private void Run(int hold)
    {
        Hold = Ensure.BetweenInclusive(1, int.MaxValue, hold);
        IsStopped = false;
    }

    /// <summary>The animation's step showed a new frame for <paramref name="duration"/> updates, one or more.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="duration"/> is below one.</exception>
    internal void Show(int duration)
    {
        Run(duration);
        ShowsNewFrame = true;
    }

    /// <summary>
    /// The animation's step showed a new frame for good (#2454): the clock stops, so the frame stays and the animation takes
    /// no step until its owner starts or steps it again.
    /// </summary>
    internal void ShowForGood()
    {
        Stop();
        ShowsNewFrame = true;
    }
}

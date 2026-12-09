namespace SuperMetroid.Core.Animation;

/// <summary>An owner's playing animation (#1600): the animation, and where it stands in it.</summary>
/// <typeparam name="TSegment">The segment identity.</typeparam>
/// <param name="Animation">The animation playing.</param>
/// <param name="Place">Where it stands.</param>
internal readonly partial record struct AnimationPlayback<TSegment>(Animation<TSegment> Animation, AnimationPlace Place)
    where TSegment : struct
{
    /// <summary>
    /// The beat this play shows next, counted through its animation's phases from the first: a phase it has finished goes on
    /// to the next phase or to the one its animation loops from, and a play resting at its end goes on resting on its last
    /// beat.
    /// </summary>
    private int NextBeatNumber()
    {
        _ = BeatCount(Animation);
        AnimationPlace next = NextBeat();
        return Animation.Phases.Take(next.Phase).Sum(earlier => earlier.BeatCount) + next.Beat;
    }

    /// <summary>
    /// The phase and beat this play shows next: a phase it has finished goes on to the next phase or to the one its
    /// animation loops from, and a play resting at its end goes on resting on its last beat.
    /// </summary>
    private AnimationPlace NextBeat()
    {
        int beats = Animation.Phases[Place.Phase].BeatCount;
        if (Place.HasNotEntered)
            return AnimationPlace.StartOf(Place.Phase);
        if (!Place.IsHolding && Place.Beat < beats)
            return new AnimationPlace(Place.Phase, Place.Beat);
        if (Place.Phase + 1 < Animation.Phases.Count)
            return AnimationPlace.StartOf(Place.Phase + 1);
        return Animation.End is AnimationEnd.Loop loop && !Place.IsHolding
            ? AnimationPlace.StartOf(loop.Phase)
            : new AnimationPlace(Place.Phase, beats - 1);
    }

    /// <summary>The beats <paramref name="animation"/>'s phases play once through, each phase played once.</summary>
    /// <exception cref="InvalidOperationException">The animation has no beat or repeats a phase.</exception>
    private static int BeatCount(Animation<TSegment> animation)
    {
        if (animation.Phases.Any(phase => phase.IsRepeated))
            throw new InvalidOperationException("An animation that repeats a phase has no single count of its beats.");
        int beats = animation.Phases.Sum(phase => phase.BeatCount);
        return beats > 0 ? beats : throw new InvalidOperationException("An animation of no beat has no place to go on from.");
    }
}

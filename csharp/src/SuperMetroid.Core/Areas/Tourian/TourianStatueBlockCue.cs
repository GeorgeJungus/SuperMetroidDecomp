using SuperMetroid.Core.Animation;

namespace SuperMetroid.Core.Areas.Tourian;

/// <summary>
/// One cue of a Tourian boss statue's picture animation (#2571): the effect it carries out on its statue, or the condition
/// under which its statue starts another animation. Each cue is its own behaviour, so the statue sequence runs the cue it
/// meets rather than looking up what a kind does; the values a cue acts on come from the statue's definition.
/// </summary>
internal sealed partial class TourianStatueBlockCue
{
    /// <summary>What the cue does to its statue, returning the animation the statue starts, or null to run on.</summary>
    private readonly Func<ITourianStatueCueTarget, AnimationContinuation<TourianStatueBlockSegment>?> _run;

    /// <summary>Carries the cue out on <paramref name="target"/>, returning the animation its statue starts, or null to run on.</summary>
    internal AnimationContinuation<TourianStatueBlockSegment>? Run(ITourianStatueCueTarget target) => _run(Ensure.NotNull(target));
}

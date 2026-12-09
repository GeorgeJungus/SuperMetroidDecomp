using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Areas.Tourian.TourianStatueBlockSegment;
using F = SuperMetroid.Core.Fx.Artwork.TourianStatueBlockPicture;

namespace SuperMetroid.Core.Areas.Tourian;

/// <summary>
/// The typed animations one Tourian boss statue's animated pictures play (#1600, #2424).
/// All four statues share the layout; only the first idle frame's duration differs, and every other value a cue acts on is read
/// from the statue's <see cref="TourianStatueAnimationDefinition"/> when an event is reached. Each statue builds its own, and
/// each of its animations plays every beat of the segments it names.
/// </summary>
internal sealed partial class TourianStatueBlockAnimations
{
    /// <summary>
    /// The animation that starts at each segment: the entry runs on into the oscillation, which loops; a release and the
    /// already-grey finish end the statue's animation, ending its picture animation.
    /// </summary>
    internal IReadOnlyDictionary<P, Animation<P>> StartingAt { get; }

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    internal Animation<P> StartingWith(P segment) => StartingAt[segment];
}

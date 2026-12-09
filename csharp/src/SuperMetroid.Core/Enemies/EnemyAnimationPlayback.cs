using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// Plays an enemy's typed animation (#641, #1624) on its <see cref="EnemyAnimationClock"/>: a step plays on the update
/// the clock's hold runs out, a shown frame holds for its duration and is a new frame on that update, a pause holds the
/// frame shown, and a frame held for good or a hold rests where it stands, its clock stopped (#2454). Owners keep the
/// playback and perform its events: <c>if (place.AnimationClock.Expire()) { ...; Play(...); }</c>.
/// </summary>
internal static partial class EnemyAnimationPlayback
{
    /// <summary>
    /// Starts <paramref name="animation"/> on <paramref name="place"/> (#1624): its first step plays on the next update, from
    /// the animation's start. The species state stores the returned playback.
    /// </summary>
    internal static AnimationPlayback<TSegment> Start<TSegment>(RoomEnemyPlace place, Animation<TSegment> animation)
        where TSegment : struct
    {
        Ensure.NotNull(place).AnimationClock.Restart();
        return new AnimationPlayback<TSegment>(Ensure.NotNull(animation), AnimationPlace.StartOfAnimation);
    }
}

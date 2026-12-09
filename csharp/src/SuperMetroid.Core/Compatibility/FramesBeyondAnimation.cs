using System.Diagnostics.CodeAnalysis;
namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// What a frame that is no step of its own animation reads, and where a frame named for one animation lands in another
/// (#1473, #1474, #1535, #2048, #2395). The game lays a kind of animation out one after another and reads a frame as the
/// animation's start plus the frame, so a frame on a value one of an animation's cues carries reads that value as a step of
/// its own, a frame past an animation's end reads a frame of an animation laid out after it, and a frame a path writes for
/// one animation lands, on any other, wherever that number falls in it. The import pipeline decodes that layout once into
/// named outcomes: the step each cue value's frame reads, the frame each frame past a segment's cue goes on to, the frame
/// of the later animation each frame read past an animation reaches, and the frame each named place lands on in every
/// other animation. No place in the layout reaches the game.
/// </summary>
/// <remarks>
/// Consulted when Samus's animation frame names no step of its pose's animation, each time her animation step is read.
/// Evidence: the Mother Brain glitch movie holds the right-facing drained standing pose on its animation's fourth frame past
/// its end on update 1947, which reads the left-facing drained standing animation's fourth frame, laid out after it. A cue
/// read there that names a frame of the later animation moves the earlier one to the frame that reads it (the game's
/// repeats step back by a count); a restart is the earlier animation's own and moves it to its own start.
/// <para>
/// The same reading decides what the Baby's Hyper Beam freeze and its rainbow stop do to a Samus the drain has let go of
/// (#1535). Both set her animation frame without looking at her pose, to the frames the drained crouch's freeze and
/// stand-up start at, and a crouch, morph, stand or turn animation ends long before them, so her next animation steps read
/// the animations laid out after hers, cue values included. The right-facing morph at the rainbow stop reads the left-facing
/// morph's cue values as delays into the glitch-ball morphing animation's transition and becomes the right-facing glitch
/// ball; the left-facing stand and both unmorphs frozen for the Hyper Beam reach the Draygon-held morphing animation's
/// transition and become the Draygon-held ball; other reads end in the ordinary poses a later animation's transition names.
/// The animations these reads run through belong to no pose Samus holds: they run under the pose that read into them.
/// </para>
/// </remarks>
/// <typeparam name="TAnimation">
/// The identity of an animation. Samus's animations each have a name of their own, whatever poses animate by them, so an
/// animation only a read past an earlier one reaches needs no pose to name it, and the identity keeps its equality when a
/// session is restored.
/// </typeparam>
/// <typeparam name="TFrame">A named frame of an animation.</typeparam>
/// <typeparam name="TPlace">The name of a frame paths write onto, or compare with, whatever animation they meet.</typeparam>
/// <typeparam name="TStep">A step of an animation, which a cue value's frame reads.</typeparam>
public sealed partial class FramesBeyondAnimation<TAnimation, TFrame, TPlace, TStep>
    where TAnimation : notnull
    where TFrame : notnull
    where TPlace : notnull
    where TStep : class
{
    /// <summary>
    /// The ticks the timer starts from on each frame a pose start or a cue can move an animation to that holds no delay of
    /// the animation's own, by animation and frame.
    /// </summary>
    private readonly IReadOnlyDictionary<TAnimation, IReadOnlyDictionary<TFrame, int>> _delaysRead;

    /// <summary>
    /// The ticks the timer starts from when a pose starts <paramref name="animation"/> on <paramref name="frame"/>, or a cue
    /// moves it there, where the frame holds no delay of the animation's own: the game starts the timer from the frame's byte
    /// whatever it holds, a value a cue carries, a cue or a byte of an animation laid out after it, and the import decoded
    /// that byte once.
    /// </summary>
    /// <exception cref="InvalidDataException">The installation holds no delay read at this frame.</exception>
    public int DelayRead(TAnimation animation, TFrame frame) =>
        _delaysRead.TryGetValue(animation, out IReadOnlyDictionary<TFrame, int>? frames) && frames.TryGetValue(frame, out int ticks)
            ? ticks
            : throw new InvalidDataException($"Animation {animation} has no installed delay read at {frame}.");
}

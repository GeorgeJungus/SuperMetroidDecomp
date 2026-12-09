using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Gameplay;
using SuperMetroid.Core.Areas.Tourian;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Enemies;

namespace SuperMetroid.Core.World;

/// <summary>
/// Owns the four statue animations and the statues' descent into the floor, each update. Boss victories and grey-statue
/// events stay separate: visiting the room plays each release before opening the elevator route.
/// </summary>
public sealed partial class TourianStatueSequence : IDisplayLatch
{
    /// <summary>The entrance statue and the unlock effects in the statue room, which the statue animations drive.</summary>
    private readonly ITourianStatueActors _statue;
    /// <summary>Supplies equipped items to colour effects started during the release animation.</summary>
    private readonly SamusFrameState _player;
    /// <summary>The frame each of the room's animations shows, which the statues' block animations select into.</summary>
    private readonly ArtworkFrameSelections _artworkFrames;
    /// <summary>Creates the colour effect selected by a statue animation cue.</summary>
    private readonly ColourEffectSystem _roomColourEffects;
    /// <summary>Tracks boss and statue events, the area's defeated bosses, RNG, and the final Tourian unlock event.</summary>
    private readonly SharedGameState _system;
    /// <summary>The open-statues assist skips the statue animation and starts the statue at its completed offset.</summary>
    private readonly ActiveAssists _assists;

    /// <summary>One spawned statue's definition and its animation, played on the shared animation player (#2487).</summary>
    internal sealed partial class StatueBlockAnimation
    {
        /// <summary>The statue's animation and the values its events act on.</summary>
        public TourianStatueAnimationDefinition Definition { get; }
        /// <summary>The statue's typed animations, built once for its first-frame duration.</summary>
        public TourianStatueBlockAnimations Animations { get; }
        /// <summary>
        /// The statue's animation playing: each picture for its updates, then on to the next; once a release or the
        /// already-grey finish ends it, it has stopped and counts no more.
        /// </summary>
        internal AnimationPlayer<TourianStatueBlockSegment, TourianStatueBlockPicture, TourianStatueBlockCue> Player { get; }
    }
    /// <summary>
    /// The four statue animations in Kraid, Phantoon, Draygon, Ridley order, the order they run in each update and so the
    /// order in which a waiting statue can claim the one release that plays at a time.
    /// </summary>
    internal List<StatueBlockAnimation> Statues { get; } = [];

    /// <summary>
    /// Runs the statue animations in spawn order: each statue still playing counts its picture's updates down and, when
    /// they run out, plays its typed animation on to the next picture, carrying out the animation's events on the way.
    /// </summary>
    public void StepBlockAnimations()
    {
        if (_assists.Current.TourianStatuesOpen) return;
        foreach (StatueBlockAnimation statueAnimation in Statues)
        {
            TourianStatueAnimationDefinition definition = statueAnimation.Definition;
            TourianStatueBlockAnimations animations = statueAnimation.Animations;
            var target = new StatueCueTarget(this, definition, animations);
            if (statueAnimation.Player.StepToNewFrame(cue => cue.Run(target)) is { } picture)
            {
                _artworkFrames.Select(definition.Picture(picture));
                // A sprite statue's animation copies the picture over its sprite's characters instead (#2625).
                if (definition.GreyedSprite is { } sprite)
                    _statue.ShowSpriteStatuePicture(sprite, picture);
            }
        }
    }

    /// <summary>
    /// One statue as its animation's cues act on it (#2571): each cue carries out its effect with the statue's values, and a
    /// cue whose condition holds returns the animation the statue starts.
    /// </summary>
    /// <param name="sequence">The statue sequence.</param>
    /// <param name="definition">The statue's definition.</param>
    /// <param name="animations">The statue's animations.</param>
    private sealed partial class StatueCueTarget(TourianStatueSequence sequence, TourianStatueAnimationDefinition definition,
        TourianStatueBlockAnimations animations) : ITourianStatueCueTarget
    {
        /// <summary>
        /// Whether the statue is drawn in the room's background, as Kraid's and Draygon's are, so that its looks show over
        /// the room's pictures rather than over the scene's sprites: a statue with no sprite statue of its own is.
        /// </summary>
        private bool DrawnInRoomBackground => definition.GreyedSprite is null;

        /// <summary>The statue's animation <paramref name="animation"/>, from its start.</summary>
        private AnimationContinuation<TourianStatueBlockSegment> Start(TourianStatueBlockSegment animation) =>
            new(animations.StartingWith(animation), AnimationPlace.StartOfAnimation);
    }

    /// <summary>The animation a statue that is already grey starts, finishing grey (#2189).</summary>
    internal const TourianStatueBlockSegment AlreadyGreyAnimation = TourianStatueBlockSegment.AlreadyGrey;

    /// <summary>The animation a statue whose area boss is dead starts, its release (#2189).</summary>
    internal const TourianStatueBlockSegment ReleaseAnimation = TourianStatueBlockSegment.Release;

    /// <summary>The animation a statue waiting its turn to be released starts, oscillating again (#2189).</summary>
    internal const TourianStatueBlockSegment WaitingAnimation = TourianStatueBlockSegment.Oscillate;
}

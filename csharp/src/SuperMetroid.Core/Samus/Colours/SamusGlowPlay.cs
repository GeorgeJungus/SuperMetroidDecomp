using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using G = SuperMetroid.Core.Samus.Colours.SamusGlowSegment;

namespace SuperMetroid.Core.Samus.Colours;

/// <summary>
/// Plays Samus's named shade sequences (<see cref="SamusGlowAnimationDefinitions"/>) through the shared animation player
/// (#2387): a colouring that shows a shade on every update plays its sequence on from the place it keeps, and one that holds
/// each shade for its updates keeps a player that counts them.
/// </summary>
internal static partial class SamusGlowPlay
{
    /// <summary>A player of <paramref name="sequence"/> that shows nothing until its first update shows the first shade.</summary>
    internal static AnimationPlayer<G, PictureShade, NoAnimationCue> Starting(G sequence) =>
        AnimationPlayer<G, PictureShade, NoAnimationCue>.Starting(
            SamusGlowAnimationDefinitions.Segments, SamusGlowAnimationDefinitions.Animations[sequence]);

    /// <summary>Starts <paramref name="player"/> on <paramref name="sequence"/> again, showing nothing until its next update.</summary>
    internal static void Restart(AnimationPlayer<G, PictureShade, NoAnimationCue> player, G sequence) =>
        Ensure.NotNull(player).Start(SamusGlowAnimationDefinitions.Animations[sequence]);

    /// <summary>The playback of <paramref name="sequence"/> before its first shade.</summary>
    internal static AnimationPlayback<G> Before(G sequence) =>
        new(SamusGlowAnimationDefinitions.Animations[sequence], AnimationPlace.StartOfAnimation);
}

using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Drawing;

/// <summary>Samus's presentation: her whole body picture, its placement, her particles, and the animation-frame sequencing that drives them.</summary>
internal sealed partial class SamusPresentation
{
    /// <summary>Whether she is presented in play or as a cinematic's figure; the intro's flashback is the one cinematic.</summary>
    public SamusPresentationMode Mode { get; internal set; } = SamusPresentationMode.Gameplay;

    /// <summary>
    /// Starts the pose's animation on its first frame and seeds the animation frame timer as a pose change does, including
    /// its bottom-minus-one liquid boundary test.
    /// </summary>
    public static void InitializeAnimation(SamusState samus) => StartAnimation(samus, Ensure.NotNull(samus).AnimationRestart);

    /// <summary>
    /// Starts her pose's animation on <paramref name="initialFrame"/>, a frame of the pose's own animation, and seeds the
    /// timer from the delay read there as <see cref="InitializeAnimation(SamusState)"/> does: the animation start of a pose
    /// change (<see cref="SamusState.ChangePose(SamusPoseId, SamusAnimationFrame)"/>).
    /// </summary>
    internal static void StartAnimation(SamusState samus, SamusAnimationDelayFrame initialFrame)
    {
        samus.AnimationFrame = initialFrame.Frame;
        // Pose initialization does not simply reuse the previous animation pass's extra animation delay. It
        // recomputes the water or lava delay from the NEW pose radius at Y + radius - 1, while
        // the Gravity Suit takes the slowdown level.
        samus.ExtraAnimationDelay = samus.LiquidPhysics.DeterminePoseChangeExtraAnimationDelay(samus);
        samus.AnimationFrameTimer = WrappingCountdown.Start(samus.ExtraAnimationDelay).AddFrames(initialFrame.Delay.Ticks);
        samus.CuePose.Forget();
    }
}

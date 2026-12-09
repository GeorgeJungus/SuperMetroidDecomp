using System.Diagnostics.CodeAnalysis;
using SamusFramesBeyondAnimation = SuperMetroid.Core.Compatibility.FramesBeyondAnimation<SuperMetroid.Core.Samus.Poses.SamusAnimationName, SuperMetroid.Core.Samus.Poses.SamusAnimationFrame, SuperMetroid.Core.Samus.Poses.SamusAnimationPlaceName, SuperMetroid.Core.Samus.Poses.SamusPoseAnimationStep>;

namespace SuperMetroid.Core.Samus.Poses;

/// <summary>Which animation each Samus pose animates by (#1473), and how her animation reads its frames (#2048).</summary>
internal static partial class SamusAnimationDelays
{
    /// <summary>Every animation by its name, each name naming one, as the table requires as it is built.</summary>
    private static readonly IdentityTable<SamusAnimationName, SamusPoseAnimation> ByName =
        new(SamusAnimationDelayDefinitions.All.ToDictionary(animation => animation.Name));

    /// <summary>The animation <paramref name="pose"/> animates by.</summary>
    /// <exception cref="InvalidOperationException">The pose is undefined.</exception>
    internal static SamusPoseAnimation AnimationForPose(SamusPoseId pose) => SamusPoseTraits.Of(pose).Animation;

    /// <summary>The animation named <paramref name="name"/>.</summary>
    internal static SamusPoseAnimation AnimationNamed(SamusAnimationName name) => ByName[name];

    /// <summary>
    /// <paramref name="frame"/> of <paramref name="pose"/>'s animation as a frame its animation starts on or a cue moves it
    /// to, with the delay its timer starts from there (#2553): one of the animation's own delays, or, on any other frame, the
    /// byte the import decoded there (<see cref="SamusFramesBeyondAnimation.DelayRead"/>).
    /// </summary>
    /// <param name="pose">The pose whose animation starts or moves.</param>
    /// <param name="frame">The frame it starts on or moves to.</param>
    /// <param name="framesBeyondAnimation">What a frame that is no step of its animation reads.</param>
    /// <exception cref="InvalidDataException">The frame holds no delay of its own, and the installation holds no delay read there.</exception>
    internal static SamusAnimationDelayFrame DelayFrame(SamusPoseId pose, SamusAnimationFrame frame, SamusFramesBeyondAnimation framesBeyondAnimation)
    {
        Ensure.NotNull(framesBeyondAnimation);
        SamusPoseAnimation animation = AnimationForPose(pose);
        return new SamusAnimationDelayFrame(frame,
            animation.TryDelayAt(frame) ?? new SamusAnimationDelay(framesBeyondAnimation.DelayRead(animation.Name, frame)));
    }
}

using SuperMetroid.Core.Input;
using SuperMetroid.Core.Samus.Movement;

namespace SuperMetroid.Core.Samus.Poses;

/// <summary>Samus's pose transitions: grounded, aerial, posture and morph-ball changes, turn and wall-jump handling, and the collision checks a larger new pose must pass, applied to the Samus state it owns.</summary>
internal static partial class SamusPoseTransitions
{
    /// <summary>
    /// Keeps the gun raised on the frame after the start when both standing poses aim straight up;
    /// other standing transitions begin at the start.
    /// </summary>
    internal static SamusAnimationFrame StandingPoseInitialFrame(SamusPoseId sourcePose, SamusPoseId targetPose)
    {
        // The gun stays raised when both the old and new standing
        // setup's poses aim straight up, including landing and its completion.
        return SamusPoseMetadata.ReadMovementType(targetPose) == SamusMovementType.Standing &&
            SamusPoseMetadata.ReadAim(sourcePose).AimsStraightUp &&
            SamusPoseMetadata.ReadAim(targetPose).AimsStraightUp
            ? SamusAnimationDelays.AnimationForPose(targetPose).AfterStart
            : SamusAnimationDelays.AnimationForPose(targetPose).Start;
    }
}

using SuperMetroid.Core.Input;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Movement;

namespace SuperMetroid.Core.Samus;

/// <summary>The input Samus's input and movement phases see: the filtered held and new input of the previous draw, the auto-jump timer and pending jump, and the pose input locks for Shinespark and Crystal Flash.</summary>
internal sealed partial class SamusInputSnapshot
{
    /// <summary>
    /// Whether Samus holds a stored shine as the footstep sound, her body's draw and the jump into a shinespark windup
    /// test it: while her stored-shine countdown runs, or while Crystal Flash's shade runs
    /// (<see cref="CrystalFlashReadsAsStoredShine"/>). A grab-interrupted Flash keeps its shade running indefinitely, so
    /// the jump admission still sees a shine without a Stored phase.
    /// </summary>
    public static bool HoldsShine(SamusState samus) => CrystalFlashReadsAsStoredShine.HoldsShine(
        samus.SpecialColouring.Holds(SamusSpecialColouringKind.CrystalFlash), samus.Shinespark.ShineTimer.UpdatesLeft);

    /// <summary>The one-shot auto-jump, when a landing or a turn has installed it as Samus's pose input.</summary>
    public AutoJumpInput AutoJump { get; } = new();

    /// <summary>
    /// Shinespark launch locked her pose input. This
    /// survives an independent change of her movement owner until input is restored,
    /// for example by normal landing's one-shot auto-jump.
    /// </summary>
    public bool ShinesparkPoseInputLocked { get; internal set; }
}

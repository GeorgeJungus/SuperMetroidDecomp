using SuperMetroid.Core.Runtime;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Death;
using SuperMetroid.Core.Samus.Grapple;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.World;

namespace SuperMetroid.Core.Samus;

/// <summary>
/// One gameplay frame of Samus's control: the <see cref="SamusControlMode"/> the frame runs under, the
/// <c>SamusMovementOwner</c> that moves her, the values the input phase samples before movement and the ones
/// the movement phase and the animation transitions update, shared by <c>SuperMetroidRuntime</c> and
/// <c>SamusFramePhases</c>. Each value changes only through the sampling operation that names its point in
/// the frame's input and movement phases.
/// </summary>
internal sealed partial class SamusControlFrame
{
}

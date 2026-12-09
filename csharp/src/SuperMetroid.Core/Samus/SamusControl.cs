using SuperMetroid.Core.Rooms;
namespace SuperMetroid.Core.Samus;

/// <summary>
/// The installed input and movement modes and the control setups that replace them, both through
/// scripted control setups and through the direct mode installs elsewhere. Every change to who controls Samus goes through one of these
/// operations; gates read <see cref="Mode"/>.
/// </summary>
internal sealed partial class SamusControl : IRoomSamusControl
{
    /// <summary>The installed input and movement modes.</summary>
    public SamusControlMode Mode { get; private set; } = SamusControlMode.Normal;

    /// <summary>
    /// The station lock: the locked input mode with an empty movement mode, which neither moves nor
    /// animates Samus. A map station keeps it through the pause menu until closing the pause menu restores the normal modes.
    /// </summary>
    public void LockAtStation() => Install(SamusInputMode.Locked, SamusMovementMode.RefillStation);

    /// <summary>Installs <paramref name="input"/> and <paramref name="movement"/>, replacing both modes.</summary>
    private void Install(SamusInputMode input, SamusMovementMode movement) => Mode = new SamusControlMode(input, movement);
}

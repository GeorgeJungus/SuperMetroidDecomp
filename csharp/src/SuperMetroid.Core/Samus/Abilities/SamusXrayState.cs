using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Abilities;

/// <summary>
/// X-ray's Samus-side setup, its own pose input and its hold on her movement
/// (<c>SamusMovementOwner.Xray</c>), beam-angle state, visor shade, and teardown.
/// </summary>
/// <remarks>
/// The scope crosses three parts of the game: X-ray setup admits and installs the four X-ray
/// poses, X-ray's own pose input and movement own turning and angle-selected body art, and
/// the cone effect widens, aims and ends the beam. Keeping that state in one
/// explicit state prevents the standing and crouching X-ray poses from silently inheriting ordinary standing or
/// crouching input. The cone's angle and width reach the display through <c>SamusXrayDisplaySnapshot</c>, from
/// which the display draws the cone and the blocks it reveals.
/// </remarks>
public sealed partial class SamusXrayState
{
    /// <summary>
    /// The four independent subsystems X-Ray setup disables. Unlike shared
    /// time freeze, automatic Reserve completion and a room transition do not restore
    /// these subsystems; that mismatch is the game's direct/indirect G-Mode state.
    /// </summary>
    internal XraySuspendedSubsystems SuspendedSubsystems { get; set; }

    /// <summary>Whether X-ray's independent block-animation disable remains set, preventing block animations from advancing even after shared time resumes.</summary>
    public bool AreBlockAnimationsSuspended =>
        (SuspendedSubsystems & XraySuspendedSubsystems.BlockAnimations) != XraySuspendedSubsystems.None;

    /// <summary>
    /// The sequence of colours X-ray's suit colouring shows on the visor: widening at admission, full beam once the colouring
    /// sees the full-beam phase, and a request to restore the normal suit colours after teardown.
    /// </summary>
    internal XrayVisorShadeMode VisorShadeMode { get; set; }

    /// <summary>
    /// The visor's shade sequence for <see cref="VisorShadeMode"/> (#2285, #2387), each shade shown for the same colouring
    /// updates: widening shows the widening glow's shades and rests on its widest, showing it again each time it runs out;
    /// the full beam cycles the steady visor cycle's. Its first shade shows on the colouring update after it starts.
    /// </summary>
    internal AnimationPlayer<SamusGlowSegment, PictureShade, NoAnimationCue> Visor { get; } =
        SamusGlowPlay.Starting(SamusGlowSegment.Of(SamusGlow.XrayVisorWidening));

    /// <summary>Another special suit colouring takes over from X-ray's.</summary>
    internal void RelinquishSuitColouring()
    {
        SamusGlowPlay.Restart(Visor, SamusGlowSegment.Of(SamusGlow.XrayVisorWidening));
        VisorShadeMode = XrayVisorShadeMode.Widening;
    }
}

using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.Core.Samus.Abilities;

/// <summary>
/// Crystal Flash's three phases of moving Samus (<c>SamusMovementOwner.CrystalFlash</c>): raising, the main
/// bubble phase, and the ending.
/// </summary>
/// <remarks>
/// Crystal Flash starts only when the power-bomb explosion centred on Samus finishes; once it starts, it takes both her
/// pose input and her movement from her pose, and <see cref="Phase"/> holds them, so
/// <see cref="SamusPoseId.CrystalFlashRightPose"/> and <see cref="SamusPoseId.CrystalFlashLeftPose"/> move only as
/// Crystal Flash moves them.
/// </remarks>
public sealed partial class SamusCrystalFlashState
{
    /// <summary>The phase in which Crystal Flash moves Samus, or none once another owner has taken her movement.</summary>
    public CrystalFlashPhase Phase { get; private set; } = new CrystalFlashPhase.Inactive();

    /// <summary>
    /// Ends Crystal Flash's hold on Samus's movement when another owner takes it (<see cref="SamusMovementHandOver"/>),
    /// without clearing the live Flash colouring and timer.
    /// </summary>
    internal void RelinquishMovement() => Phase = new CrystalFlashPhase.Inactive();

    /// <summary>
    /// Another special suit colouring takes over from Crystal Flash's, along with its running timer. Its pulse and bubble
    /// play no more until Crystal Flash starts them again.
    /// </summary>
    internal void RelinquishSuitColouring() => Colouring = SpecialColouringStage.Showing;

    /// <summary>
    /// Where the flash's colouring stands (#2562): showing its pulse and bubble, or ended by the flash's finish, its next
    /// colouring update showing the equipped beams' colours again and releasing the shade.
    /// </summary>
    internal SpecialColouringStage Colouring { get; set; }
}

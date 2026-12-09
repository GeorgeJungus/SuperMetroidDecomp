using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// Samus's ordinary jump, spin-jump, wall-jump, aerial-turn, and falling movement, including
/// their shared choice of water or lava physics.
/// </summary>
/// <remarks>
/// This keeps the game's speed magnitudes, each with its fraction of a pixel, and separate vertical
/// direction. It does not use floating point, host elapsed time, or a guessed gravity
/// curve. Solid enemies stop Samus through the shared block collision, and the displacement enemies and blocks
/// add to her is the shared extra displacement. Ordinary
/// Dash and equipped Speed Booster momentum are retained through environment-selected
/// jumps, including the equipped vertical bonus. Terrain and solid/frozen-enemy wall jumps
/// plus all three liquid launches are distinct results.
/// </remarks>
public static partial class SamusAerialMovement
{
    /// <summary>
    /// Starts a jump through every environment/equipment path.
    /// Air, water and lava each select their jump speed from the normal or
    /// Hi-Jump speeds; Gravity Suit selects the air speed before that equipment choice.
    /// </summary>
    public static void InitializeJump(SamusState samus)
    {
        Ensure.NotNull(samus);

        SamusLiquidMedium medium = samus.LiquidPhysics.DetermineMovementMedium(samus);
        bool hiJumpEquipped = samus.EquippedItems.HasAny(SamusEquipmentFlags.HiJumpBoots);
        // Speed Booster's bonus then raises the launch speed part by part (SpeedBoosterJumpBonus).
        samus.Kinematics.VerticalVelocity = SamusVerticalVelocity.Rising(
            SamusVerticalMotion.Launch(medium, hiJumpEquipped, kind: SamusLaunchKind.Jump));
        ApplyEquippedSpeedBoosterJumpBonus(samus);
        ConfigureEnvironmentGravity(samus);
    }

    /// <summary>
    /// Applies the Speed Booster jump bonus when Speed Booster is equipped: the dash's extra run speed raises the launch
    /// speed part by part, as <see cref="SpeedBoosterJumpBonus"/> describes.
    /// </summary>
    internal static void ApplyEquippedSpeedBoosterJumpBonus(SamusState samus)
    {
        Ensure.NotNull(samus);
        if (!samus.EquippedItems.HasAny(SamusEquipmentFlags.SpeedBooster))
            return;

        samus.Kinematics.VerticalVelocity = samus.Kinematics.VerticalVelocity.WithSpeed(SpeedBoosterJumpBonus.Boosted(samus.Kinematics.VerticalVelocity.Speed, samus.HorizontalSpeed.ExtraRunSpeed));
    }

/// <summary>
    /// Chooses Samus's vertical acceleration for the medium she moves in (<see cref="SamusLiquidMedium"/>).
    /// </summary>
    public static void ConfigureEnvironmentGravity(SamusState samus)
    {
        Ensure.NotNull(samus);
        samus.Kinematics.YAcceleration =
            SamusVerticalMotion.Gravity(samus.LiquidPhysics.DetermineMovementMedium(samus));
    }
}

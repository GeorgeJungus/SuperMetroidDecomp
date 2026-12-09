using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Drawing;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// The room's liquid surfaces and derived liquid state consulted by Samus's physics.
/// </summary>
/// <remarks>
/// Super Metroid does not have one universal "underwater" flag. Different checks
/// compare either Samus's top, bottom, or bottom-minus-one boundary against the live
/// surface, and the remembered medium records the medium selected by the animation/room-load pass.
/// Keeping each surface here lets each liquid check reproduce its own
/// comparison instead of sharing a convenient but incorrect single boolean.
/// </remarks>
public sealed partial class SamusLiquidPhysicsState
{
    /// <summary>The room's liquid surface: none, water with whether Samus ignores it, or lava or acid (#2560).</summary>
    internal SamusLiquidSurface Surface { get; set; } = SamusLiquidSurface.None;

    /// <summary>
    /// The water surface's room Y, a line of the room, zero or more, or none when the room has no water surface; movement behaviours then
    /// consult <see cref="LavaAcidSurfaceY"/> instead.
    /// </summary>
    public int? WaterSurfaceY => Surface is SamusLiquidSurface.Water water ? water.Line : null;

    /// <summary>The lava or acid surface's room Y, a line of the room, zero or more, or none when the room has no lava or acid surface.</summary>
    public int? LavaAcidSurfaceY => Surface is SamusLiquidSurface.LavaOrAcid lavaOrAcid ? lavaOrAcid.Line : null;

    /// <summary>
    /// Selects air/water/lava physics for steps that test Samus's bottom boundary and
    /// bypass all liquid behavior when the Gravity Suit is equipped.
    /// </summary>
    public SamusLiquidMedium DetermineMovementMedium(SamusState samus)
    {
        Ensure.NotNull(samus);
        if (samus.EquippedItems.HasAny(SamusEquipmentFlags.GravitySuit))
            return SamusLiquidMedium.Air;
        // Samus's bottom boundary samples the current pose definition, even before the next
        // movement pass publishes its radius to the live collision state.
        return DetermineRawMediumAtBoundary(PoseBottomPixel(samus));
    }

    /// <summary>
    /// True when the spin's top-boundary test finds Samus
    /// fully under water/lava. The spin applies the Gravity Suit's exemption itself.
    /// </summary>
    public bool IsTopBoundarySubmerged(SamusState samus)
    {
        Ensure.NotNull(samus);
        return DetermineRawMediumAtBoundary(TopLine(samus)) != SamusLiquidMedium.Air;
    }

    /// <summary>
    /// Returns the extra animation delay the pose setup gives a changed pose (#2286): the liquid's delay, or the
    /// slowdown level on dry ground. That step samples <c>Y + radius - 1</c>, not the normal bottom boundary.
    /// </summary>
    public int DeterminePoseChangeExtraAnimationDelay(SamusState samus)
    {
        Ensure.NotNull(samus);
        if (samus.EquippedItems.HasAny(SamusEquipmentFlags.GravitySuit))
            return samus.SlowdownLevel;

        SamusLiquidMedium medium = DetermineRawMediumAtBoundary(PoseBottomPixel(samus));
        return medium == SamusLiquidMedium.Water ? SamusAnimationDelayDefinitions.WaterAnimationDelay
            : medium == SamusLiquidMedium.LavaOrAcid ? SamusAnimationDelayDefinitions.LavaOrAcidAnimationDelay
            // The remaining member, SamusLiquidMedium.Air.
            : samus.SlowdownLevel;
    }

    /// <summary>
    /// Movement tells water from lava by whether the room has a water surface, then tests whether the boundary lies
    /// below that surface (<see cref="IsBelowSurface"/>).
    /// </summary>
    private SamusLiquidMedium DetermineRawMediumAtBoundary(int boundary)
    {
        if (WaterSurfaceY is not null)
            return WaterAffectsBoundary(boundary) ? SamusLiquidMedium.Water : SamusLiquidMedium.Air;
        return IsBelowSurface(LavaAcidSurfaceY, boundary) ? SamusLiquidMedium.LavaOrAcid : SamusLiquidMedium.Air;
    }

    /// <summary>Applies whether Samus ignores the water's surface before comparing a boundary with it.</summary>
    internal bool WaterAffectsBoundary(int boundary) =>
        Surface is SamusLiquidSurface.Water { IgnoredUntilEnabled: false, Line: var line } &&
        IsBelowSurface(line, boundary);

    /// <summary>
    /// Whether <paramref name="boundary"/>, a line of Samus's body, lies below a present surface; no surface is never above
    /// it. A surface is a line of the room. So is her bottom, whose feet are still in the top row as a departing
    /// up-elevator leaves, and her top's line is less than zero where it lies above the room (<see cref="TopLine"/>), so
    /// the two compare plainly.
    /// </summary>
    internal static bool IsBelowSurface(int? surface, int boundary) =>
        surface is int y &&
        y < boundary;

    /// <summary>
    /// The last pixel row the current pose's body covers: Samus's centre plus that pose's radius, less one. The movement,
    /// pose-change, landing and wall-jump tests read it while the live radius can still be the previous pose's.
    /// </summary>
    /// <remarks>
    /// Her centre lies in the room whenever these run: only a departing up-elevator carries it above the room's top, and
    /// that ride moves her facing forward, which runs none of her own movement and changes no pose, lands nowhere and
    /// jumps off no wall. Her bottom therefore lies in the room too.
    /// </remarks>
    private static int PoseBottomPixel(SamusState samus) =>
        samus.Position.Y.Whole + SamusPoseMetadata.ReadPoseYRadius(samus.Pose) - 1;

    /// <summary>
    /// The line of Samus's top, her centre less her live radius: a line of the room, or less than zero where her top lies
    /// above the room's top.
    /// </summary>
    /// <remarks>
    /// Her centre lies in the room whenever her top is tested: only a departing up-elevator carries it above the room's
    /// top, and that ride faces her forward, so she neither spins nor jumps off a wall, and rises clear of every liquid long
    /// before her centre reaches the top row, so no breath bubble or lava spray is tried.
    /// </remarks>
    private static int TopLine(SamusState samus) => samus.Position.Y.Whole - samus.Kinematics.Radius.Y;
}

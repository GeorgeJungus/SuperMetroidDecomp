namespace SuperMetroid.Core.Samus.Abilities;

/// <summary>The phases of Crystal Flash's movement: inactive, then raising Samus, draining her ammunition and finishing.</summary>
public abstract partial record CrystalFlashPhase
{
    /// <summary>Crystal Flash does not move Samus; its suit colouring may still be waiting to restore her normal colours.</summary>
    public sealed partial record Inactive : CrystalFlashPhase;

    /// <summary>The phases in which Crystal Flash holds Samus's movement: raising her, draining her ammunition and finishing.</summary>
    public abstract partial record Moving : CrystalFlashPhase
    {
    }
}

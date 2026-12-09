namespace SuperMetroid.Core.Rendering;

/// <summary>
/// Gameplay with a blend outside a window (#1514): outside the window the room shows the effect <see cref="Blend"/>
/// describes, with the layers <see cref="OverlayBehind"/> and <see cref="BackgroundBehind"/> place behind it. The X-ray scope's cone shows the room unblended inside it and blends the room outside it;
/// Phantoon's translucent body, Fireflea's darkness, the waterfall rooms and the spores blend everywhere, a closed window.
/// The paint belongs to the containing scene, and this layer also draws the unchanged HUD.
/// </summary>
public sealed partial record GameplayBlendLayer : DisplayLayer
{
    /// <summary>The gameplay layers and actors, composed before the blend.</summary>
    public GameplaySceneLayer Gameplay { get; }
    /// <summary>The window the X-ray scope's cone lights (#1468): inside it the room shows unblended, revealing blocks when <see cref="RevealBlocks"/> says.</summary>
    public ScreenWindow Window { get; }
    /// <summary>Whether the X-ray reveal's blocks replace the room's blocks they reveal.</summary>
    public bool RevealBlocks { get; }
    /// <summary>The effect the blend shows.</summary>
    public GameplayBlend Blend { get; }
    /// <summary>
    /// The room's effect overlay lying behind what blends, which the blend combines with, or null for none: the waterfall
    /// and the spores blend with it, and the X-ray with the room's liquid or fog.
    /// </summary>
    public OverlayBlendLayer? OverlayBehind { get; }
    /// <summary>
    /// Whether the room's background lies behind what blends, which the blend combines with: Phantoon's translucent body
    /// shows the background through it, and the waterfall blends with the background and its overlay.
    /// </summary>
    public bool BackgroundBehind { get; }
}

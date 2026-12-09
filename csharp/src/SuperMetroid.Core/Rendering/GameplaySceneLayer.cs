using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Gameplay;

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// Gameplay composed whole: the backdrop, then the room's layers and the actors in <c>Order</c> (#1514). It must be
/// a scene's first layer; the HUD, the effect overlay and the glows are the scene's later layers. The background's scroll
/// may change line by line on either axis, as a described shape (#1468); its scrolls are scrolls, not rows already offset.
/// </summary>
public sealed partial record GameplaySceneLayer : DisplayLayer
{
    /// <summary>How the frame views the gameplay scene: scrolls, the layers shown and pixelation.</summary>
    public GameplaySceneView View { get; }
    /// <summary>The room's foreground and background, resolved from level data through the frame's scroll positions (#1346).</summary>
    public RoomBackgrounds Rooms { get; }
    /// <summary>How the background's scroll changes line by line; an axis no effect drives uses <see cref="GameplaySceneView.BackgroundScroll"/> on every line.</summary>
    public BackgroundLineScrolls BackgroundLineScrolls { get; }
    /// <summary>
    /// The bands of the gameplay screen that show their own choice of layers (#1514), top to bottom; the lines no band
    /// covers show <see cref="GameplaySceneView.ShownLayers"/>.
    /// </summary>
    internal ImmutableArray<ShownBand> Bands { get; }
}

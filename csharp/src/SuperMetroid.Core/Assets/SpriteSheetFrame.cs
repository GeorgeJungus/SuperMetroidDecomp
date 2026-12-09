namespace SuperMetroid.Core.Assets;

/// <summary>One frame of a sprite sheet: its rectangle on the sheet and the point of it that lands on the draw's origin.</summary>
public sealed partial record SpriteSheetFrame
{
    /// <summary>The image the frame is cut from.</summary>
    public SpriteImage Sheet { get; }

    /// <summary>The rectangle's top-left pixel on the sheet.</summary>
    public Position16<ImagePixels> Corner { get; }

    /// <summary>The rectangle's width and height.</summary>
    public Extent16<ImagePixels> Size { get; }

    /// <summary>The point of the rectangle, from its top-left pixel, that lands on the draw's origin.</summary>
    public Offset16<ImagePixels> Origin { get; }

    /// <summary>
    /// Where a gameplay draw of the frame sits among the room's layers (#1514), as the import decided from where the game
    /// draws the frame as a whole; null for a frame that is not an actor's, such as a picture of a layer's blocks, and for
    /// an empty frame.
    /// </summary>
    public ActorDepth? Depth { get; init; }
}

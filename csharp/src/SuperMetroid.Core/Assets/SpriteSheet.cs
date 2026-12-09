namespace SuperMetroid.Core.Assets;

/// <summary>
/// An installed sprite sheet: one pre-coloured image, the named frames cut from it, and the names of the frames its family
/// draws that show nothing (#1513). The import pipeline decides a frame shows nothing when its composition inks no pixel,
/// so the sheet holds no picture for it and the draw that chooses it draws nothing.
/// </summary>
public sealed partial class SpriteSheet
{
    /// <summary>The sheet image.</summary>
    public SpriteImage Image { get; }
}

using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Frontend.Intro.Artwork;

/// <summary>
/// Visual-only frame lookup for cinematic sprite actors. The actor still owns its animation, timing and position; the
/// presentation supplies only the frame, published wherever its origin lies for the display to clip (#1587).
/// </summary>
public interface IIntroCinematicSpritePresentation
{
}

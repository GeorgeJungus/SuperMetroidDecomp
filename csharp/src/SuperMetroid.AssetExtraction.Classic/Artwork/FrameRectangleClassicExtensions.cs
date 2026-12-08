using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The members of <see cref="FrameRectangle"/> only the classic game's installation uses.</summary>
internal static partial class FrameRectangleClassicExtensions
{
    extension(FrameRectangle frameRectangle)
    {
        /// <summary>Whether the rectangle lies wholly inside an image of <paramref name="image"/>.</summary>
        internal bool LiesInside(Extent16<ImagePixels> image) => frameRectangle.Corner.X + frameRectangle.Size.X <= image.X && frameRectangle.Corner.Y + frameRectangle.Size.Y <= image.Y;
    }
}

using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The members of <see cref="InstalledPictureReferenceDocument"/> only the classic game's installation uses.</summary>
internal static partial class InstalledPictureReferenceDocumentClassicExtensions
{
    extension(InstalledPictureReferenceDocument installedPictureReferenceDocument)
    {
        /// <summary>
        /// The rectangles the picture fills on the sheet image of a frame whose rectangle is <paramref name="frame"/>: the one
        /// place it lies (<see cref="PlacedIn"/>), or each period of the rectangle where it <see cref="Repeats"/>.
        /// </summary>
        internal IEnumerable<FrameRectangle> PlacesIn(FrameRectangle frame)
        {
            if (!installedPictureReferenceDocument.Repeats)
            {
                yield return installedPictureReferenceDocument.PlacedIn(frame.Corner);
                yield break;
            }
            for (int y = 0; y < frame.Size.Y; y += installedPictureReferenceDocument.Size.Y)
            {
                for (int x = 0; x < frame.Size.X; x += installedPictureReferenceDocument.Size.X)
                    yield return new FrameRectangle(Position16<ImagePixels>.Of(frame.Corner.X + x, frame.Corner.Y + y), installedPictureReferenceDocument.Size);
            }
        }

        /// <summary>Whether a repeating picture tiles a frame rectangle of <paramref name="frameSize"/>: it starts at its corner and its size divides it.</summary>
        internal bool TilesExactly(Extent16<ImagePixels> frameSize) =>
            installedPictureReferenceDocument.Offset == default && installedPictureReferenceDocument.Size.X > 0 && installedPictureReferenceDocument.Size.Y > 0 && frameSize.X % installedPictureReferenceDocument.Size.X == 0 && frameSize.Y % installedPictureReferenceDocument.Size.Y == 0;

        /// <summary>The picture's rectangle on its page.</summary>
        internal FrameRectangle OnPage() => new(installedPictureReferenceDocument.Corner, installedPictureReferenceDocument.Size);

        /// <summary>
        /// The rectangle the picture fills on the sheet image of a frame whose rectangle's top-left pixel is
        /// <paramref name="frameCorner"/>.
        /// </summary>
        internal FrameRectangle PlacedIn(Position16<ImagePixels> frameCorner) =>
            new(Position16<ImagePixels>.Of(frameCorner.X + installedPictureReferenceDocument.Offset.X, frameCorner.Y + installedPictureReferenceDocument.Offset.Y), installedPictureReferenceDocument.Size);

        /// <summary>Whether the picture lies wholly inside a frame rectangle of <paramref name="frameSize"/>.</summary>
        internal bool LiesInside(Extent16<ImagePixels> frameSize) =>
            installedPictureReferenceDocument.Offset.X >= 0 && installedPictureReferenceDocument.Offset.Y >= 0 && new FrameRectangle(Position16<ImagePixels>.Of(installedPictureReferenceDocument.Offset.X, installedPictureReferenceDocument.Offset.Y), installedPictureReferenceDocument.Size).LiesInside(frameSize);
    }
}

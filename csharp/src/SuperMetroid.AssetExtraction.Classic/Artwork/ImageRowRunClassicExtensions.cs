namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The members of <see cref="ImageRowRun"/> only the classic game's installation uses.</summary>
internal static partial class ImageRowRunClassicExtensions
{
    extension(ImageRowRun imageRowRun)
    {
        /// <summary>The run spanning this run and <paramref name="other"/>.</summary>
        internal ImageRowRun Spanning(ImageRowRun other) => new(Math.Min(imageRowRun.First, other.First), Math.Max(imageRowRun.Last, other.Last));
    }
}

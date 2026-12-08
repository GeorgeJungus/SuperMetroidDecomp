using SuperMetroid.Core;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The members of <see cref="CorpsePictureDocument"/> only the classic game's installation uses.</summary>
internal static partial class CorpsePictureDocumentClassicExtensions
{
    extension(CorpsePictureDocument corpsePictureDocument)
    {
        /// <summary>The placement the manifest spells.</summary>
        internal CorpsePicturePlacement Placement() => new(corpsePictureDocument.Top);
    }
}

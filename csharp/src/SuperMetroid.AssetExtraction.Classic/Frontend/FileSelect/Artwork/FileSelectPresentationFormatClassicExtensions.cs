using SuperMetroid.Core.Frontend.FileSelect.Artwork;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.FileSelect;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;

/// <summary>The members of <see cref="FileSelectPresentationFormat"/> only the classic game's installation uses.</summary>
public static partial class FileSelectPresentationFormatClassicExtensions
{
    extension(FileSelectPresentationFormat)
    {
        /// <summary>Every frame of the file-select sheet: each sprite the document names, then each file-copy arrow.</summary>
        public static IEnumerable<string> SheetFrames =>
            FileSelectPresentationFormat.SpriteNames.Concat(FileCopyArrowDefinitions.Shapes.Select(FileCopyArrowDefinitions.FrameName));
    }
}

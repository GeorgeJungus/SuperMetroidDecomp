
using SuperMetroid.Core;
namespace SuperMetroid.AssetExtraction.Installation;

/// <summary>The members of <see cref="InstalledSheetFamily"/> only the classic game's installation uses.</summary>
internal static partial class InstalledSheetFamilyClassicExtensions
{
    extension(InstalledSheetFamily installedSheetFamily)
    {
        /// <summary>The family's directory name, which orders it among the families the store writes.</summary>
        internal string DirectoryName => Path.GetFileName(Path.TrimEndingDirectorySeparator(Path.GetFullPath(installedSheetFamily.Directory)));
    }
}

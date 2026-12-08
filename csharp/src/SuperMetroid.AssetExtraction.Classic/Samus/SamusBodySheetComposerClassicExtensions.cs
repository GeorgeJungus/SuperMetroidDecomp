using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Installation;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusBodySheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class SamusBodySheetComposerClassicExtensions
{
    extension(SamusBodySheetComposer)
    {
        /// <summary>
        /// The names of the frames the body sheet installed under <paramref name="content"/> holds, pictured or showing nothing:
        /// every body frame the installed body names (#1638), which reads no import data.
        /// </summary>
        /// <param name="content">The installation's content directory.</param>
        internal static IReadOnlyList<string> FrameNames(string content)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(content);
            return [.. SamusBodyArtworkFiles.Load(Path.Combine(content, GameInstallationLayout.SamusBodyDirectoryName))
                .Frames.Select(frame => frame.Name)];
        }
    }
}

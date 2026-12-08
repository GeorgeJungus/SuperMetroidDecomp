using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Video;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="GrappleSheetComposer"/> only the classic game's installation uses.</summary>
internal static partial class GrappleSheetComposerClassicExtensions
{
    extension(GrappleSheetComposer)
    {
        /// <summary>Every frame the grapple sheet holds.</summary>
        internal static IEnumerable<string> Frames =>
            GrappleSheetDefinitions.Endpoint.Select(GrappleSheets.EndpointFrame)
                .Concat(GrappleSheetComposer.RopeOrientations.SelectMany(orientation =>
                    GrappleSheetDefinitions.RopePattern.SelectMany(picture =>
                        GrappleSheetComposer.RopeMirrors.Select(mirror => GrappleSheets.RopeFrame(orientation, picture, mirror)))));
    }
}

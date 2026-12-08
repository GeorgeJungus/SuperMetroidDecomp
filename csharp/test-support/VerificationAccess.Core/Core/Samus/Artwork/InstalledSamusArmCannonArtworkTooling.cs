using SuperMetroid.AssetExtraction.Samus;

namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>Development-tool loading of <see cref="SamusArmCannonSourceArtwork"/>; never linked by player hosts.</summary>
internal static class InstalledSamusArmCannonArtworkTooling
{
    /// <summary>The cover placement of a validated placement document.</summary>
    public static SamusArmCannonSourceArtwork Compile(SamusArmCannonArtworkDocument document) =>
        SamusArmCannonSourceArtwork.FromPlacement(SamusArmCannonSourceArtwork.CompilePlacement(Ensure.NotNull(document)));
}

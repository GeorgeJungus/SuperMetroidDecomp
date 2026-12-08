using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Installs the projectile presentation documents, which the player edits in place, with no manifest (#1693): each document
/// names its own format and the installation receipt the cartridge. The beam, trail and grapple characters (#1636), the
/// beam colours the projectile and frozen-enemy sheets are pre-coloured in (#1637), the Hyper Beam's colour cycle Samus's
/// sheets are pre-coloured in (#1693) and the projectile, flare, trail and grapple compositions, whose parts are the
/// original's packed sprite placements (#1638), are decoded from the cartridge with them (<see cref="Decode"/>) and never
/// installed.
/// </summary>
public static partial class ProjectilePresentationFiles
{

    /// <summary>
    /// The projectile presentation decoded from the cartridge: the documents the installation holds, compiled, with the
    /// beam, trail and grapple characters, the beam colours, the Hyper Beam's colour cycle and the compositions.
    /// </summary>
    internal static ImportProjectileArtwork Decode(ISnesAddressSpace bus)
    {
        InstalledBeamPalettes beamPalettes = BeamPaletteExtractor.Decode(bus);
        HyperBeamFxColours hyperBeamFxColors = HyperBeamFxColorExtractor.Decode(bus).ToColours();
        return new ImportProjectileArtwork(
            ChargeFlarePlacementFile.Compile(ChargeFlarePlacementExtractor.Document(bus)),
            new InstalledGrapplePresentation(ChargeFlarePlacementFile.CompileGrapple(GrappleFlarePlacementExtractor.Document(bus)),
                GrappleSwingFrameFile.Compile(GrappleSwingFrameExtractor.Document(bus))),
            ProjectileFrameBindingFile.Compile(ProjectileFrameBindingExtractor.Document(bus)),
            BeamTileCatalog.FromAtlases(BeamTileExtractor.Decode(bus), beamPalettes, hyperBeamFxColors),
            beamPalettes,
            hyperBeamFxColors,
            ProjectileTrailAtlasExtractor.Decode(bus),
            GrappleTileExtractor.Decode(bus),
            new ProjectileCompositions(ProjectileSpriteExtractor.Decode(bus),
                ChargeFlareSpriteExtractor.Decode(bus),
                ProjectileTrailExtractor.Decode(bus),
                GrappleSpriteExtractor.Decode(bus),
                HitBurstSpriteExtractor.Decode(bus)));
    }
}

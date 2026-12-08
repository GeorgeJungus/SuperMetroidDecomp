using SuperMetroid.AssetExtraction.Samus;
using SuperMetroid.AssetExtraction.Samus.Artwork;
namespace SuperMetroid.Core.Samus.Artwork;

/// <summary>Verification access to <see cref="BeamTileCatalog"/> members production does not use.</summary>
internal static class BeamTileCatalogAccess
{
    /// <summary>Builds a focused beam catalog from decoded beam sheets and optional palette catalogs.</summary>
    extension(BeamTileCatalog)
    {
        /// <summary>The catalog of <paramref name="sheets"/>, each beam selection's decoded characters.</summary>
        internal static BeamTileCatalog Load(IReadOnlyDictionary<global::SuperMetroid.Core.Progression.SamusBeamCombination, BeamTileAtlas> sheets,
            InstalledBeamPalettes? palettes = null, HyperBeamFxColours? hyperBeamFxColors = null) =>
            new global::SuperMetroid.AssetExtraction.Samus.BeamTileCatalog(sheets, palettes, hyperBeamFxColors);
    }
    /// <summary>Exposes <see cref="BeamTileCatalog"/> state that only verification reads.</summary>
    extension(BeamTileCatalog self)
    {
        /// <summary>Resolves restored native beam uploads through installed artwork, without ROM DMA.</summary>
        public bool TryResolve(int sourceAddress, int byteCount, out ReadOnlyMemory<byte> data)
        {
            if (!Enum.IsDefined((BeamTileSource)sourceAddress) || byteCount != BeamTileAtlasDefinitions.ByteCount)
            {
                data = default;
                return false;
            }
            data = self.Resolve(BeamTileAtlasDefinitionsConstants.LegacySelectionFor((BeamTileSource)sourceAddress));
            return true;
        }
    }
}

using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Editable charge-flare compositions, independent of cadence, placement and projectile physics.</summary>
public sealed partial class ChargeFlareSprites
{
    /// <summary>Installed OAM parts keyed by the distinct flare compositions.</summary>
    internal readonly InstalledProjectileSprites sprites;
    /// <summary>Keeps the compiled compositions separate from the flare's cadence and placement.</summary>
    private ChargeFlareSprites(InstalledProjectileSprites sprites) => this.sprites = sprites;

    /// <summary>Compiles the flare compositions <paramref name="document"/> holds.</summary>
    internal static ChargeFlareSprites Compile(ProjectileSpriteDocument document)
        => new(InstalledProjectileSprites.Compile(document, ChargeFlareSpriteDefinitions.All));

    /// <summary>Flare composition <paramref name="composition"/> as a whole frame over the standard OBJ page.</summary>
    public SpriteFrame Frame(ProjectileSpriteId composition) => sprites.Frame(composition);
}

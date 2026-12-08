using SuperMetroid.AssetExtraction.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// What the cartridge holds, decoded: each part when first asked for, once, on whichever thread asks first, and kept. The
/// classic game's installation and the Rebirth game's assets are each made from these parts, and what composes their
/// sheets reads the parts themselves: nothing decoded is written out to be read back.
/// </summary>
internal sealed partial class DecodedCartridge
{
    /// <summary>The starting gameplay colours and the common sprite colours.</summary>
    private readonly Lazy<GameplayBasePalette> _gameplayBasePalettes;

    /// <summary>Decodes the parts of <paramref name="cartridge"/>, each as it is first asked for.</summary>
    internal DecodedCartridge(CartridgeImportAddressSpace cartridge)
    {
        Cartridge = Ensure.NotNull(cartridge);
        _gameplayBasePalettes = new(() => GameplayBasePaletteDecoder.Decode(Cartridge));
    }

    /// <summary>The cartridge the parts are decoded from; it is read, never written.</summary>
    internal CartridgeImportAddressSpace Cartridge { get; }

    /// <summary>The starting gameplay colours and the common sprite colours, which pre-colour the sheets that show them.</summary>
    internal GameplayBasePalette GameplayBasePalettes => _gameplayBasePalettes.Value;
}

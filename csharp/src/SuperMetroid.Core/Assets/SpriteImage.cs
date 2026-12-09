using System.Collections.Immutable;

namespace SuperMetroid.Core.Assets;

/// <summary>
/// A finished, pre-coloured image the installation provides: a sheet of an actor's frames or one part's image, or a
/// sheet of a room tileset's blocks (#1633). A pixel is only its colour: alpha zero is clear, and a clear pixel's RGB is
/// the colour it keeps of its own. A shade recolours the pixels by the colour they hold (<see cref="ColourKey"/>); where
/// pixels of one colour recolour differently, the sheet's recolour-region map tells them apart. Where a picture blends in
/// some pixels and not others when drawn as a sprite, the sheet's blend map says which.
/// </summary>
public sealed partial class SpriteImage
{
    /// <summary>
    /// The pixels and the maps, decoded when first read: an installation's stock images are checked when it opens, so
    /// decoding every sheet up front only cost the time and memory of images nothing draws (#1430).
    /// </summary>
    private readonly Lazy<DecodedImage> content;

    /// <summary>The image's installed name.</summary>
    public string Name { get; }

    /// <summary>The image's width and height in pixels.</summary>
    public Extent16<ImagePixels> Size { get; }

    /// <summary>
    /// The image's distinct colour keys: each colour its visible pixels hold with its recolour region, in the order its pixels
    /// first show them, then the backdrop's where no visible pixel holds it. Clear pixels hold no key. A shading shows one
    /// colour for each (<c>PictureShading.KeyColours(SpriteImage, IColourBlend)</c>).
    /// </summary>
    public ImmutableArray<ColourKey> ColourKeys => content.Value.Keys;

    /// <summary>The shades the import pre-coloured the image in besides its own colours (#1512).</summary>
    public ImmutableDictionary<PictureShade, PictureRecolouring> Shades { get; }

    /// <summary>What the image shows under <paramref name="shade"/>.</summary>
    /// <exception cref="InvalidDataException">The import did not pre-colour the image in that shade.</exception>
    public PictureRecolouring Shade(PictureShade shade) => Shades.TryGetValue(shade, out PictureRecolouring? recolouring) ? recolouring
        : throw new InvalidDataException($"Image {Name} was not pre-coloured in shade {shade.Key}.");

    /// <summary>An image's decoded pixels and maps with its colour keys.</summary>
    /// <param name="Source">The decoded pixels and maps.</param>
    /// <param name="Keys">The distinct colour keys in first-shown order.</param>
    /// <param name="Places">Each key's place among the keys.</param>
    private sealed partial record DecodedImage(SpriteImagePixels Source, ImmutableArray<ColourKey> Keys, Dictionary<ColourKey, int> Places);
}

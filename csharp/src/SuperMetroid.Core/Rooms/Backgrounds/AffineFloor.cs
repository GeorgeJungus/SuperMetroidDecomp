using System.Collections.Immutable;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Rooms.Backgrounds;

/// <summary>
/// A turning floor's picture (#1403, #1467, #1649, #2104): the floor's pre-coloured image, which the import composes once
/// as the whole floor, and the pictures of the floor's named states drawn over it, in order. A published affine transform
/// turns and scales it onto the screen. The floor is its image: its extent is the image's, and a floor that repeats beyond
/// its edges repeats with that period. Each picture drawn over it is placed by its frame's origin: drawn at the floor's
/// top-left corner, so its own top-left lands at the floor point the origin names, within the floor.
/// </summary>
public sealed partial class AffineFloor : IEquatable<AffineFloor>
{
    /// <summary>The floor's image: the whole floor.</summary>
    public SpriteSheetFrame Image { get; }

    /// <summary>The pictures of the floor's states drawn over the image, in drawing order.</summary>
    public ImmutableArray<SpriteSheetFrame> DrawnOver { get; }

    /// <summary>
    /// The shading every picture of the floor shows (#1512), or null for a gameplay room's floor, which shows the room's
    /// shading: a frontend screen's floor names its shading here, <see cref="PictureShading.Standard"/> where the screen
    /// shows no effect on it, and a backend refuses a frontend floor that names none.
    /// </summary>
    public PictureShading? Shading { get; init; }

    /// <summary>Whether <paramref name="other"/> lays the same pictures, whatever each shows them in.</summary>
    public bool SamePictures(AffineFloor? other) =>
        other is not null && ReferenceEquals(Image, other.Image) && DrawnOver.AsSpan().SequenceEqual(other.DrawnOver.AsSpan(), ReferenceEqualityComparer.Instance);

    /// <inheritdoc />
    public bool Equals(AffineFloor? other) => other is { } floor && SamePictures(floor) && Equals(Shading, floor.Shading);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Image, DrawnOver.Length);
}

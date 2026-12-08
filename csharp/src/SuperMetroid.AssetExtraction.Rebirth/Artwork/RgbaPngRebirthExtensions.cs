using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The members of <see cref="RgbaPng"/> only the Godot game's assets use.</summary>
public static partial class RgbaPngRebirthExtensions
{
    extension(RgbaPng)
    {
        /// <summary>
        /// Encodes a greyscale map as a PNG file's bytes, one byte a pixel, as <see cref="Encode"/> encodes a picture: each
        /// row by its best filter, compressed at the smallest size.
        /// </summary>
        /// <exception cref="ArgumentException">A dimension is zero or the value count does not match.</exception>
        internal static byte[] EncodeGrey(Extent16<ImagePixels> size, ReadOnlySpan<byte> greys, RgbaPngBuffers buffers)
        {
            Ensure.NotNull(buffers);
            if (size.X == 0 || size.Y == 0 || greys.Length != size.X * size.Y)
                throw new ArgumentException($"A {size.X}x{size.Y} map needs {size.X * size.Y} values, not {greys.Length}.", nameof(greys));
            return RgbaPng.EncodeRows(size, greys, 1, RgbaPng.GreyColourType, buffers);
        }

        /// <summary>Reads an 8-bit greyscale PNG, a map, as <see cref="Read"/> reads a picture: one byte a pixel, row by row from the top.</summary>
        /// <exception cref="InvalidDataException">The data is not a well-formed 8-bit greyscale, non-interlaced PNG.</exception>
        public static byte[] ReadGrey(Stream input, out Extent16<ImagePixels> size) => RgbaPng.ReadRows(input, out size, 1, RgbaPng.GreyColourType);
    }
}

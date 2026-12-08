using SuperMetroid.Core.Assets;
using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The members of <see cref="RgbaPng"/> only the classic game's installation uses.</summary>
public static partial class RgbaPngClassicExtensions
{
    extension(RgbaPng)
    {
        /// <summary>
        /// Reads only an RGBA PNG's size from its header chunk, which follows the signature, checking its CRC and form as
        /// <see cref="Read"/> does.
        /// </summary>
        /// <param name="input">The stream read from its current position; the caller keeps ownership.</param>
        /// <exception cref="InvalidDataException">The data does not begin with a well-formed 8-bit RGBA, non-interlaced PNG header.</exception>
        public static Extent16<ImagePixels> ReadSize(Stream input)
        {
            Ensure.NotNull(input);
            Span<byte> signature = stackalloc byte[8];
            input.ReadExactly(signature);
            if (!signature.SequenceEqual(RgbaPng.Signature))
                throw new InvalidDataException("Not a PNG image.");
            Span<byte> prefix = stackalloc byte[8];
            input.ReadExactly(prefix);
            if (BinaryPrimitives.ReadUInt32BigEndian(prefix) != RgbaPng.HeaderLength || Encoding.ASCII.GetString(prefix[4..]) != "IHDR")
                throw new InvalidDataException("The PNG has no header.");
            var payload = new byte[RgbaPng.HeaderLength];
            input.ReadExactly(payload);
            Span<byte> checksum = stackalloc byte[4];
            input.ReadExactly(checksum);
            if (RgbaPng.Crc(prefix[4..], payload) != BinaryPrimitives.ReadUInt32BigEndian(checksum))
                throw new InvalidDataException("PNG chunk IHDR fails its CRC.");
            return Header(payload);
        }

        /// <summary>Reads an RGBA PNG, checking every chunk's CRC and the image's form.</summary>
        /// <param name="input">The stream read from its current position; the caller keeps ownership.</param>
        /// <param name="size">The image's width and height.</param>
        /// <returns>The pixels, row by row from the top.</returns>
        /// <exception cref="InvalidDataException">The data is not a well-formed 8-bit RGBA, non-interlaced PNG.</exception>
        public static RgbaPixel[] Read(Stream input, out Extent16<ImagePixels> size)
        {
            const int channels = RgbaPng.PixelBytes;
            Ensure.NotNull(input);
            Span<byte> signature = stackalloc byte[8];
            input.ReadExactly(signature);
            if (!signature.SequenceEqual(RgbaPng.Signature))
                throw new InvalidDataException("Not a PNG image.");
            int width = 0, height = 0;
            using var data = new MemoryStream();
            Span<byte> prefix = stackalloc byte[8];
            Span<byte> checksum = stackalloc byte[4];
            while (true)
            {
                input.ReadExactly(prefix);
                uint length = BinaryPrimitives.ReadUInt32BigEndian(prefix);
                if (length > int.MaxValue)
                    throw new InvalidDataException("A PNG chunk is too long.");
                string type = Encoding.ASCII.GetString(prefix[4..]);
                var payload = new byte[length];
                input.ReadExactly(payload);
                input.ReadExactly(checksum);
                if (RgbaPng.Crc(prefix[4..], payload) != BinaryPrimitives.ReadUInt32BigEndian(checksum))
                    throw new InvalidDataException($"PNG chunk {type} fails its CRC.");
                if (type == "IHDR")
                {
                    Extent16<ImagePixels> header = Header(payload);
                    width = header.X;
                    height = header.Y;
                }
                else if (type == "IDAT")
                {
                    data.Write(payload);
                }
                else if (type == "IEND")
                {
                    break;
                }
            }
            if (width == 0)
                throw new InvalidDataException("The PNG has no header.");
            size = new Extent16<ImagePixels>(checked((ushort)width), checked((ushort)height));
            int stride = width * channels;
            data.Position = 0;
            // Each row is inflated and unfiltered as it is read, so the decoded image is the only image-sized allocation.
            using var zlib = new ZLibStream(data, CompressionMode.Decompress, leaveOpen: true);
            var bytes = new byte[stride * height];
            var previous = new byte[stride];
            var current = new byte[stride];
            Span<byte> filter = stackalloc byte[1];
            for (int row = 0; row < height; row++)
            {
                zlib.ReadExactly(filter);
                zlib.ReadExactly(current);
                Unfilter(filter[0], current, previous, channels);
                current.CopyTo(bytes.AsSpan(row * stride, stride));
                byte[] filtered = previous;
                previous = current;
                current = filtered;
            }
            // A pixel's four channels are laid out in the order the file stores them, as Encode writes them.
            return MemoryMarshal.Cast<byte, RgbaPixel>(bytes).ToArray();
        }
    }

    /// <summary>The width and height a header chunk names, which must describe an 8-bit RGBA, non-interlaced image.</summary>
    /// <exception cref="InvalidDataException">The header names another form or a size outside the supported one.</exception>
    private static Extent16<ImagePixels> Header(byte[] payload)
    {
        if (payload.Length != RgbaPng.HeaderLength || payload[8] != 8 || payload[9] != RgbaPng.RgbaColourType || payload[10] != 0 || payload[11] != 0 || payload[12] != 0)
            throw new InvalidDataException("Artwork PNGs are 8-bit RGBA without interlacing.");
        uint w = BinaryPrimitives.ReadUInt32BigEndian(payload), h = BinaryPrimitives.ReadUInt32BigEndian(payload.AsSpan(4));
        if (w is 0 or > RgbaPng.MaximumDimension || h is 0 or > RgbaPng.MaximumDimension)
            throw new InvalidDataException($"A {w}x{h} PNG is outside the supported size.");
        return new Extent16<ImagePixels>(checked((ushort)w), checked((ushort)h));
    }

    /// <summary>
    /// Reverses a row's PNG filter in place against the reconstructed row above: none, left, up, average or Paeth. A byte
    /// left of the row's first pixel, or above-left of it, is zero.
    /// </summary>
    /// <exception cref="InvalidDataException">The filter is none of the five.</exception>
    private static void Unfilter(byte filter, Span<byte> row, ReadOnlySpan<byte> above, int channels)
    {
        switch (filter)
        {
            case 0:
                return;
            case 1:
                for (int index = channels; index < row.Length; index++)
                    row[index] = unchecked((byte)(row[index] + row[index - channels]));
                return;
            case 2:
                for (int index = 0; index < row.Length; index++)
                    row[index] = unchecked((byte)(row[index] + above[index]));
                return;
            case 3:
                for (int index = 0; index < row.Length; index++)
                {
                    int left = index >= channels ? row[index - channels] : 0;
                    row[index] = unchecked((byte)(row[index] + (left + above[index]) / 2));
                }
                return;
            case 4:
                for (int index = 0; index < row.Length; index++)
                {
                    int left = index >= channels ? row[index - channels] : 0;
                    int upLeft = index >= channels ? above[index - channels] : 0;
                    row[index] = unchecked((byte)(row[index] + RgbaPng.Paeth(left, above[index], upLeft)));
                }
                return;
            default:
                throw new InvalidDataException($"Unknown PNG filter {filter}.");
        }
    }
}

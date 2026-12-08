using SuperMetroid.Core.Assets;
using System.Buffers.Binary;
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
            return RgbaPng.Header(payload);
        }
    }
}


using SuperMetroid.Core;
namespace SuperMetroid.AssetExtraction.Cartridge;

/// <summary>The members of <see cref="SupportedCartridge"/> only the classic game's installation uses.</summary>
public static partial class SupportedCartridgeClassicExtensions
{
    extension(SupportedCartridge)
    {
        /// <summary>
        /// Returns the binary source-revision digest stored in recordings and debugger states.
        /// Installed hosts use this catalog identity instead of reopening the private cartridge
        /// file solely to hash bytes that the installer already verified.
        /// </summary>
        public static byte[] CreateSha256Digest() => Convert.FromHexString(SupportedCartridge.Sha256);
    }
}

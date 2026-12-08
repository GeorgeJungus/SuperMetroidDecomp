
using SuperMetroid.Core.Progression;
namespace SuperMetroid.AssetExtraction.Progression;

/// <summary>The members of <see cref="AreaNumberCodec"/> only the classic game's installation uses.</summary>
public static partial class AreaNumberCodecClassicExtensions
{
    extension(AreaNumberCodec)
    {
        /// <summary>The number of areas the cartridge numbers.</summary>
        public static int Count => AreaNumberCodec.Numbered.Length;
    }
}

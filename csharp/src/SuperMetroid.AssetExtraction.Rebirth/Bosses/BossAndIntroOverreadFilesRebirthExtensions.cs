using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>The members of <see cref="BossAndIntroOverreadFiles"/> only the Godot game's assets use.</summary>
internal static partial class BossAndIntroOverreadFilesRebirthExtensions
{
    extension(BossAndIntroOverreadFiles)
    {
        /// <summary>Every boss and intro over-read, decoded from the cartridge.</summary>
        /// <param name="bus">Cartridge source for the reads.</param>
        internal static BossAndIntroOverreadServices Decode(ISnesAddressSpace bus)
        {
            Ensure.NotNull(bus);
            return BossAndIntroOverreadFiles.Services(BossAndIntroOverreadDecoding.Decode(bus));
        }
    }
}

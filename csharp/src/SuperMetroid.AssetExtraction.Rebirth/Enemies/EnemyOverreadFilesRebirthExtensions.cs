using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Enemies;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The members of <see cref="EnemyOverreadFiles"/> only the Godot game's assets use.</summary>
internal static partial class EnemyOverreadFilesRebirthExtensions
{
    extension(EnemyOverreadFiles)
    {
        /// <summary>Every enemy over-read, decoded from the cartridge.</summary>
        /// <param name="bus">Cartridge source for the reads.</param>
        internal static EnemyOverreadServices Decode(ISnesAddressSpace bus)
        {
            Ensure.NotNull(bus);
            return EnemyOverreadFiles.Build(EnemyOverreadDecoding.Decode(bus));
        }
    }
}

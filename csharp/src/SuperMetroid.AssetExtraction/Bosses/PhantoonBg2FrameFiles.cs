using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Extracts Phantoon's BG2 visual streams without its physical hitbox lists.</summary>
internal static partial class PhantoonBg2FrameFiles
{
    /// <summary>Reads the selected Phantoon BG2 streams from their native bank and validates the expected component and version limits.</summary>
    internal static EnemyBg2FrameDocument Document(ISnesAddressSpace bus) =>
        EnemyBg2FrameFiles.Document(bus,
            PhantoonBg2FrameDefinitions.Frames,
            PhantoonBg2FrameDefinitions.Version,
            PhantoonBg2FrameDefinitions.MaximumComponents, "Phantoon");

    /// <summary>The frames' document, as the installation files it.</summary>
    internal static byte[] Extract(ISnesAddressSpace bus) => EnemyBg2FrameFiles.Write(Document(bus));

    /// <summary>The frames, decoded in memory.</summary>
    internal static PhantoonBg2FrameCatalog Decode(ISnesAddressSpace bus) => PhantoonBg2FrameCatalog.Compile(Document(bus));
}

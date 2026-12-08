using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Imports BG2 streams only; OAM limbs use the common extended-frame importer.</summary>
internal static partial class MotherBrainBodyBg2FrameFiles
{
    /// <summary>Imports the body BG2 stream while accepting OAM components interleaved in its native frame records.</summary>
    internal static EnemyBg2FrameDocument Document(ISnesAddressSpace bus) =>
        EnemyBg2FrameFiles.Document(bus, MotherBrainBodyBg2FrameDefinitions.Frames,
        MotherBrainBodyBg2FrameDefinitions.Version,
        MotherBrainBodyBg2FrameDefinitions.MaximumComponents, "Mother Brain body",
        allowMixedOam: true);

    /// <summary>The frames' document, as the installation files it.</summary>
    internal static byte[] Extract(ISnesAddressSpace bus) => EnemyBg2FrameFiles.Write(Document(bus));

    /// <summary>The frames, decoded in memory.</summary>
    internal static MotherBrainBodyBg2FrameCatalog Decode(ISnesAddressSpace bus) => MotherBrainBodyBg2FrameCatalog.Compile(Document(bus));
}

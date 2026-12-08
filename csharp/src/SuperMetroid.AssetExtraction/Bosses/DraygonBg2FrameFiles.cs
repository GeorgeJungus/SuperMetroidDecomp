using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Extracts Draygon's BG2 appearance, excluding native collision lists.</summary>
internal static partial class DraygonBg2FrameFiles
{
    /// <summary>Decodes Draygon's defined BG2 tilemap streams into the installed frame JSON bytes.</summary>
    internal static EnemyBg2FrameDocument Document(ISnesAddressSpace bus) =>
        EnemyBg2FrameFiles.Document(bus,
            DraygonBg2FrameDefinitions.Frames,
            DraygonBg2FrameDefinitions.Version,
            DraygonBg2FrameDefinitions.MaximumComponents, "Draygon");

    /// <summary>The frames' document, as the installation files it.</summary>
    internal static byte[] Extract(ISnesAddressSpace bus) => EnemyBg2FrameFiles.Write(Document(bus));

    /// <summary>The frames, decoded in memory.</summary>
    internal static DraygonBg2FrameCatalog Decode(ISnesAddressSpace bus) => DraygonBg2FrameCatalog.Compile(Document(bus));
}

using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>
/// Installed Phantoon BG2 presentation; only visual tilemap writes are editable.
/// Physical hitboxes and native frame timing remain engine-owned.
/// </summary>
public sealed partial class PhantoonBg2FrameCatalog
{
    /// <summary>The frames' writes, compiled and indexed by native extended-frame roots.</summary>
    internal EnemyBg2FrameCatalog Writes { get; }

    /// <summary>Wraps validated BG2 frame writes without changing engine-owned timing or hitboxes.</summary>
    private PhantoonBg2FrameCatalog(EnemyBg2FrameCatalog frames) => Writes = frames;

    /// <summary>Compiles the frames' document to the catalog.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static PhantoonBg2FrameCatalog Compile(EnemyBg2FrameDocument document) =>
        new(EnemyBg2Frames.Compile(document, PhantoonBg2FrameDefinitions.Frames, PhantoonBg2FrameDefinitions.Version, "Phantoon"));
}

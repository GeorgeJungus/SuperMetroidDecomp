using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Editable BG2 writes for Crocomire's mixed fight-body frames.</summary>
public sealed partial class CrocomireBg2FrameCatalog
{
    /// <summary>The frames' writes, compiled and indexed by native extended-frame roots.</summary>
    internal EnemyBg2FrameCatalog Writes { get; }

    /// <summary>Retains the validated frame catalog after loading its complete pointer set.</summary>
    private CrocomireBg2FrameCatalog(EnemyBg2FrameCatalog frames) => Writes = frames;

    /// <summary>Compiles the frames' document to the catalog.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static CrocomireBg2FrameCatalog Compile(EnemyBg2FrameDocument document) =>
        new(EnemyBg2Frames.Compile(document, CrocomireBg2FrameDefinitions.Frames, CrocomireBg2FrameDefinitions.Version, "Crocomire"));
}

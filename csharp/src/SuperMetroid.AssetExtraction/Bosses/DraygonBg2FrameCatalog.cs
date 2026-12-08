using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>
/// Installed Draygon BG2 tilemap presentation. The $A5 instruction selector,
/// collision geometry, and callback records are not editable visual data.
/// </summary>
public sealed partial class DraygonBg2FrameCatalog
{
    /// <summary>The frames' writes, compiled and indexed by native extended-frame roots.</summary>
    internal EnemyBg2FrameCatalog Writes { get; }

    /// <summary>Wraps the validated common BG2 catalog after Draygon's required poses have been admitted.</summary>
    private DraygonBg2FrameCatalog(EnemyBg2FrameCatalog frames) => Writes = frames;

    /// <summary>Compiles the frames' document to the catalog.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static DraygonBg2FrameCatalog Compile(EnemyBg2FrameDocument document) =>
        new(EnemyBg2Frames.Compile(document, DraygonBg2FrameDefinitions.Frames, DraygonBg2FrameDefinitions.Version, "Draygon"));
}

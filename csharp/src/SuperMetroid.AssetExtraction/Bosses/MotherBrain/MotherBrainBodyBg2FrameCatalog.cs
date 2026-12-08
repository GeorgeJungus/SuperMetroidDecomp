using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>
/// Installed BG2 half of Mother Brain's sixteen mixed body poses. Visual tile
/// references and ordered runs are editable; body position, scroll, instruction
/// timing, AI and collision geometry remain compiled gameplay state.
/// </summary>
public sealed partial class MotherBrainBodyBg2FrameCatalog
{
    /// <summary>The frames' writes, compiled and indexed by native extended-frame roots.</summary>
    internal EnemyBg2FrameCatalog Writes { get; }

    /// <summary>Wraps the validated common BG2 catalog after all required Mother Brain poses have been admitted.</summary>
    private MotherBrainBodyBg2FrameCatalog(EnemyBg2FrameCatalog frames) => Writes = frames;

    /// <summary>Compiles the frames' document to the catalog.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static MotherBrainBodyBg2FrameCatalog Compile(EnemyBg2FrameDocument document) =>
        new(EnemyBg2Frames.Compile(document, MotherBrainBodyBg2FrameDefinitions.Frames, MotherBrainBodyBg2FrameDefinitions.Version, "Mother Brain body"));
}

using Engine.Content;

namespace Game;

/// <summary>
/// This game's assets made by the asset extractor from the player's own ROM: what the player is asked for, and how the
/// extractor's counts are shown as the setup screen's bar. The Android game carries the extractor and has it make them
/// (<see cref="RomAssets"/>); a computer's game has the extractor's program, shipped beside it, make them
/// (<see cref="ExtractorProgramAssets"/>).
/// </summary>
public abstract class ExtractorAssets : AssetsMaker
{
    /// <inheritdoc/>
    public override string Asks => "Choose your Super Metroid ROM.";

    /// <inheritdoc/>
    public override IReadOnlyList<string> Filters => ["*.smc", "*.sfc"];

    /// <summary>
    /// Tells the setup screen the extractor's progress as one length and a line of counts. The extractor reports one
    /// at a time: what it is doing, how many parts of the writing have started of how many there are, and how many
    /// files are written.
    /// </summary>
    protected sealed class Bar(IProgress<MakingProgress> steps)
    {
        /// <summary>Shows one of the extractor's reports.</summary>
        public void Report(string doing, int part, int parts, int files)
        {
            // A part of the writing is counted done as the next starts.
            float written = Math.Max(part - 1, 0) / (float)parts;
            steps.Report(new MakingProgress(doing, written, $"{files:N0} files written"));
        }
    }
}

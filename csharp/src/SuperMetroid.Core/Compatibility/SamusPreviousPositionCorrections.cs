
namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// How this update corrects the camera's record of where Samus was, before its scrolling measures how far she moved
/// (#2562). Owners that run before the scrolling write her previous whole position (a pose's collision correction, facing
/// forward's lift, a shinespark's lag, the gunship or a suit pickup placing her, Kraid's arena, the scrolling-speed cap),
/// a feet alignment after a pose change shifts its height, and Mother Brain's rainbow-beam push hides its fraction of a pixel
/// movement from it (<c>RainbowBeamCameraCheckpoint</c>). The scrolling hands the record over once, with every
/// correction applied, and the next update starts with none.
/// </summary>
/// <remarks>
/// Evidence: the game's owners that run before the scrolling write Samus's previous position in place, and its
/// scrolling reads the written position when it measures her movement. The record here is the camera's from the frame
/// boundary, which the update samples before any owner runs, so the corrections are kept here, beside Samus, and applied
/// to the sampled record where the scrolling reads it.
/// </remarks>
public sealed partial class SamusPreviousPositionCorrections
{
    /// <summary>The previous whole-pixel Y a correction wrote this update, or null when none did.</summary>
    private int? _y;

    /// <summary>How far the feet alignments since the last written height have moved the previous height.</summary>
    private int _feetShift;

    /// <summary>
    /// Writes Samus's previous whole Y, as a pose's collision correction or facing forward's lift does; the record's
    /// fraction of a pixel is kept, and the write discards any earlier feet alignment this update.
    /// </summary>
    internal void WriteY(int y)
    {
        _y = y;
        _feetShift = 0;
    }
}

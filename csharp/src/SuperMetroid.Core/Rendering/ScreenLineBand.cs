namespace SuperMetroid.Core.Rendering;

/// <summary>
/// A band of whole screen lines the full width of the screen (#1468), from <see cref="FirstLine"/> up to
/// <see cref="EndLine"/>; a band whose ends meet shows nothing.
/// </summary>
public readonly partial record struct ScreenLineBand
{
    /// <summary>The first line of the band.</summary>
    public int FirstLine { get; }

    /// <summary>The line after the band's last line.</summary>
    public int EndLine { get; }
}

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// The part of the screen an effect applies to (#1468): the union of up to <c>MaximumShapes</c> shapes, limited
/// to the screen lines from <see cref="FirstLine"/> up to <see cref="EndLine"/>. The backend tests each pixel against
/// the shapes; a window without shapes covers nothing.
/// </summary>
public sealed partial record ScreenWindow
{
    /// <summary>The window's own copy of its shapes.</summary>
    private readonly WindowShape[] shapes;

    /// <summary>The first screen line the window covers.</summary>
    public int FirstLine { get; }

    /// <summary>The screen line after the last one the window covers.</summary>
    public int EndLine { get; }

    /// <summary>Whether both windows join the same shapes, in the same order, over the same lines.</summary>
    public bool Equals(ScreenWindow? other) =>
        other is not null && FirstLine == other.FirstLine && EndLine == other.EndLine && shapes.SequenceEqual(other.shapes);

    /// <summary>A hash of the window's lines and its first shape.</summary>
    public override int GetHashCode() => HashCode.Combine(FirstLine, EndLine, shapes.Length == 0 ? null : shapes[0]);
}

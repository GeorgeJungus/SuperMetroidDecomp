namespace SuperMetroid.Core.Rendering;

/// <summary>
/// A plane's scroll on one axis that changes from screen line to screen line, described by its shape (#1468): a sine
/// wave (<see cref="ScrollWave"/>), a waveform of samples (<c>SampledScrollWave</c>), a stretch
/// (<c>ScrollStretch</c>) or a list of bands (<c>ScrollBands</c>). The backend's shader evaluates the shape
/// line by line; nothing keeps a table of lines.
/// </summary>
public abstract partial record LineScroll
{
}

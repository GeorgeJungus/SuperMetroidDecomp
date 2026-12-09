using System.Collections.Immutable;

namespace SuperMetroid.Core.Assets;

/// <summary>
/// The pixels a picture hides as it is drawn (#1652, #2478): for each pixel of the picture, in reading order, whether it
/// shows nothing. A dissolve that erases an illustration step by step hides its pixels here, so the illustration is stored
/// once and shown at every step.
/// </summary>
public sealed partial class HiddenPicturePixels
{
}

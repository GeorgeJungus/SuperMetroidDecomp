namespace SuperMetroid.Core.Assets;

/// <summary>
/// How a rotting corpse's picture shows as its own rot has left it (#1539): the picture row each of its pixel rows shows,
/// across the whole picture, or none where the rot has cleared it. The corpse's sheet holds each of its frames once, and the
/// frame is drawn through these rows, so the rot moves the picture's rows as it is drawn.
/// </summary>
public sealed partial class CorpseRotPicture
{
}

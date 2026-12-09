namespace SuperMetroid.Core.Spatial;

/// <summary>
/// Where the gameplay screen shows the room and its actors, stated once (#2573): the camera places every actor, an actor
/// at the camera's row showing on the screen's top line, and every actor's picture is drawn to stand a row lower against
/// the room than the room row its place names. So the screen shows the room from the row below the camera's, and actors
/// stand on their floors as their pictures are drawn to.
/// </summary>
public static partial class RoomView
{
    /// <summary>The room row the screen's top line shows against a camera on the signed row <paramref name="cameraRow"/>.</summary>
    public static int ShownRow(int cameraRow) => cameraRow + 1;
}

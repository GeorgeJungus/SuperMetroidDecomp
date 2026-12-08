using Godot;

namespace Engine.Content;

/// <summary>
/// One of the eight ways a picture can be turned over or around (#4749): every chain of flips and rotations is one of
/// them. A picture is stored once for all its turns, and a name that shows it turned is listed with the turn that makes
/// what it shows from the file (<see cref="PictureNames"/>), which the library turns it by as it reads it.
/// </summary>
public enum PictureTurn
{
    /// <summary>As it is.</summary>
    None,

    /// <summary>Flipped left for right: <c>flip_x</c>.</summary>
    FlipX,

    /// <summary>Flipped top for bottom: <c>flip_y</c>.</summary>
    FlipY,

    /// <summary>Turned half way round: <c>rotate_180</c>.</summary>
    Rotate180,

    /// <summary>Turned a quarter clockwise, its top to its right: <c>rotate_clockwise</c>.</summary>
    RotateClockwise,

    /// <summary>Turned a quarter anticlockwise, its top to its left: <c>rotate_anticlockwise</c>.</summary>
    RotateAnticlockwise,

    /// <summary>Flipped over the diagonal from its top left corner, its rows made its columns: <c>transpose</c>.</summary>
    Transpose,

    /// <summary>Flipped over the diagonal from its top right corner: <c>transverse</c>.</summary>
    Transverse,
}

/// <summary>Reading and turning by a <see cref="PictureTurn"/>.</summary>
public static class PictureTurns
{
    /// <summary>The turn named <paramref name="name"/> in the list of the pictures' names, or null for a name of none.</summary>
    public static PictureTurn? Named(string name) => name switch
    {
        "flip_x" => PictureTurn.FlipX,
        "flip_y" => PictureTurn.FlipY,
        "rotate_180" => PictureTurn.Rotate180,
        "rotate_clockwise" => PictureTurn.RotateClockwise,
        "rotate_anticlockwise" => PictureTurn.RotateAnticlockwise,
        "transpose" => PictureTurn.Transpose,
        "transverse" => PictureTurn.Transverse,
        _ => null,
    };

    /// <summary>Turns <paramref name="image"/>, in place, by <paramref name="turn"/>.</summary>
    public static void Turn(Image image, PictureTurn turn)
    {
        switch (turn)
        {
            case PictureTurn.None:
                break;
            case PictureTurn.FlipX:
                image.FlipX();
                break;
            case PictureTurn.FlipY:
                image.FlipY();
                break;
            case PictureTurn.Rotate180:
                image.Rotate180();
                break;
            case PictureTurn.RotateClockwise:
                image.Rotate90(ClockDirection.Clockwise);
                break;
            case PictureTurn.RotateAnticlockwise:
                image.Rotate90(ClockDirection.Counterclockwise);
                break;
            case PictureTurn.Transpose:
                // A quarter clockwise lays its left column along the top, its bottom row first; flipped, the top row first.
                image.Rotate90(ClockDirection.Clockwise);
                image.FlipX();
                break;
            case PictureTurn.Transverse:
                image.Rotate90(ClockDirection.Counterclockwise);
                image.FlipX();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(turn), turn, "No such turn.");
        }
    }
}

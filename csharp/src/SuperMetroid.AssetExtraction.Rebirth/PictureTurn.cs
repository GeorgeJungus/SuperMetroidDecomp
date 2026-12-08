namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// One of the eight ways a picture can be turned over or around (#4749): every chain of flips and rotations is one of
/// them. A picture is stored once for all its turns, and a name that shows it turned lists the turn that makes what it
/// shows from what is stored (<see cref="EngineAssetTree.PictureNamesPath"/>); the game turns it so as it reads it
/// (<c>Engine.Content.PictureTurn</c>). Each is named in the list as the game reads it (<see cref="PictureTurns.Name"/>).
/// </summary>
internal enum PictureTurn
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

/// <summary>Turning pictures (<see cref="PictureTurn"/>).</summary>
internal static partial class PictureTurns
{
    /// <summary>Every turn, as it is first.</summary>
    internal static readonly PictureTurn[] All = Enum.GetValues<PictureTurn>();

    /// <summary>The turn's name in the list of the pictures' names.</summary>
    internal static string Name(PictureTurn turn) => turn switch
    {
        PictureTurn.FlipX => "flip_x",
        PictureTurn.FlipY => "flip_y",
        PictureTurn.Rotate180 => "rotate_180",
        PictureTurn.RotateClockwise => "rotate_clockwise",
        PictureTurn.RotateAnticlockwise => "rotate_anticlockwise",
        PictureTurn.Transpose => "transpose",
        PictureTurn.Transverse => "transverse",
        _ => throw new ArgumentOutOfRangeException(nameof(turn), turn, "A picture as it is has no turn to name."),
    };

    /// <summary>The turn that undoes <paramref name="turn"/>.</summary>
    internal static PictureTurn Undoing(PictureTurn turn) => turn switch
    {
        PictureTurn.RotateClockwise => PictureTurn.RotateAnticlockwise,
        PictureTurn.RotateAnticlockwise => PictureTurn.RotateClockwise,
        _ => turn,
    };

    /// <summary>Whether <paramref name="turn"/> lays a picture's rows as columns, so that its width and height change places.</summary>
    internal static bool Crosses(PictureTurn turn) => turn is PictureTurn.RotateClockwise or PictureTurn.RotateAnticlockwise or PictureTurn.Transpose or PictureTurn.Transverse;

    /// <summary>
    /// Writes into <paramref name="turned"/> the picture of <paramref name="width"/> by <paramref name="height"/>
    /// pixels, given row by row in <paramref name="pixels"/>, turned by <paramref name="turn"/>, row by row; and gives
    /// its width and height turned.
    /// </summary>
    internal static (int Width, int Height) Turn<TPixel>(ReadOnlySpan<TPixel> pixels, int width, int height, PictureTurn turn, Span<TPixel> turned)
    {
        if (pixels.Length != width * height || turned.Length < pixels.Length)
            throw new ArgumentException($"A picture of {width} by {height} has {width * height} pixels; {pixels.Length} are given, and room for {turned.Length}.");
        (int across, int down) = Crosses(turn) ? (height, width) : (width, height);
        for (int y = 0; y < down; y++)
        {
            for (int x = 0; x < across; x++)
            {
                // Where in the picture given the turned picture's pixel at (x, y) comes from.
                (int fromX, int fromY) = turn switch
                {
                    PictureTurn.None => (x, y),
                    PictureTurn.FlipX => (width - 1 - x, y),
                    PictureTurn.FlipY => (x, height - 1 - y),
                    PictureTurn.Rotate180 => (width - 1 - x, height - 1 - y),
                    PictureTurn.RotateClockwise => (y, height - 1 - x),
                    PictureTurn.RotateAnticlockwise => (width - 1 - y, x),
                    PictureTurn.Transpose => (y, x),
                    PictureTurn.Transverse => (width - 1 - y, height - 1 - x),
                    _ => throw new ArgumentOutOfRangeException(nameof(turn), turn, "No such turn."),
                };
                turned[y * across + x] = pixels[fromY * width + fromX];
            }
        }

        return (across, down);
    }
}

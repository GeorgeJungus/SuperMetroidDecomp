using Engine.Content;
using Godot;

namespace Engine.Tests.Content;

/// <summary>Checks of the pictures a library reads turned, stored once for every flip and rotation of them (#4749).</summary>
public sealed class PictureTurnChecks
{
    /// <summary>The picture stored: three by two pixels, no two alike.</summary>
    private const int Width = 3, Height = 2;

    /// <summary>
    /// Every turn's name in the list of the pictures' names, with where in the picture stored the turned picture's pixel
    /// at (x, y) comes from, as the extractor turns pictures (its <c>PictureTurns.Turn</c>), and whether the turn lays
    /// the picture's rows as columns.
    /// </summary>
    private static readonly (string Turn, Func<int, int, (int X, int Y)> From, bool Crosses)[] Turns =
    [
        ("flip_x", (x, y) => (Width - 1 - x, y), false),
        ("flip_y", (x, y) => (x, Height - 1 - y), false),
        ("rotate_180", (x, y) => (Width - 1 - x, Height - 1 - y), false),
        ("rotate_clockwise", (x, y) => (y, Height - 1 - x), true),
        ("rotate_anticlockwise", (x, y) => (Width - 1 - y, x), true),
        ("transpose", (x, y) => (y, x), true),
        ("transverse", (x, y) => (Width - 1 - y, Height - 1 - x), true),
    ];

    /// <summary>The colour of the stored picture's pixel at (x, y): each its own.</summary>
    private static Color Stored(int x, int y) => Color.Color8((byte)(40 * x + 10), (byte)(100 * y + 20), (byte)(30 * x + 60 * y + 5), 255);

    private static TempAssets Assets()
    {
        Image picture = Image.CreateEmpty(Width, Height, false, Image.Format.Rgba8);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
                picture.SetPixel(x, y, Stored(x, y));
        }

        TempAssets assets = new TempAssets().WithBytes("pictures/stored.png", picture.SavePngToBuffer());
        foreach ((string turn, _, _) in Turns)
            assets.WithTurned($"pictures/{turn}.png", "pictures/stored.png", turn);
        return assets;
    }

    /// <summary>
    /// A name that shows its picture turned reads as the picture stored turned that way, each of the seven turns as the
    /// extractor turns a picture to store it; the picture's own name reads it as stored.
    /// </summary>
    [Check]
    public void APictureIsReadTurnedAsItsNameShowsIt()
    {
        using TempAssets assets = Assets();
        Image stored = assets.Library.ReadPicture("pictures/stored.png");
        Expect.Equal(new Vector2I(Width, Height), stored.GetSize());
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
                Expect.Equal(Stored(x, y), stored.GetPixel(x, y));
        }

        foreach ((string turn, Func<int, int, (int X, int Y)> from, bool crosses) in Turns)
        {
            Image turned = assets.Library.ReadPicture($"pictures/{turn}.png");
            (int across, int down) = crosses ? (Height, Width) : (Width, Height);
            Expect.Equal(new Vector2I(across, down), turned.GetSize(), $"the size of the picture {turn}");
            for (int y = 0; y < down; y++)
            {
                for (int x = 0; x < across; x++)
                {
                    (int fromX, int fromY) = from(x, y);
                    Expect.Equal(Stored(fromX, fromY), turned.GetPixel(x, y), $"the pixel at ({x}, {y}) of the picture {turn}");
                }
            }
        }
    }

    /// <summary>Two names of one file, one of them turned, load as two textures, each its own way round.</summary>
    [Check]
    public void NamesOfOneFileTurnedDifferentlyLoadAsTheirOwnTextures()
    {
        using TempAssets assets = Assets();
        Texture2D stored = assets.Library.LoadTexture("pictures/stored.png");
        Texture2D flipped = assets.Library.LoadTexture("pictures/flip_x.png");
        Expect.False(ReferenceEquals(stored, flipped), "a turned name loads the texture of the name as stored");
        Expect.True(ReferenceEquals(stored, assets.Library.LoadTexture("pictures/stored.png")), "the picture asked for again is not the texture loaded");
    }
}

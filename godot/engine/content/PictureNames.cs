using System.Text.Json;

namespace Engine.Content;

/// <summary>
/// The pictures of an assets tree by their names (#4749): each picture is stored once, with every flip and rotation of
/// it, in a file named by its id, and every name the game asks for a picture by is listed, with the id of the file that
/// holds what it shows, the turn that makes it from the file (<see cref="PictureTurn"/>, as its number) and its size in the
/// game's pixels (<see cref="SizeOf"/>), in one data file at the tree's root (<see cref="File"/>):
/// <c>{ "pictures": { name: { "id": id, "turn": turn, "size": [width, height] } } }</c>. It is read
/// whole, once, as the first library of the
/// tree is made, and kept in memory: a name is turned into its file and its turn without a look at the disk.
/// </summary>
public sealed class PictureNames
{
    /// <summary>The data file of the pictures' names, at the root of the assets tree.</summary>
    public const string File = "pictures.json";

    /// <summary>How many hexadecimal digits a picture's id is.</summary>
    private const int IdDigits = 16;

    /// <summary>Each name's id, as a number, and the turn that makes what it shows from the file of the id.</summary>
    private readonly Dictionary<string, (ulong Id, PictureTurn Turn)> _ids;

    /// <summary>Each name's size in the game's pixels.</summary>
    private readonly Dictionary<string, Godot.Vector2I> _sizes;

    /// <summary>
    /// The names showing each file turned each way, made the first time the names sharing a picture are asked for
    /// (<see cref="Sharing"/>).
    /// </summary>
    private readonly Lazy<Dictionary<(ulong Id, PictureTurn Turn), string[]>> _named;

    /// <summary>
    /// The names read of each tree, by its folder, with when its file was last written: every library of a tree, and the
    /// editor makes one for each thing it shows, reads them once, and again only once the extractor has written them anew.
    /// </summary>
    private static readonly Dictionary<string, (DateTime Written, PictureNames Names)> Read = new(StringComparer.Ordinal);

    private PictureNames(Dictionary<string, (ulong Id, PictureTurn Turn)> ids, Dictionary<string, Godot.Vector2I> sizes)
    {
        _ids = ids;
        _sizes = sizes;
        _named = new Lazy<Dictionary<(ulong Id, PictureTurn Turn), string[]>>(() => _ids.GroupBy(pair => pair.Value, pair => pair.Key)
            .ToDictionary(group => group.Key, group => group.Order(StringComparer.Ordinal).ToArray()));
    }

    /// <summary>The pictures' names of the assets tree in the folder <paramref name="root"/>, an absolute path.</summary>
    /// <exception cref="ContentException">The tree has no list of its pictures' names, or one the game cannot read.</exception>
    public static PictureNames Of(string root)
    {
        string file = Path.Combine(root, File);
        if (!System.IO.File.Exists(file))
            throw new ContentException(File, "does not exist in the assets folder: the assets were made by an extractor that stores no picture by its name.");
        DateTime written = System.IO.File.GetLastWriteTimeUtc(file);
        lock (Read)
        {
            if (Read.TryGetValue(root, out var known) && known.Written == written)
                return known.Names;
            (var ids, var sizes) = ReadIds(file);
            var names = new PictureNames(ids, sizes);
            Read[root] = (written, names);
            return names;
        }
    }

    /// <summary>Reads each name's id, turn and size from the file at <paramref name="file"/>.</summary>
    private static (Dictionary<string, (ulong Id, PictureTurn Turn)> Ids, Dictionary<string, Godot.Vector2I> Sizes) ReadIds(string file)
    {
        var ids = new Dictionary<string, (ulong Id, PictureTurn Turn)>(StringComparer.Ordinal);
        var sizes = new Dictionary<string, Godot.Vector2I>(StringComparer.Ordinal);
        var reader = new Utf8JsonReader(System.IO.File.ReadAllBytes(file));
        Expect(reader.Read() && reader.TokenType == JsonTokenType.StartObject, "is not an object");
        Expect(reader.Read() && reader.TokenType == JsonTokenType.PropertyName && reader.ValueTextEquals("pictures"), "does not begin with its pictures");
        Expect(reader.Read() && reader.TokenType == JsonTokenType.StartObject, "does not list its pictures as an object");
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            string name = reader.GetString()!;
            Expect(reader.Read() && reader.TokenType == JsonTokenType.StartObject, $"gives the picture {name} as no object");
            Expect(reader.Read() && reader.TokenType == JsonTokenType.PropertyName && reader.ValueTextEquals("id"), $"gives the picture {name} no id first");
            Expect(reader.Read() && reader.TokenType == JsonTokenType.String, $"gives the picture {name} an id that is no text");
            string id = reader.GetString()!;
            if (id.Length != IdDigits || !ulong.TryParse(id, System.Globalization.NumberStyles.AllowHexSpecifier, null, out ulong number))
                throw new ContentException(File, $"gives the picture {name} the id \"{id}\", not {IdDigits} hexadecimal digits.");
            Expect(reader.Read() && reader.TokenType == JsonTokenType.PropertyName && reader.ValueTextEquals("turn"), $"gives the picture {name} no turn after its id");
            Expect(reader.Read() && reader.TokenType == JsonTokenType.Number, $"gives the picture {name} a turn that is no number");
            if (!reader.TryGetInt32(out int turn))
                throw new ContentException(File, $"gives the picture {name} a turn that is no whole number.");
            if ((turn & ~(int)PictureTurns.Every) != 0)
                throw new ContentException(File, $"gives the picture {name} the turn {turn}, which holds more than the turns' three flags.");
            Expect(reader.Read() && reader.TokenType == JsonTokenType.PropertyName && reader.ValueTextEquals("size"), $"gives the picture {name} no size after its turn");
            Expect(reader.Read() && reader.TokenType == JsonTokenType.StartArray, $"gives the picture {name} a size that is no list");
            int width = Side(ref reader, name), height = Side(ref reader, name);
            Expect(reader.Read() && reader.TokenType == JsonTokenType.EndArray, $"gives the picture {name} a size of more than its width and height");
            Expect(reader.Read() && reader.TokenType == JsonTokenType.EndObject, $"gives the picture {name} more than its id, turn and size");
            ids[name] = (number, (PictureTurn)turn);
            sizes[name] = new Godot.Vector2I(width, height);
        }

        Expect(reader.TokenType == JsonTokenType.EndObject && reader.Read() && reader.TokenType == JsonTokenType.EndObject,
            "holds more than its pictures");
        return (ids, sizes);
    }

    /// <summary>Reads a side of the picture named <paramref name="name"/>'s size: a whole number of the game's pixels, more than none.</summary>
    private static int Side(ref Utf8JsonReader reader, string name)
    {
        Expect(reader.Read() && reader.TokenType == JsonTokenType.Number, $"gives the picture {name} a size whose sides are not numbers");
        if (!reader.TryGetInt32(out int side) || side <= 0)
            throw new ContentException(File, $"gives the picture {name} a side of its size that is no whole number above none.");
        return side;
    }

    /// <exception cref="ContentException"><paramref name="holds"/> is false: the file is not as the game reads it.</exception>
    private static void Expect(bool holds, string otherwise)
    {
        if (!holds)
            throw new ContentException(File, otherwise + ".");
    }

    /// <summary>Whether a picture is named <paramref name="name"/>.</summary>
    public bool Has(string name) => _ids.ContainsKey(name);

    /// <summary>The file, a path within the tree, of the picture named <paramref name="name"/>; null where none is.</summary>
    public string? FileOf(string name) => _ids.TryGetValue(name, out var shown) ? FileOf(shown.Id) : null;

    /// <summary>
    /// The size, in the game's pixels, the picture named <paramref name="name"/> is drawn at, whatever size its file is
    /// (#4759): a file redrawn at a higher resolution shows its finer detail at the size of the picture it was drawn over.
    /// Null where no picture is named so.
    /// </summary>
    public Godot.Vector2I? SizeOf(string name) => _sizes.TryGetValue(name, out Godot.Vector2I size) ? size : null;

    /// <summary>The turn that makes the picture named <paramref name="name"/> from its file (<see cref="FileOf(string)"/>); none where no picture is named so.</summary>
    public PictureTurn TurnOf(string name) => _ids.TryGetValue(name, out var shown) ? shown.Turn : PictureTurn.None;

    /// <summary>The file of the picture whose id is <paramref name="id"/>, in a folder of the ids beginning with its first two digits.</summary>
    private static string FileOf(ulong id)
    {
        string digits = id.ToString("x16", System.Globalization.CultureInfo.InvariantCulture);
        return $"pictures/{digits[..2]}/{digits}.png";
    }

    /// <summary>
    /// The names of the picture named <paramref name="name"/>: every name that shows its pixels, the same way round, itself
    /// among them; itself alone where it is the only one, or where no picture is named so.
    /// </summary>
    public IReadOnlyList<string> Sharing(string name) => _ids.TryGetValue(name, out var shown) ? _named.Value[shown] : [name];
}

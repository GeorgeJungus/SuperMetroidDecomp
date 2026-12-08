using System.Text.Json;

namespace Engine.Content;

/// <summary>
/// The pictures of an assets tree by their names (#4749): each picture is stored once, in a file named by its id, and
/// every name the game asks for a picture by is listed, with the id of what it shows, in one data file at the tree's
/// root (<see cref="File"/>, <c>{ "pictures": { name: id } }</c>). It is read whole, once, as the first library of the
/// tree is made, and kept in memory: a name is turned into its file without a look at the disk, and names that show the
/// same pixels turn into one file, which is loaded once however many of them are asked for.
/// </summary>
public sealed class PictureNames
{
    /// <summary>The data file of the pictures' names, at the root of the assets tree.</summary>
    public const string File = "pictures.json";

    /// <summary>How many hexadecimal digits a picture's id is.</summary>
    private const int IdDigits = 16;

    /// <summary>Each name's id, as a number.</summary>
    private readonly Dictionary<string, ulong> _ids;

    /// <summary>Each id's names, made the first time the names sharing a picture are asked for (<see cref="Sharing"/>).</summary>
    private readonly Lazy<Dictionary<ulong, string[]>> _named;

    /// <summary>
    /// The names read of each tree, by its folder, with when its file was last written: every library of a tree, and the
    /// editor makes one for each thing it shows, reads them once, and again only once the extractor has written them anew.
    /// </summary>
    private static readonly Dictionary<string, (DateTime Written, PictureNames Names)> Read = new(StringComparer.Ordinal);

    private PictureNames(Dictionary<string, ulong> ids)
    {
        _ids = ids;
        _named = new Lazy<Dictionary<ulong, string[]>>(() => _ids.GroupBy(pair => pair.Value, pair => pair.Key)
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
            var names = new PictureNames(ReadIds(file));
            Read[root] = (written, names);
            return names;
        }
    }

    /// <summary>Reads each name's id from the file at <paramref name="file"/>.</summary>
    private static Dictionary<string, ulong> ReadIds(string file)
    {
        var ids = new Dictionary<string, ulong>(StringComparer.Ordinal);
        var reader = new Utf8JsonReader(System.IO.File.ReadAllBytes(file));
        Expect(reader.Read() && reader.TokenType == JsonTokenType.StartObject, "is not an object");
        Expect(reader.Read() && reader.TokenType == JsonTokenType.PropertyName && reader.ValueTextEquals("pictures"), "does not begin with its pictures");
        Expect(reader.Read() && reader.TokenType == JsonTokenType.StartObject, "does not list its pictures as an object");
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            string name = reader.GetString()!;
            Expect(reader.Read() && reader.TokenType == JsonTokenType.String, $"gives the picture {name} no id");
            string id = reader.GetString()!;
            if (id.Length != IdDigits || !ulong.TryParse(id, System.Globalization.NumberStyles.AllowHexSpecifier, null, out ulong number))
                throw new ContentException(File, $"gives the picture {name} the id \"{id}\", not {IdDigits} hexadecimal digits.");
            ids[name] = number;
        }

        Expect(reader.TokenType == JsonTokenType.EndObject && reader.Read() && reader.TokenType == JsonTokenType.EndObject,
            "holds more than its pictures");
        return ids;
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
    public string? FileOf(string name) => _ids.TryGetValue(name, out ulong id) ? FileOf(id) : null;

    /// <summary>The file of the picture whose id is <paramref name="id"/>, in a folder of the ids beginning with its first two digits.</summary>
    private static string FileOf(ulong id)
    {
        string digits = id.ToString("x16", System.Globalization.CultureInfo.InvariantCulture);
        return $"pictures/{digits[..2]}/{digits}.png";
    }

    /// <summary>
    /// The names of the picture named <paramref name="name"/>: every name that shows its pixels, itself among them; itself
    /// alone where it is the only one, or where no picture is named so.
    /// </summary>
    public IReadOnlyList<string> Sharing(string name)
    {
        return _ids.TryGetValue(name, out ulong id) ? _named.Value[id] : [name];
    }
}

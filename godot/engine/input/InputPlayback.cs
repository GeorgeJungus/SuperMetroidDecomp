using System.Text.Json.Nodes;

namespace Engine.Input;

/// <summary>
/// A recording of a session (<see cref="InputRecording"/>) played again, asked for by starting the game with
/// <c>--play=&lt;file&gt;</c>: the session starts from the player's files the recording started from, put in a folder of
/// their own so that nothing of the player's is read or written, and each update is given the input the recording
/// holds for it, the picture being the size it was. Once the recording is over nothing is held.
/// </summary>
public sealed class InputPlayback : IInputSource
{
    /// <summary>The argument that asks for a recording to be played, with "=" and the file.</summary>
    private const string Argument = "--play=";

    /// <summary>The player's files the recording starts from, by their path within the player's folder, each its text.</summary>
    private readonly Dictionary<string, string> _files;

    /// <summary>Each update's actions held and buttons pressed, the first update's first.</summary>
    private readonly List<(GameAction[] Held, string[] Buttons)> _updates;

    /// <summary>The picture's size as of each update it changed on, in order.</summary>
    private readonly List<(long Update, int Width, int Height)> _screens;

    /// <summary>The update whose input was last given, 0 before the first.</summary>
    private int _given;

    private InputPlayback(string file, Dictionary<string, string> files, List<(GameAction[], string[])> updates, List<(long, int, int)> screens)
    {
        File = file;
        _files = files;
        _updates = updates;
        _screens = screens;
    }

    /// <summary>The recording played.</summary>
    public string File { get; }

    /// <summary>How many updates the recording holds.</summary>
    public int Updates => _updates.Count;

    /// <summary>The file <paramref name="arguments"/> ask to be played, after <c>--play=</c>; null when none asks.</summary>
    public static string? AskedFile(IEnumerable<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        string? asked = arguments.FirstOrDefault(argument => argument.StartsWith(Argument, StringComparison.Ordinal));
        if (asked is null)
            return null;
        string file = asked[Argument.Length..];
        return file.Length > 0 ? Path.GetFullPath(file) : throw new ArgumentException($"\"{asked}\" names no recording to play.");
    }

    /// <summary>Reads the recording at <paramref name="file"/>.</summary>
    /// <exception cref="InvalidDataException">It is not a recording, or a line of it is not one a recording writes.</exception>
    public static InputPlayback Read(string file)
    {
        string[] lines = System.IO.File.ReadAllLines(file);
        if (lines.Length == 0)
            throw new InvalidDataException($"The recording {file} is empty.");
        JsonObject header = Line(file, lines, 0);
        var files = new Dictionary<string, string>(StringComparer.Ordinal);
        switch (header["recording"]?.GetValue<int>())
        {
            case 1:
                if (header["options"]?.GetValue<string>() is { } options)
                    files["options.json"] = options;
                foreach ((string name, JsonNode? save) in Required(file, header, "saves").AsObject())
                    files[$"{InputRecording.SavesFolder}/{name}"] = save!.GetValue<string>();
                break;
            case InputRecording.Form:
                foreach ((string name, JsonNode? text) in Required(file, header, "files").AsObject())
                    files[name] = text!.GetValue<string>();
                break;
            default:
                throw new InvalidDataException($"{file} is no recording of a form this game plays: its first line is {lines[0]}.");
        }

        var updates = new List<(GameAction[], string[])>();
        var screens = new List<(long, int, int)>();
        for (int index = 1; index < lines.Length; index++)
        {
            JsonObject line = Line(file, lines, index);
            long update = Required(file, line, "update").GetValue<long>();
            if (line["held"] is JsonArray held)
            {
                if (update != updates.Count + 1)
                    throw new InvalidDataException($"{file}, line {index + 1}: the input of update {update} follows that of update {updates.Count}.");
                updates.Add(([.. held.Select(action => new GameAction(action!.GetValue<string>()))],
                    [.. Required(file, line, "buttons").AsArray().Select(button => button!.GetValue<string>())]));
            }
            else if (line["screen"] is JsonArray screen)
            {
                screens.Add((update, screen[0]!.GetValue<int>(), screen[1]!.GetValue<int>()));
            }
            else if (line["room"] is null)
            {
                throw new InvalidDataException($"{file}, line {index + 1}: {lines[index]} is no line a recording writes.");
            }
        }

        return new InputPlayback(file, files, updates, screens);
    }

    /// <summary>
    /// Puts the player's files the recording starts from in a new folder of their own under <paramref name="parent"/>,
    /// and says which.
    /// </summary>
    public string Unpack(string parent)
    {
        string folder = Path.Combine(parent, $"{Path.GetFileNameWithoutExtension(File)}-{DateTime.Now:yyyyMMdd-HHmmss}");
        Directory.CreateDirectory(Path.Combine(folder, InputRecording.SavesFolder));
        foreach ((string name, string text) in _files)
        {
            string path = Path.GetFullPath(Path.Combine(folder, name));
            if (!path.StartsWith(Path.GetFullPath(folder) + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                throw new InvalidDataException($"The recording {File} holds a file, \"{name}\", outside the player's folder.");
            System.IO.File.WriteAllText(path, text);
        }

        return folder;
    }

    /// <summary>The picture's size, in the game's pixels, the recording has for update <paramref name="update"/>: the last it changed to on or before it.</summary>
    /// <exception cref="InvalidDataException">The recording gives no size by then.</exception>
    public (int Width, int Height) ScreenFor(long update)
    {
        (long Update, int Width, int Height)? last = null;
        foreach ((long Update, int Width, int Height) screen in _screens)
        {
            if (screen.Update > update)
                break;
            last = screen;
        }

        return last is { } size ? (size.Width, size.Height) : throw new InvalidDataException($"The recording {File} gives the picture no size by update {update}.");
    }

    /// <summary>Whether the recording has the picture change size on update <paramref name="update"/>.</summary>
    public bool ScreenChangesOn(long update) => _screens.Any(screen => screen.Update == update);

    /// <inheritdoc/>
    /// <remarks>The next update's actions held; once the recording is over, none.</remarks>
    public IReadOnlySet<GameAction> TakeActionsDown()
    {
        _given++;
        return _given <= _updates.Count ? new HashSet<GameAction>(_updates[_given - 1].Held) : new HashSet<GameAction>();
    }

    /// <inheritdoc/>
    /// <remarks>The buttons the recording has going down in the update whose actions were last given.</remarks>
    public IReadOnlyList<string> TakeButtonsPressed() => _given >= 1 && _given <= _updates.Count ? _updates[_given - 1].Buttons : [];

    private static JsonObject Line(string file, string[] lines, int index) =>
        JsonNode.Parse(lines[index]) as JsonObject ?? throw new InvalidDataException($"{file}, line {index + 1}: {lines[index]} is no object.");

    private static JsonNode Required(string file, JsonObject line, string name) =>
        line[name] ?? throw new InvalidDataException($"{file}: {line.ToJsonString()} has no \"{name}\".");
}

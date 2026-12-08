using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;

namespace Engine.Input;

/// <summary>
/// A record of a session as the player plays it, asked for by starting the game with <c>--record</c> (a file named
/// for the time in the player's folder's <c>recordings</c>) or <c>--record=&lt;file&gt;</c>: enough to play the session
/// again update by update and to tell where each thing happened in it.
/// </summary>
/// <remarks>
/// The file is JSON lines. The first is what the session starts from:
/// <code>{ "recording": 1, "version": "1.2.9", "started": "2026-12-08T12:00:00+00:00", "options": "...", "saves": { "slot1.json": "...", "chosen": "..." } }</code>
/// the options file and every file of the saves folder as they stood, each as its text (null for an options file not
/// there yet). Then, in the order they come, one line each:
/// <code>
/// { "update": 1, "held": ["right", "jump"], "buttons": ["pad:0"] }   the actions held in an update, and the buttons that went down
/// { "update": 1, "screen": [256, 224] }                               the size of the picture, in the game's pixels, as it changes
/// { "update": 812, "room": "res://game/rooms/crateria/landing_site.tscn" }   the room the player comes to be in ("" for none)
/// </code>
/// An input line is written before its update is played, so it is kept whatever the update does; a room line after
/// the update the player came into the room in. A thread of its own writes the lines, each flushed to the disk as it is
/// written, so the game's update never waits on the disk and a crash loses nothing written before it. A failure to
/// write is thrown on the game's thread with the next line asked for, and as the recording is closed.
/// </remarks>
public sealed class InputRecording : IDisposable
{
    /// <summary>The argument that asks for a recording, alone or with "=" and the file.</summary>
    private const string Argument = "--record";

    /// <summary>The lines waiting to be written.</summary>
    private readonly BlockingCollection<string> _lines = new();

    /// <summary>The thread that writes them.</summary>
    private readonly Thread _writer;

    /// <summary>What stopped the writing, to be thrown on the game's thread; null while it goes on.</summary>
    private volatile Exception? _failure;

    /// <summary>The room the player was last written as being in: its instance, 0 for none, null before the first.</summary>
    private ulong? _room;

    /// <summary>The size of the picture last written, none before the first.</summary>
    private (int Width, int Height)? _screen;

    private InputRecording(string file)
    {
        File = file;
        _writer = new Thread(Write) { Name = "Input recording", IsBackground = true };
        _writer.Start();
    }

    /// <summary>The file the recording is written to.</summary>
    public string File { get; }

    /// <summary>
    /// The file <paramref name="arguments"/> ask the session to be recorded to: the one named after <c>--record=</c>,
    /// or, for <c>--record</c> alone, one in <paramref name="defaultFolder"/> named for the time; null when none asks.
    /// </summary>
    public static string? AskedFile(IEnumerable<string> arguments, string defaultFolder)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        foreach (string argument in arguments)
        {
            if (argument == Argument)
                return Path.Combine(defaultFolder, $"{DateTime.Now:yyyyMMdd-HHmmss}.jsonl");
            if (argument.StartsWith(Argument + "=", StringComparison.Ordinal))
            {
                string file = argument[(Argument.Length + 1)..];
                if (file.Length == 0)
                    throw new ArgumentException($"\"{argument}\" names no file to record to.");
                return Path.GetFullPath(file);
            }
        }

        return null;
    }

    /// <summary>
    /// Begins a recording to <paramref name="file"/> of a session that starts from the options at
    /// <paramref name="optionsFile"/> and the saves in <paramref name="savesFolder"/>, as they stand now, of the game's
    /// version <paramref name="version"/>.
    /// </summary>
    public static InputRecording Begin(string file, string optionsFile, string savesFolder, string version)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file)) ?? throw new ArgumentException($"\"{file}\" is in no folder."));
        var saves = new JsonObject();
        if (Directory.Exists(savesFolder))
        {
            foreach (string save in Directory.GetFiles(savesFolder).Order(StringComparer.Ordinal))
                saves[Path.GetFileName(save)] = System.IO.File.ReadAllText(save);
        }

        var recording = new InputRecording(file);
        recording.Add(new JsonObject
        {
            ["recording"] = 1,
            ["version"] = version,
            ["started"] = DateTimeOffset.Now.ToString("O"),
            ["options"] = System.IO.File.Exists(optionsFile) ? System.IO.File.ReadAllText(optionsFile) : null,
            ["saves"] = saves,
        });
        return recording;
    }

    /// <summary>Writes the input of update <paramref name="update"/>, before it is played.</summary>
    public void Played(long update, GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        Add(new JsonObject
        {
            ["update"] = update,
            ["held"] = new JsonArray([.. input.Held.Select(action => action.Name).Order(StringComparer.Ordinal).Select(name => (JsonNode)name)]),
            ["buttons"] = new JsonArray([.. input.ButtonsPressed.Select(button => (JsonNode)button)]),
        });
    }

    /// <summary>
    /// Writes the room the player is in after update <paramref name="update"/>, when it is another than was last
    /// written: <paramref name="instance"/> tells one room from another, the same room entered again among them, and
    /// <paramref name="scene"/> names it; 0 and "" for none.
    /// </summary>
    public void InRoom(long update, ulong instance, string scene)
    {
        if (_room == instance)
            return;
        _room = instance;
        Add(new JsonObject { ["update"] = update, ["room"] = scene });
    }

    /// <summary>Writes the size of the picture, in the game's pixels, as of update <paramref name="update"/>, when it has changed.</summary>
    public void Screen(long update, int width, int height)
    {
        if (_screen == (width, height))
            return;
        _screen = (width, height);
        Add(new JsonObject { ["update"] = update, ["screen"] = new JsonArray(width, height) });
    }

    /// <summary>Writes every line asked for, and throws what stopped the writing, if anything did.</summary>
    public void Dispose()
    {
        if (!_lines.IsAddingCompleted)
            _lines.CompleteAdding();
        _writer.Join();
        _lines.Dispose();
        if (_failure is { } failure)
            throw new IOException($"The recording to {File} could not be written.", failure);
    }

    /// <summary>Hands a line to the writer, first throwing what stopped the writing, if anything did.</summary>
    private void Add(JsonObject line)
    {
        if (_failure is { } failure)
            throw new IOException($"The recording to {File} could not be written.", failure);
        _lines.Add(line.ToJsonString(LineFormat));
    }

    private static readonly JsonSerializerOptions LineFormat = new() { WriteIndented = false };

    /// <summary>
    /// The writer's thread: each line to the file, flushed. What stops it is kept for the game's thread to throw, as an
    /// exception may not leave a thread of the process (AGENTS.md, process-boundary error handling).
    /// </summary>
    private void Write()
    {
        try
        {
            using var writer = new StreamWriter(File, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            foreach (string line in _lines.GetConsumingEnumerable())
            {
                writer.WriteLine(line);
                writer.Flush();
            }
        }
        catch (Exception exception)
        {
            _failure = exception;
        }
    }
}

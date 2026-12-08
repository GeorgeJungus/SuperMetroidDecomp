using Engine.Core;

namespace Engine.Input;

/// <summary>
/// A controller's layout made by the player pressing each of its controls in turn when asked (#4753), read as Godot
/// gives the controller (<see cref="GodotPad"/>): what the game then reads it through (<see cref="LaidOutPad"/>). Each
/// control is asked once: it takes the first button pressed or axis pushed, or is left out after <see cref="Wait"/>
/// updates.
/// </summary>
public sealed class LayoutCapture
{
    /// <summary>
    /// The controls asked for, each by the binding of the standard controller it is, in the owner's order: "L1-L3,
    /// R1-R3, the dpad, the sticks, start, select, face buttons"; a stick by its right and down.
    /// </summary>
    public static readonly IReadOnlyList<string> Controls =
    [
        "pad:9", "axis:4", "pad:7", "pad:10", "axis:5", "pad:8",
        "pad:11", "pad:12", "pad:13", "pad:14",
        "axis:0", "axis:1", "axis:2", "axis:3",
        "pad:6", "pad:4",
        "pad:0", "pad:1", "pad:2", "pad:3",
    ];

    /// <summary>How many updates a control is waited for before it is left out: five seconds, the owner's.</summary>
    public const int Wait = 5 * 60;

    private readonly IPadState _pad;
    private readonly float _least;
    private readonly Dictionary<string, PadSource> _layout = [];
    private readonly HashSet<int> _heldButtons = [];
    private readonly HashSet<int> _pushedAxes = [];
    private float[]? _rest;
    private int _at, _waited;

    /// <summary>Asks <paramref name="pad"/>, as Godot gives it, for each of <see cref="Controls"/>, an axis counting as pushed once it is <paramref name="least"/> from where it rests.</summary>
    public LayoutCapture(IPadState pad, float least)
    {
        _pad = pad ?? throw new ArgumentNullException(nameof(pad));
        _least = least;
    }

    /// <summary>The control asked for now; null once every one has been.</summary>
    public string? Current => _at < Controls.Count ? Controls[_at] : null;

    /// <summary>How many updates are left before the control asked for now is left out.</summary>
    public int UpdatesLeft => Wait - _waited;

    /// <summary>Whether every control has been asked for.</summary>
    public bool IsDone => _at >= Controls.Count;

    /// <summary>The layout made so far: each control taken, by what gives it.</summary>
    public IReadOnlyDictionary<string, PadSource> Layout => _layout;

    /// <summary>
    /// One update: on the first, notes where each axis rests and what is held then; after it, takes for the control
    /// asked for a button pressed or an axis pushed that was not held as it was asked for, or leaves it out once it has
    /// waited long enough. Says whether it went on to the next control.
    /// </summary>
    /// <exception cref="InvalidOperationException">Every control has been asked for.</exception>
    public bool Step()
    {
        string control = Current ?? throw new InvalidOperationException("Every control has been asked for.");
        float[] now = Read();
        if (_rest is null)
        {
            _rest = now;
            NoteHeld(now);
            return false;
        }

        // What was held as the control was asked for counts once it has been let go.
        _heldButtons.RemoveWhere(button => !_pad.IsPressed(button));
        _pushedAxes.RemoveWhere(axis => !IsPushed(now, axis));
        PadSource? source = Taken(control, now);
        if (source is null && ++_waited < Wait)
            return false;

        if (source is not null)
            _layout[control] = source;
        _at++;
        _waited = 0;
        NoteHeld(now);
        return true;
    }

    /// <summary>Whether <paramref name="control"/> is one of a stick's axes, which only an axis can give.</summary>
    private static bool IsStick(string control) => control.StartsWith("axis:", StringComparison.Ordinal)
        && StickReading.IsStickAxis(int.Parse(control["axis:".Length..], System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>What gives <paramref name="control"/> this update: a button newly pressed, else the axis newly pushed furthest from rest; none if neither.</summary>
    private PadSource? Taken(string control, float[] now)
    {
        float[] rest = _rest ?? throw new InvalidOperationException("Where the axes rest is noted on the first update.");
        if (!IsStick(control))
        {
            for (int button = 0; button < ControllerInput.Buttons; button++)
            {
                if (_pad.IsPressed(button) && !_heldButtons.Contains(button))
                    return new PadSource($"pad:{button}");
            }
        }

        int? furthest = null;
        for (int axis = 0; axis < ControllerInput.Axes; axis++)
        {
            if (IsPushed(now, axis) && !_pushedAxes.Contains(axis)
                && (furthest is not { } far || Math.Abs(now[axis] - rest[axis]) > Math.Abs(now[far] - rest[far])))
                furthest = axis;
        }

        return furthest is { } pushed ? new PadSource(Options.AxisButton(pushed, now[pushed] > rest[pushed]), rest[pushed]) : null;
    }

    /// <summary>Notes what is held as a control is asked for: the buttons pressed and the axes pushed.</summary>
    private void NoteHeld(float[] now)
    {
        _heldButtons.Clear();
        _pushedAxes.Clear();
        for (int button = 0; button < ControllerInput.Buttons; button++)
        {
            if (_pad.IsPressed(button))
                _heldButtons.Add(button);
        }

        for (int axis = 0; axis < ControllerInput.Axes; axis++)
        {
            if (IsPushed(now, axis))
                _pushedAxes.Add(axis);
        }
    }

    private bool IsPushed(float[] now, int axis) => _rest is { } rest && Math.Abs(now[axis] - rest[axis]) >= _least;

    private float[] Read() => [.. Enumerable.Range(0, ControllerInput.Axes).Select(_pad.Axis)];
}

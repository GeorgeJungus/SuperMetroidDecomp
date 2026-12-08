namespace Engine.Input;

/// <summary>
/// A controller's own layout, made by the player pressing each of its controls in turn when asked (#4753): what Godot's
/// controller layer is given for a controller it reads wrongly (<see cref="ControllerLayouts"/>), in its words, as
/// <c>leftshoulder:b4,lefttrigger:b6,leftx:a0,...</c>. While the controls are asked for, the controller is laid out by
/// <see cref="Identity"/>, which passes its own buttons, hat and axes through unchanged, so that each press is read as
/// the controller itself gives it. Each control is asked once: it takes the first button pressed or axis pushed, or is
/// left out after <see cref="Wait"/> updates.
/// </summary>
public sealed class LayoutCapture
{
    /// <summary>What a control is to Godot: a button, a trigger, or one way of a stick.</summary>
    public enum Kind
    {
        /// <summary>A button, which a button, the hat or an axis pushed one way can give.</summary>
        Button,

        /// <summary>A trigger, which a button or an axis can give, an axis whole where it rests at one end.</summary>
        Trigger,

        /// <summary>A stick's axis, asked for by pushing it its plus way, which only an axis can give.</summary>
        Stick,
    }

    /// <summary>A control asked for: its name in Godot's controller layer, and what it is.</summary>
    public sealed record Control(string Name, Kind Kind);

    /// <summary>
    /// The controls asked for, in the owner's order: "L1-L3, R1-R3, the dpad, the sticks, start, select, face buttons";
    /// a stick by its right and down, which give its two axes the way round each runs.
    /// </summary>
    public static readonly IReadOnlyList<Control> Controls =
    [
        new("leftshoulder", Kind.Button), new("lefttrigger", Kind.Trigger), new("leftstick", Kind.Button),
        new("rightshoulder", Kind.Button), new("righttrigger", Kind.Trigger), new("rightstick", Kind.Button),
        new("dpup", Kind.Button), new("dpdown", Kind.Button), new("dpleft", Kind.Button), new("dpright", Kind.Button),
        new("leftx", Kind.Stick), new("lefty", Kind.Stick), new("rightx", Kind.Stick), new("righty", Kind.Stick),
        new("start", Kind.Button), new("back", Kind.Button),
        new("a", Kind.Button), new("b", Kind.Button), new("x", Kind.Button), new("y", Kind.Button),
    ];

    /// <summary>How many updates a control is waited for before it is left out: five seconds, the owner's.</summary>
    public const int Wait = 5 * 60;

    /// <summary>Godot's buttons by number, each its name in the controller layer.</summary>
    private static readonly string[] Buttons =
    [
        "a", "b", "x", "y", "back", "guide", "start", "leftstick", "rightstick", "leftshoulder", "rightshoulder",
        "dpup", "dpdown", "dpleft", "dpright", "misc1", "paddle1", "paddle2", "paddle3", "paddle4", "touchpad",
    ];

    /// <summary>
    /// What gives each of Godot's buttons under <see cref="Identity"/>: the controller's own buttons in order, but that
    /// its hat gives the D-pad's four, and nothing gives Guide, which Godot does not report: the owner's iNNEXT pad's R,
    /// its button 5, put on Guide was never read (#4753).
    /// </summary>
    private static readonly string?[] ButtonSources =
    [
        "b0", "b1", "b2", "b3", "b4", null, "b5", "b6", "b7", "b8", "b9",
        "h0.1", "h0.4", "h0.8", "h0.2", "b10", "b11", "b12", "b13", "b14", "b15",
    ];

    /// <summary>Godot's axes by number, each its name in the controller layer; the last two are the triggers.</summary>
    private static readonly string[] Axes = ["leftx", "lefty", "rightx", "righty", "lefttrigger", "righttrigger"];

    /// <summary>The first of Godot's axes that is a trigger, which reads from nothing to one where the others read from minus one.</summary>
    private const int FirstTrigger = 4;

    /// <summary>
    /// The layout a controller is given while its controls are asked for: each of Godot's buttons and axes given by the
    /// controller's own in turn, the hat giving the D-pad, so that what Godot reads is what the controller sends.
    /// </summary>
    public static string Identity => string.Join(",",
        [
            .. Buttons.Select((name, button) => ButtonSources[button] is { } source ? $"{name}:{source}" : null).OfType<string>(),
            .. Axes.Select((name, axis) => $"{name}:a{axis}"),
        ]);

    private readonly IPadState _pad;
    private readonly float _least;
    private readonly List<string> _layout = [];
    private readonly HashSet<int> _heldButtons = [];
    private readonly HashSet<int> _pushedAxes = [];
    private float[]? _rest;
    private int _at, _waited;

    /// <summary>
    /// Asks <paramref name="pad"/>, laid out by <see cref="Identity"/>, for each of <see cref="Controls"/>, an axis
    /// counting as pushed once it is <paramref name="least"/> from where it rests.
    /// </summary>
    public LayoutCapture(IPadState pad, float least)
    {
        _pad = pad ?? throw new ArgumentNullException(nameof(pad));
        _least = least;
    }

    /// <summary>The control asked for now; null once every one has been.</summary>
    public Control? Current => _at < Controls.Count ? Controls[_at] : null;

    /// <summary>How many updates are left before the control asked for now is left out.</summary>
    public int UpdatesLeft => Wait - _waited;

    /// <summary>Whether every control has been asked for.</summary>
    public bool IsDone => _at >= Controls.Count;

    /// <summary>The layout made so far, each control taken in turn: what Godot's controller layer is given.</summary>
    public string Layout => string.Join(",", _layout);

    /// <summary>
    /// One update: on the first, notes where each axis rests and what is held then; after it, takes for the control
    /// asked for a button pressed or an axis pushed that was not held as it was asked for, or leaves it out once it has
    /// waited long enough. Says whether it went on to the next control.
    /// </summary>
    /// <exception cref="InvalidOperationException">Every control has been asked for.</exception>
    public bool Step()
    {
        Control control = Current ?? throw new InvalidOperationException("Every control has been asked for.");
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
        string? source = Taken(control, now);
        if (source is null && ++_waited < Wait)
            return false;

        if (source is not null)
            _layout.Add($"{control.Name}:{source}");
        _at++;
        _waited = 0;
        NoteHeld(now);
        return true;
    }

    /// <summary>What gives <paramref name="control"/> this update: a button newly pressed, else the axis newly pushed furthest; none if neither.</summary>
    private string? Taken(Control control, float[] now)
    {
        float[] rest = _rest ?? throw new InvalidOperationException("Where the axes rest is noted on the first update.");
        if (control.Kind != Kind.Stick)
        {
            for (int button = 0; button < Buttons.Length; button++)
            {
                if (_pad.IsPressed(button) && !_heldButtons.Contains(button) && ButtonSources[button] is { } source)
                    return source;
            }
        }

        int? furthest = null;
        for (int axis = 0; axis < Axes.Length; axis++)
        {
            if (IsPushed(now, axis) && !_pushedAxes.Contains(axis)
                && (furthest is not { } far || Math.Abs(now[axis] - rest[axis]) > Math.Abs(now[far] - rest[far])))
                furthest = axis;
        }

        return furthest is { } pushed ? AxisSource(control.Kind, pushed, rest[pushed], now[pushed]) : null;
    }

    /// <summary>
    /// How the controller's axis <paramref name="axis"/>, resting at <paramref name="rest"/> and pushed to
    /// <paramref name="now"/>, gives a control of <paramref name="kind"/>: a stick's axis whole, turned round where it
    /// was pushed down its minus way; a trigger whole where it rests at one end, turned round where that is its plus
    /// end; else the half of it pushed into.
    /// </summary>
    public static string AxisSource(Kind kind, int axis, float rest, float now)
    {
        bool plus = now > rest;
        return kind switch
        {
            Kind.Stick => $"a{axis}{(plus ? "" : "~")}",
            Kind.Trigger when Math.Abs(rest) > 0.5f => $"a{axis}{(rest > 0 ? "~" : "")}",
            _ => $"{(plus ? "+" : "-")}a{axis}",
        };
    }

    /// <summary>Notes what is held as a control is asked for: the buttons pressed and the axes pushed.</summary>
    private void NoteHeld(float[] now)
    {
        _heldButtons.Clear();
        _pushedAxes.Clear();
        for (int button = 0; button < Buttons.Length; button++)
        {
            if (_pad.IsPressed(button))
                _heldButtons.Add(button);
        }

        for (int axis = 0; axis < Axes.Length; axis++)
        {
            if (IsPushed(now, axis))
                _pushedAxes.Add(axis);
        }
    }

    private bool IsPushed(float[] now, int axis) => _rest is { } rest && Math.Abs(now[axis] - rest[axis]) >= _least;

    /// <summary>
    /// Each of the controller's axes as it sends it, from minus one to one: a trigger of Godot's, which it reads from
    /// nothing to one, is the whole of the controller's axis under <see cref="Identity"/>.
    /// </summary>
    private float[] Read() => [.. Enumerable.Range(0, Axes.Length).Select(axis => axis >= FirstTrigger ? 2 * _pad.Axis(axis) - 1 : _pad.Axis(axis))];
}

/// <summary>What a controller's buttons and axes are now, by Godot's numbers.</summary>
public interface IPadState
{
    /// <summary>Whether Godot's button <paramref name="button"/> is pressed.</summary>
    bool IsPressed(int button);

    /// <summary>Where Godot's axis <paramref name="axis"/> is.</summary>
    float Axis(int axis);
}

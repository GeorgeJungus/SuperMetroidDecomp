using Engine.Core;
using Engine.Input;

namespace Game.Menus;

/// <summary>
/// The making of a layout of the player's own for a controller that reports its controls wrongly, from the Controls
/// page's ADVANCED (#4753): each of the controls is asked for in turn, read as Godot gives each controller read
/// (<see cref="LayoutCapture"/>), and the first controller to answer one is the one laid out, the others no longer
/// asked; the button CONTINUE was pressed by, held as it begins, answers nothing until let go. The layout made is kept
/// in the player's options, and controllers of its kind are read through it from then on (<see cref="ControllerInput"/>).
/// Nothing stops it once begun: each control is asked once, and left out when nothing is pressed for it in time.
/// </summary>
public sealed class ControllerSetup
{
    /// <summary>What the page says for each control asked for, by the binding of the standard controller it is.</summary>
    private static readonly Dictionary<string, string> Asking = new()
    {
        ["pad:9"] = "PRESS L1", ["axis:4"] = "PRESS L2", ["pad:7"] = "PRESS L3",
        ["pad:10"] = "PRESS R1", ["axis:5"] = "PRESS R2", ["pad:8"] = "PRESS R3",
        ["pad:11"] = "PRESS D-PAD UP", ["pad:12"] = "PRESS D-PAD DOWN", ["pad:13"] = "PRESS D-PAD LEFT", ["pad:14"] = "PRESS D-PAD RIGHT",
        ["axis:0"] = "PUSH LEFT STICK RIGHT", ["axis:1"] = "PUSH LEFT STICK DOWN",
        ["axis:2"] = "PUSH RIGHT STICK RIGHT", ["axis:3"] = "PUSH RIGHT STICK DOWN",
        ["pad:6"] = "PRESS START", ["pad:4"] = "PRESS SELECT",
        ["pad:0"] = "PRESS BOTTOM FACE BUTTON", ["pad:1"] = "PRESS RIGHT FACE BUTTON",
        ["pad:2"] = "PRESS LEFT FACE BUTTON", ["pad:3"] = "PRESS TOP FACE BUTTON",
    };


    private readonly Options _options;

    /// <summary>The controllers asked, each with its capture, asked in step: all those read until one answers, then that one alone.</summary>
    private List<(int Controller, LayoutCapture Capture)> _asking;

    /// <summary>Begins asking every controller read for its controls, for a layout <paramref name="options"/> will keep.</summary>
    public ControllerSetup(Options options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _asking = [.. Controllers.Read().Select(controller => (controller, new LayoutCapture(new GodotPad(controller), options.Stick.Deadzone)))];
    }

    /// <summary>The updates in a second, by which the seconds left for a control are counted down.</summary>
    private const int UpdatesPerSecond = 60;

    /// <summary>What the page says now: the control asked for and the seconds left for it, counting down.</summary>
    /// <exception cref="InvalidOperationException">No controller is asked, or every control has been.</exception>
    public string Saying => _asking.Count > 0 && _asking[0].Capture is { Current: { } control } capture
        ? $"{Asking[control]} {(capture.UpdatesLeft + UpdatesPerSecond - 1) / UpdatesPerSecond}"
        : throw new InvalidOperationException("Nothing is being asked for.");

    /// <summary>Whether every control has been asked for, or there is no controller to ask.</summary>
    public bool IsDone => _asking.Count == 0 || _asking[0].Capture.IsDone;

    /// <summary>
    /// One update: asks on; once a controller has answered a control, it alone is asked from then on; once every
    /// control has been asked, keeps the layout of the controller that answered, where one did. Says whether what the
    /// page says changed.
    /// </summary>
    public bool Step()
    {
        string before = Saying;
        bool on = false;
        foreach ((_, LayoutCapture capture) in _asking)
            on = capture.Step();
        if (_asking.Count > 1 && _asking.FirstOrDefault(each => each.Capture.Layout.Count > 0) is { Capture: not null } answered)
            _asking = [answered];
        if (!IsDone)
            return on || Saying != before;

        if (_asking[0].Capture.Layout.Count > 0)
        {
            _options.Layouts[ControllerInput.IdOf(_asking[0].Controller)] = new Dictionary<string, PadSource>(_asking[0].Capture.Layout);
            _options.Save();
        }

        return true;
    }
}

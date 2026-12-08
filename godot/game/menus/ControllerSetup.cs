using Engine.Core;
using Engine.Input;

namespace Game.Menus;

/// <summary>
/// The making of a layout of the player's own for a controller Godot reads wrongly, from the Controls page's ADVANCED
/// (#4753): first the controller is picked, the one a button is next pressed on; then it is laid out to pass through
/// what it sends, and each of its controls asked for in turn (<see cref="LayoutCapture"/>); then the layout made is
/// kept in the player's options and given to Godot for controllers of its kind. Nothing stops it once begun: each
/// control is asked once, and left out when nothing is pressed for it in time.
/// </summary>
public sealed class ControllerSetup
{
    /// <summary>What the page says while the controller is picked.</summary>
    private const string Picking = "PRESS A BUTTON ON THE CONTROLLER TO MAP";

    /// <summary>What the page says for each control asked for, by its name in Godot's controller layer.</summary>
    private static readonly Dictionary<string, string> Asking = new()
    {
        ["leftshoulder"] = "PRESS L1", ["lefttrigger"] = "PRESS L2", ["leftstick"] = "PRESS L3",
        ["rightshoulder"] = "PRESS R1", ["righttrigger"] = "PRESS R2", ["rightstick"] = "PRESS R3",
        ["dpup"] = "PRESS D-PAD UP", ["dpdown"] = "PRESS D-PAD DOWN", ["dpleft"] = "PRESS D-PAD LEFT", ["dpright"] = "PRESS D-PAD RIGHT",
        ["leftx"] = "PUSH LEFT STICK RIGHT", ["lefty"] = "PUSH LEFT STICK DOWN",
        ["rightx"] = "PUSH RIGHT STICK RIGHT", ["righty"] = "PUSH RIGHT STICK DOWN",
        ["start"] = "PRESS START", ["back"] = "PRESS SELECT",
        ["a"] = "PRESS BOTTOM FACE BUTTON", ["b"] = "PRESS RIGHT FACE BUTTON",
        ["x"] = "PRESS LEFT FACE BUTTON", ["y"] = "PRESS TOP FACE BUTTON",
    };

    /// <summary>How many of Godot's buttons a controller is picked by.</summary>
    private const int Buttons = (int)Godot.JoyButton.SdlMax;

    private readonly Options _options;

    /// <summary>While the controller is picked, the buttons held on each as it began, which pick none until let go.</summary>
    private readonly Dictionary<int, HashSet<int>> _held = [];

    private string? _id;
    private LayoutCapture? _capture;

    /// <summary>Begins picking the controller, among those read, whose layout <paramref name="options"/> will keep.</summary>
    public ControllerSetup(Options options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        foreach (int controller in Controllers.Read())
            _held[controller] = [.. Enumerable.Range(0, Buttons).Where(button => Pressed(controller, button))];
    }

    /// <summary>The updates in a second, by which the seconds left for a control are counted down.</summary>
    private const int UpdatesPerSecond = 60;

    /// <summary>What the page says now: to pick the controller, or the control asked for and the seconds left for it, counting down.</summary>
    public string Saying => _capture is { Current: { } control } capture
        ? $"{Asking[control.Name]} {(capture.UpdatesLeft + UpdatesPerSecond - 1) / UpdatesPerSecond}"
        : Picking;

    /// <summary>Whether the layout is made, kept and given.</summary>
    public bool IsDone => _capture is { IsDone: true };

    /// <summary>One update: picks the controller a button is newly pressed on, or asks on. Says whether what the page says changed.</summary>
    public bool Step()
    {
        if (_capture is not { } capture)
            return Pick();
        string before = Saying;
        if (!capture.Step())
            return Saying != before;
        if (capture.IsDone)
        {
            string id = _id ?? throw new InvalidOperationException("A controller is picked before its controls are asked for.");
            _options.Layouts[id] = capture.Layout;
            ControllerLayouts.Give(id, capture.Layout);
            _options.Save();
        }

        return true;
    }

    /// <summary>Picks the controller a button is pressed on that was not held as picking began, and lays it out to pass through what it sends.</summary>
    private bool Pick()
    {
        foreach ((int controller, HashSet<int> held) in _held)
        {
            held.RemoveWhere(button => !Pressed(controller, button));
            if (!Enumerable.Range(0, Buttons).Any(button => Pressed(controller, button) && !held.Contains(button)))
                continue;
            _id = ControllerLayouts.IdOf(controller);
            ControllerLayouts.Give(_id, LayoutCapture.Identity);
            _capture = new LayoutCapture(new GodotPad(controller), _options.Stick.Deadzone);
            return true;
        }

        return false;
    }

    private static bool Pressed(int controller, int button) => Godot.Input.IsJoyButtonPressed(controller, (Godot.JoyButton)button);
}

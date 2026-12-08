using Engine.Core;
using Engine.Input;

namespace Game.Menus;

/// <summary>
/// The making of a layout of the player's own for a controller that reports its controls wrongly, from the Controls
/// page's ADVANCED (#4753): first the controller is picked, the one a button is next pressed on; then each of its
/// controls is asked for in turn, read as Godot gives the controller (<see cref="LayoutCapture"/>); then the layout made
/// is kept in the player's options, and controllers of its kind are read through it from then on
/// (<see cref="ControllerInput"/>). Nothing stops it once begun: each control is asked once, and left out when nothing
/// is pressed for it in time.
/// </summary>
public sealed class ControllerSetup
{
    /// <summary>What the page says while the controller is picked, the owner's words.</summary>
    private const string Picking = "PRESS ANY BUTTON ON THE CONTROLLER YOU WANT TO MAP TO BEGIN";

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

    /// <summary>While the controller is picked, the buttons held on each as it began, which pick none until let go.</summary>
    private readonly Dictionary<int, HashSet<int>> _held = [];

    private string? _id;
    private LayoutCapture? _capture;

    /// <summary>Begins picking the controller, among those read, whose layout <paramref name="options"/> will keep.</summary>
    public ControllerSetup(Options options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        foreach (int controller in Controllers.Read())
            _held[controller] = [.. Enumerable.Range(0, ControllerInput.Buttons).Where(button => Pressed(controller, button))];
    }

    /// <summary>The updates in a second, by which the seconds left for a control are counted down.</summary>
    private const int UpdatesPerSecond = 60;

    /// <summary>What the page says now: to pick the controller, or the control asked for and the seconds left for it, counting down.</summary>
    public string Saying => _capture is { Current: { } control } capture
        ? $"{Asking[control]} {(capture.UpdatesLeft + UpdatesPerSecond - 1) / UpdatesPerSecond}"
        : Picking;

    /// <summary>Whether the layout is made and kept, or there is no controller to pick.</summary>
    public bool IsDone => _held.Count == 0 || _capture is { IsDone: true };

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
            _options.Layouts[id] = new Dictionary<string, PadSource>(capture.Layout);
            _options.Save();
        }

        return true;
    }

    /// <summary>Picks the controller a button is pressed on that was not held as picking began, and begins asking it for its controls as Godot gives it.</summary>
    private bool Pick()
    {
        foreach ((int controller, HashSet<int> held) in _held)
        {
            held.RemoveWhere(button => !Pressed(controller, button));
            if (!Enumerable.Range(0, ControllerInput.Buttons).Any(button => Pressed(controller, button) && !held.Contains(button)))
                continue;
            _id = ControllerInput.IdOf(controller);
            _capture = new LayoutCapture(new GodotPad(controller), _options.Stick.Deadzone);
            return true;
        }

        return false;
    }

    private static bool Pressed(int controller, int button) => Godot.Input.IsJoyButtonPressed(controller, (Godot.JoyButton)button);
}

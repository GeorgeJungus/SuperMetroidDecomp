using Engine.Core;
using Godot;

namespace Engine.Input;

/// <summary>
/// The player's devices as an input source. It reads the keys by Godot's input map, where each action's name is bound
/// to the player's keys, and the controllers through <see cref="ControllerInput"/>, Godot's own state of them passed
/// through but for a controller the player made a layout for (#4753): an action is down while a controller's button
/// or axis bound to it is, an axis pushed the deadzone (<see cref="Options.Stick"/>), and a stick is read as one push for
/// the actions bound to its axes. It remembers every press between two updates so that a quick tap is not lost, and
/// reads only the controllers that are read (<see cref="Controllers"/>), worked out again as controllers come and go.
/// </summary>
public partial class DeviceInputSource : Node, IInputSource
{
    /// <summary>The actions this source watches.</summary>
    private readonly List<GameAction> _actions = [];

    /// <summary>The actions that went down since they were last taken.</summary>
    private readonly HashSet<GameAction> _pressedSinceTaken = [];

    /// <summary>The buttons that went down since they were last taken, in order.</summary>
    private readonly List<string> _buttonsSinceTaken = [];

    /// <summary>For each controller, what was down on it as it was last read: as a press is taken, and as an action is held.</summary>
    private readonly Dictionary<int, HashSet<string>> _shown = [], _held = [];

    /// <summary>The options whose bindings and reading of the sticks are read; none until <see cref="Watch"/>.</summary>
    private Options? _options;

    /// <summary>The controllers as the game reads them; none until <see cref="Watch"/>.</summary>
    private ControllerInput? _controllerInput;

    /// <summary>The controllers read, by Godot's numbers for them, as they stood when they last came or went.</summary>
    private HashSet<int> _controllers = [];

    /// <summary>
    /// Sets the actions to watch, each of which must be an action in Godot's input map, and the options whose bindings
    /// say which keys, buttons and axes give them.
    /// </summary>
    /// <exception cref="InvalidOperationException">An action is not in the input map.</exception>
    public void Watch(IEnumerable<GameAction> actions, Options options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
        _controllerInput = new ControllerInput(options);
        _actions.Clear();
        foreach (GameAction action in actions)
        {
            if (!InputMap.HasAction(action.Name))
                throw new InvalidOperationException($"The input map has no action named \"{action.Name}\".");
            _actions.Add(action);
        }

        _controllers = [.. Controllers.Read()];
    }

    /// <inheritdoc/>
    public override void _EnterTree() => Godot.Input.JoyConnectionChanged += ControllersChanged;

    /// <inheritdoc/>
    public override void _ExitTree() => Godot.Input.JoyConnectionChanged -= ControllersChanged;

    /// <summary>A controller came or went: the controllers read are worked out again.</summary>
    private void ControllersChanged(long controller, bool connected) => _controllers = [.. Controllers.Read()];

    /// <inheritdoc/>
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventJoypadButton or InputEventJoypadMotion)
        {
            if (_controllers.Contains(@event.Device))
                Read(@event.Device);
            return;
        }

        if (Core.Options.KeyOf(@event) is { } key)
            _buttonsSinceTaken.Add(key);
        foreach (GameAction action in _actions)
        {
            if (@event.IsActionPressed(action.Name))
                _pressedSinceTaken.Add(action);
        }
    }

    /// <summary>
    /// Reads <paramref name="controller"/> as something of it changed: what went down on it is taken as pressed, a
    /// button or an axis pushed half its reach as the buttons pressed, and the actions bound to what it holds.
    /// </summary>
    private void Read(int controller)
    {
        HashSet<string> shown = [.. Reading().Down(controller, Core.Options.AxisPressed)];
        _buttonsSinceTaken.AddRange(shown.Except(_shown.GetValueOrDefault(controller) ?? []));
        _shown[controller] = shown;

        HashSet<string> held = Held(controller);
        _pressedSinceTaken.UnionWith(ActionsOf(held.Except(_held.GetValueOrDefault(controller) ?? [])));
        _held[controller] = held;
        _pressedSinceTaken.UnionWith(OnSticks([controller]));
    }

    /// <inheritdoc/>
    public IReadOnlySet<GameAction> TakeActionsDown()
    {
        var down = new HashSet<GameAction>(_pressedSinceTaken);
        foreach (GameAction action in _actions)
        {
            if (Godot.Input.IsActionPressed(action.Name))
                down.Add(action);
        }

        foreach (int controller in _controllers)
            down.UnionWith(ActionsOf(Held(controller)));
        down.UnionWith(OnSticks(_controllers));
        _pressedSinceTaken.Clear();
        return down;
    }

    /// <inheritdoc/>
    public IReadOnlyList<string> TakeButtonsPressed()
    {
        List<string> taken = [.. _buttonsSinceTaken];
        _buttonsSinceTaken.Clear();
        return taken;
    }

    /// <summary>What <paramref name="controller"/> holds for the actions: its buttons pressed and its axes pushed the deadzone, but for the sticks, which are read as one push each.</summary>
    private HashSet<string> Held(int controller) =>
        [.. Reading().Down(controller, Watched().Stick.Deadzone).Where(button => !IsStickBinding(button))];

    private static bool IsStickBinding(string button) => button.StartsWith("axis:", StringComparison.Ordinal)
        && StickReading.IsStickAxis(int.Parse(button["axis:".Length..^1], System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>The actions bound to any of <paramref name="buttons"/>.</summary>
    private IEnumerable<GameAction> ActionsOf(IEnumerable<string> buttons)
    {
        Options options = Watched();
        var down = buttons.ToHashSet();
        return down.Count == 0 ? [] : _actions.Where(action => options.ButtonsOf(action.Name).Any(down.Contains));
    }

    /// <summary>The actions the sticks of <paramref name="controllers"/> give as they are pushed now.</summary>
    private IEnumerable<GameAction> OnSticks(IEnumerable<int> controllers)
    {
        Options options = Watched();
        ControllerInput read = Reading();
        var ways = new HashSet<string>();
        foreach (int controller in controllers)
        {
            foreach ((JoyAxis across, JoyAxis down) in StickReading.Sticks)
                ways.UnionWith(options.Stick.Ways(across, down, read.GetJoyAxis(controller, (int)across), read.GetJoyAxis(controller, (int)down)));
        }

        return ActionsOf(ways);
    }

    private Options Watched() => _options ?? throw new InvalidOperationException("The devices are read before they are told what to watch.");

    private ControllerInput Reading() => _controllerInput ?? throw new InvalidOperationException("The devices are read before they are told what to watch.");
}

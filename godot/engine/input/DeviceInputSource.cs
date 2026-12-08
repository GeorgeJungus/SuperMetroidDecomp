using Engine.Core;
using Godot;

namespace Engine.Input;

/// <summary>
/// The player's devices as an input source. It reads Godot's input map, where each action's name is bound to the
/// player's buttons, and the controllers' sticks, each as one push read as the options say (<see cref="Options.Stick"/>),
/// for an action bound to a stick's axis; and it remembers every press between two updates so that a quick tap is not lost.
/// It reads only the controllers that are read (<see cref="Controllers"/>), and as controllers come and go puts the
/// bindings back into the input map for those then read.
/// </summary>
public partial class DeviceInputSource : Node, IInputSource
{
    /// <summary>The actions this source watches.</summary>
    private readonly List<GameAction> _actions = [];

    /// <summary>The actions that went down since they were last taken.</summary>
    private readonly HashSet<GameAction> _pressedSinceTaken = [];

    /// <summary>The buttons that went down since they were last taken, in order.</summary>
    private readonly List<string> _buttonsSinceTaken = [];

    /// <summary>The options whose bindings and reading of the sticks are read; none until <see cref="Watch"/>.</summary>
    private Options? _options;

    /// <summary>The controllers read, by Godot's numbers for them, as they stood when they last came or went.</summary>
    private HashSet<int> _controllers = [];

    /// <summary>
    /// Sets the actions to watch, each of which must be an action in Godot's input map, and the options whose bindings
    /// say which of them a stick gives; and gives Godot the layouts the player made for controllers it reads wrongly
    /// (<see cref="Options.GiveLayouts"/>), before the controllers are read.
    /// </summary>
    /// <exception cref="InvalidOperationException">An action is not in the input map.</exception>
    public void Watch(IEnumerable<GameAction> actions, Options options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
        _actions.Clear();
        foreach (GameAction action in actions)
        {
            if (!InputMap.HasAction(action.Name))
                throw new InvalidOperationException($"The input map has no action named \"{action.Name}\".");
            _actions.Add(action);
        }

        options.GiveLayouts();
        _controllers = [.. Controllers.Read()];
    }

    /// <inheritdoc/>
    public override void _EnterTree() => Godot.Input.JoyConnectionChanged += ControllersChanged;

    /// <inheritdoc/>
    public override void _ExitTree() => Godot.Input.JoyConnectionChanged -= ControllersChanged;

    /// <summary>A controller came or went: the controllers read are worked out again, and the bindings put back for them.</summary>
    private void ControllersChanged(long controller, bool connected)
    {
        if (_options is not { } options)
            return;
        IReadOnlyList<int> read = Controllers.Read();
        _controllers = [.. read];
        options.ApplyBindings(_actions, read);
    }

    /// <inheritdoc/>
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventJoypadButton or InputEventJoypadMotion && !_controllers.Contains(@event.Device))
            return;
        if (Core.Options.ButtonOf(@event) is { } button)
            _buttonsSinceTaken.Add(button);
        foreach (GameAction action in _actions)
        {
            if (@event.IsActionPressed(action.Name))
                _pressedSinceTaken.Add(action);
        }

        if (@event is InputEventJoypadMotion motion && StickReading.IsStickAxis((int)motion.Axis))
            _pressedSinceTaken.UnionWith(OnSticks([motion.Device]));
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

    /// <summary>The actions the sticks of <paramref name="controllers"/> give as they are pushed now.</summary>
    private IEnumerable<GameAction> OnSticks(IEnumerable<int> controllers)
    {
        Options options = _options ?? throw new InvalidOperationException("The devices are read before they are told what to watch.");
        var ways = new HashSet<string>();
        foreach (int controller in controllers)
        {
            foreach ((JoyAxis across, JoyAxis down) in StickReading.Sticks)
                ways.UnionWith(options.Stick.Ways(across, down, Godot.Input.GetJoyAxis(controller, across), Godot.Input.GetJoyAxis(controller, down)));
        }

        return ways.Count == 0 ? [] : _actions.Where(action => options.ButtonsOf(action.Name).Any(ways.Contains));
    }
}

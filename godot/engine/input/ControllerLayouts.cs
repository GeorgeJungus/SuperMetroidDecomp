using Godot;

namespace Engine.Input;

/// <summary>
/// Layouts of the player's own, made for controllers Godot reads wrongly (#4753): each given to Godot's controller
/// layer for the controller's id, which corrects the controller beneath everything that reads it, the bindings and the
/// stick as much as the game. Kept in the player's options (<see cref="Core.Options.Layouts"/>); on Windows only.
/// </summary>
public static class ControllerLayouts
{
    /// <summary>The name Godot gives a controller laid out by the player.</summary>
    private const string Name = "Player Layout";

    /// <summary>Whether layouts of the player's own are made and given: on Windows only, the owner's.</summary>
    public static bool Supported => OS.GetName() == "Windows";

    /// <summary>The id by which Godot knows <paramref name="controller"/>'s kind, which a layout is kept and given for.</summary>
    public static string IdOf(int controller) => Godot.Input.GetJoyGuid(controller);

    /// <summary>Gives Godot <paramref name="layout"/> (<see cref="LayoutCapture.Layout"/>) for controllers of the id <paramref name="id"/>, in place of the one it had.</summary>
    public static void Give(string id, string layout)
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        ArgumentNullException.ThrowIfNull(layout);
        Godot.Input.AddJoyMapping(string.Join(",", ((string[])[id, Name, layout, "platform:Windows"]).Where(part => part.Length > 0)), true);
    }
}

/// <summary>The state of one of Godot's controllers, read from Godot as it is now.</summary>
public sealed class GodotPad(int controller) : IPadState
{
    /// <inheritdoc/>
    public bool IsPressed(int button) => Godot.Input.IsJoyButtonPressed(controller, (JoyButton)button);

    /// <inheritdoc/>
    public float Axis(int axis) => Godot.Input.GetJoyAxis(controller, (JoyAxis)axis);
}

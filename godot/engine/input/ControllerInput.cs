using Engine.Core;
using Godot;

namespace Engine.Input;

/// <summary>What a controller's buttons and axes are now, by Godot's numbers.</summary>
public interface IPadState
{
    /// <summary>Whether button <paramref name="button"/> is pressed.</summary>
    bool IsPressed(int button);

    /// <summary>Where axis <paramref name="axis"/> is.</summary>
    float Axis(int axis);
}

/// <summary>
/// The controllers as the game reads them (#4753): Godot's own state of each controller's buttons and axes passed
/// through, but changed where the player made a layout for the controller's kind (<see cref="Options.Layouts"/>), so
/// that what the bindings, the sticks and the menus read is what the player meant each control to be
/// (<see cref="LaidOutPad"/>). Everything of the game that reads a controller reads it here, never from Godot.
/// </summary>
public sealed class ControllerInput(Options options)
{
    /// <summary>How many buttons and axes Godot reads of a controller.</summary>
    public const int Buttons = (int)JoyButton.Max, Axes = (int)JoyAxis.Max;

    /// <summary>The id of <paramref name="device"/>'s kind, which a layout is kept by.</summary>
    public static string IdOf(int device) => Godot.Input.GetJoyGuid(device);

    /// <summary>Whether <paramref name="device"/>'s button <paramref name="button"/> is pressed: Godot's answer, through the device's layout where it has one.</summary>
    public bool IsJoyButtonPressed(int device, int button) => Pad(device).IsPressed(button);

    /// <summary>Where <paramref name="device"/>'s axis <paramref name="axis"/> is: Godot's answer, through the device's layout where it has one.</summary>
    public float GetJoyAxis(int device, int axis) => Pad(device).Axis(axis);

    /// <summary>
    /// What is down on <paramref name="device"/>, as bindings write it: each button pressed, and each axis pushed at
    /// least <paramref name="least"/> one way.
    /// </summary>
    public IEnumerable<string> Down(int device, float least)
    {
        IPadState pad = Pad(device);
        for (int button = 0; button < Buttons; button++)
        {
            if (pad.IsPressed(button))
                yield return $"pad:{button}";
        }

        for (int axis = 0; axis < Axes; axis++)
        {
            float pushed = pad.Axis(axis);
            if (pushed != 0 && Math.Abs(pushed) >= least)
                yield return Options.AxisButton(axis, pushed > 0);
        }
    }

    /// <summary><paramref name="device"/> as Godot gives it, read through the layout kept for its kind where there is one.</summary>
    private IPadState Pad(int device)
    {
        var given = new GodotPad(device);
        return options.Layouts.TryGetValue(IdOf(device), out Dictionary<string, PadSource>? layout)
            ? new LaidOutPad(given, layout, options.Stick.Deadzone)
            : given;
    }
}

/// <summary>A controller as Godot gives it: what <see cref="ControllerInput"/> passes through, and what a layout is made from.</summary>
public sealed class GodotPad(int controller) : IPadState
{
    /// <inheritdoc/>
    public bool IsPressed(int button) => Godot.Input.IsJoyButtonPressed(controller, (JoyButton)button);

    /// <inheritdoc/>
    public float Axis(int axis) => Godot.Input.GetJoyAxis(controller, (JoyAxis)axis);
}

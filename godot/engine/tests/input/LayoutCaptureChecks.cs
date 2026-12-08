using Engine.Input;

namespace Engine.Tests.Input;

/// <summary>
/// Checks that a controller's own layout is made from the controls pressed when asked for (#4753): each taken from the
/// controller's own button, hat or axis, as the pass-through layout gives it; a control nothing answers left out.
/// </summary>
public sealed class LayoutCaptureChecks
{
    /// <summary>A controller as Godot reads it under the pass-through layout: its buttons and its axes, the triggers from nothing to one.</summary>
    private sealed class Pad : IPadState
    {
        public HashSet<int> Pressed { get; } = [];

        public float[] Axes { get; } = [0, 0, 0, 0, 0.5f, 0.5f];

        public bool IsPressed(int button) => Pressed.Contains(button);

        public float Axis(int axis) => Axes[axis];
    }

    /// <summary>Asks for the control asked for now, by pressing <paramref name="press"/>, then letting it go with <paramref name="release"/>.</summary>
    private static void Answer(LayoutCapture capture, Action press, Action release, string what)
    {
        press();
        Expect.True(capture.Step(), $"{what} answers {capture.Current?.Name}");
        release();
        if (!capture.IsDone)
            Expect.True(!capture.Step(), $"letting go of {what} answers nothing");
    }

    /// <summary>
    /// Lets the control asked for now go unanswered until it is left out, <paramref name="waited"/> updates having gone
    /// since it was asked for: one after an answer, whose letting go is the next control's first update.
    /// </summary>
    private static void Skip(LayoutCapture capture, int waited = 0)
    {
        string? name = capture.Current?.Name;
        for (int update = waited + 1; update < LayoutCapture.Wait; update++)
            Expect.True(!capture.Step(), $"{name} waits {update} updates");
        Expect.True(capture.Step(), $"{name} is left out after {LayoutCapture.Wait} updates");
    }

    [Check]
    public void TheOwnersPadIsLaidOutFromWhatItSends()
    {
        // The owner's SNES-style pad sends L and R as its buttons 4 and 5, its D-pad as axes 0 and 1, Select and Start
        // as 8 and 9, and its face buttons bottom, right, left and top as 2, 1, 3 and 0.
        var pad = new Pad();
        var capture = new LayoutCapture(pad, 0.2f);
        Expect.True(!capture.Step(), "the first update notes where the axes rest");

        void Button(int button, string what) => Answer(capture, () => pad.Pressed.Add(button), () => pad.Pressed.Remove(button), what);
        void Push(int axis, float to, string what) => Answer(capture, () => pad.Axes[axis] = to, () => pad.Axes[axis] = 0, what);

        Button(4, "L");
        Skip(capture, 1);
        Skip(capture);
        Button(5, "R");
        Skip(capture, 1);
        Skip(capture);
        Push(1, -1, "up");
        Push(1, 1, "down");
        Push(0, -1, "left");
        Push(0, 1, "right");
        for (int stick = 0; stick < 4; stick++)
            Skip(capture, stick == 0 ? 1 : 0);
        Button(9, "Start");
        Button(8, "Select");
        Button(2, "the bottom face button");
        Button(1, "the right face button");
        Button(3, "the left face button");
        Button(0, "the top face button");

        Expect.True(capture.IsDone, "every control has been asked for");
        Expect.Equal(
            "leftshoulder:b4,rightshoulder:b5,dpup:-a1,dpdown:+a1,dpleft:-a0,dpright:+a0,start:b9,back:b8,a:b2,b:b1,x:b3,y:b0",
            capture.Layout);
    }

    [Check]
    public void WhatIsHeldAsAControlIsAskedForAnswersItOnlyOnceLetGo()
    {
        // The button CONTINUE was chosen by is still held as L1 is asked for.
        var pad = new Pad();
        pad.Pressed.Add(1);
        var capture = new LayoutCapture(pad, 0.2f);
        capture.Step();
        Expect.True(!capture.Step(), "the button held is no answer");
        pad.Pressed.Remove(1);
        Expect.True(!capture.Step(), "nor letting it go");
        pad.Pressed.Add(11);
        Expect.True(capture.Step(), "the hat pressed up answers L1");
        Expect.Equal("leftshoulder:h0.1", capture.Layout);
    }

    [Check]
    public void AStickIsAnsweredByAnAxisAlone()
    {
        var pad = new Pad();
        var capture = new LayoutCapture(pad, 0.2f);
        capture.Step();
        for (int control = 0; control < 10; control++)
            Skip(capture);
        Expect.Equal("leftx", capture.Current?.Name);
        pad.Pressed.Add(3);
        Expect.True(!capture.Step(), "a button is no stick");
        pad.Axes[2] = -0.9f;
        Expect.True(capture.Step(), "the axis pushed answers it");
        Expect.Equal("leftx:a2~", capture.Layout);
    }

    [Check]
    public void AnAxisGivesAControlAsItRestsAndIsPushed()
    {
        Expect.Equal("a0", LayoutCapture.AxisSource(LayoutCapture.Kind.Stick, 0, 0, 1));
        Expect.Equal("a1~", LayoutCapture.AxisSource(LayoutCapture.Kind.Stick, 1, 0, -1));
        Expect.Equal("a4", LayoutCapture.AxisSource(LayoutCapture.Kind.Trigger, 4, -1, 1));
        Expect.Equal("a5~", LayoutCapture.AxisSource(LayoutCapture.Kind.Trigger, 5, 1, -1));
        Expect.Equal("-a2", LayoutCapture.AxisSource(LayoutCapture.Kind.Trigger, 2, 0, -1));
        Expect.Equal("+a1", LayoutCapture.AxisSource(LayoutCapture.Kind.Button, 1, 0, 1));
    }

    [Check]
    public void TheTriggersAreReadAsTheWholeOfTheControllersAxis()
    {
        // A trigger of Godot's reads a half at the controller's axis at rest: pushed to nothing, it is the axis's minus end.
        var pad = new Pad();
        var capture = new LayoutCapture(pad, 0.2f);
        capture.Step();
        Skip(capture);
        pad.Axes[4] = 0;
        Expect.True(capture.Step(), "axis 4 pushed to its minus end answers L2");
        Expect.Equal("lefttrigger:-a4", capture.Layout);
    }

    [Check]
    public void ThePassThroughLayoutGivesEachButtonAndAxisItsOwn()
    {
        string[] identity = LayoutCapture.Identity.Split(',');
        Expect.Equal(27, identity.Length);
        foreach (string part in (string[])["a:b0", "rightshoulder:b10", "dpup:h0.1", "dpdown:h0.4", "dpleft:h0.8", "dpright:h0.2", "misc1:b11", "touchpad:b16", "leftx:a0", "righttrigger:a5"])
            Expect.True(identity.Contains(part), $"the pass-through layout has {part}");
    }
}

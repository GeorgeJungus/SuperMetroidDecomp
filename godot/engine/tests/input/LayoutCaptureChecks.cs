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
        // The owner's iNNEXT pad (0079:0011), as Godot's own layout for it ("Retro Controller": rightshoulder:b4,
        // righttrigger:b5, a:b1, b:b2, x:b0, y:b3, back:b8, start:b9, the D-pad on axes 3 and 4) and the owner's presses
        // under it (L read as the right shoulder, R as the right trigger) show it sending: L and R as its buttons 4 and
        // 5, Select and Start as 8 and 9, the face buttons bottom, right, left and top as 1, 2, 0 and 3, and the D-pad on
        // its axes 3 and 4. Under the pass-through layout its buttons 0 to 4 are Godot's 0 to 4 and 5 to 9 Godot's 6 to
        // 10, past Guide, which Godot does not report (R put on Guide was never read); its axis 4 is a trigger of Godot's,
        // resting at a half.
        var pad = new Pad();
        var capture = new LayoutCapture(pad, 0.2f);
        Expect.True(!capture.Step(), "the first update notes where the axes rest");

        void Button(int button, string what) => Answer(capture, () => pad.Pressed.Add(button), () => pad.Pressed.Remove(button), what);
        void Push(int axis, float to, string what)
        {
            float rest = pad.Axes[axis];
            Answer(capture, () => pad.Axes[axis] = to, () => pad.Axes[axis] = rest, what);
        }

        Button(4, "L");
        Skip(capture, 1);
        Skip(capture);
        Button(6, "R");
        Skip(capture, 1);
        Skip(capture);
        Push(4, 0, "up");
        Push(4, 1, "down");
        Push(3, -1, "left");
        Push(3, 1, "right");
        for (int stick = 0; stick < 4; stick++)
            Skip(capture, stick == 0 ? 1 : 0);
        Button(10, "Start");
        Button(9, "Select");
        Button(1, "the bottom face button");
        Button(2, "the right face button");
        Button(0, "the left face button");
        Button(3, "the top face button");

        Expect.True(capture.IsDone, "every control has been asked for");
        Expect.Equal(
            "leftshoulder:b4,rightshoulder:b5,dpup:-a4,dpdown:+a4,dpleft:-a3,dpright:+a3,start:b9,back:b8,a:b1,b:b2,x:b0,y:b3",
            capture.Layout);
    }

    [Check]
    public void GuideIsGivenNoneOfTheControllersButtons()
    {
        // Godot does not report Guide (5): the controller's button 5 is Godot's Start (6), and Guide pressed answers nothing.
        string[] identity = LayoutCapture.Identity.Split(',');
        Expect.True(!identity.Any(part => part.StartsWith("guide:", StringComparison.Ordinal)), "the pass-through layout puts nothing on Guide");
        Expect.True(identity.Contains("start:b5"), "the controller's button 5 is Godot's Start");
        var pad = new Pad();
        var capture = new LayoutCapture(pad, 0.2f);
        capture.Step();
        pad.Pressed.Add(5);
        Expect.True(!capture.Step(), "Guide answers nothing");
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
        Expect.Equal(26, identity.Length);
        foreach (string part in (string[])["a:b0", "back:b4", "rightshoulder:b9", "dpup:h0.1", "dpdown:h0.4", "dpleft:h0.8", "dpright:h0.2", "misc1:b10", "touchpad:b15", "leftx:a0", "righttrigger:a5"])
            Expect.True(identity.Contains(part), $"the pass-through layout has {part}");
    }
}

namespace Engine.Input;

/// <summary>
/// The controllers the game reads (#4750): every one connected, but one Godot has no layout for while one of the same
/// maker and model is connected with a layout. Windows can offer one pad several times, as an Xbox controller and as
/// plain ones (an 8BitDo Ultimate 2 as three); read by every one, each press would come once by the layout and again by
/// the plain ones' raw button numbers, which land on other buttons' bindings.
/// </summary>
public static class Controllers
{
    /// <summary>The controllers connected now that are read, by Godot's numbers for them.</summary>
    public static IReadOnlyList<int> Read() =>
        Read(Godot.Input.GetConnectedJoypads().Select(id => new Controller(id, Godot.Input.IsJoyKnown(id), ModelOf(id))));

    /// <summary>The controllers of <paramref name="connected"/> that are read.</summary>
    public static IReadOnlyList<int> Read(IEnumerable<Controller> connected)
    {
        ArgumentNullException.ThrowIfNull(connected);
        List<Controller> all = [.. connected];
        HashSet<string> laidOut = [.. all.Where(each => each.Known && each.Model is not null).Select(each => each.Model!)];
        return [.. all.Where(each => each.Known || each.Model is null || !laidOut.Contains(each.Model)).Select(each => each.Id)];
    }

    /// <summary>A controller's maker and model, as its vendor and product ids; none where Godot has not got them.</summary>
    private static string? ModelOf(int id)
    {
        Godot.Collections.Dictionary info = Godot.Input.GetJoyInfo(id);
        return info.ContainsKey("vendor_id") && info.ContainsKey("product_id")
            ? $"{info["vendor_id"].AsString()}:{info["product_id"].AsString()}"
            : null;
    }
}

/// <summary>A connected controller: Godot's number for it, whether Godot has a layout for it, and its maker and model (none where unknown).</summary>
public readonly record struct Controller(int Id, bool Known, string? Model);

using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Rooms.Doors;

/// <summary>
/// The paint a door cap's closed and opening images show (#2546): the blue cap's, the grey cap's, or the paint one
/// coloured cap's colour names (<see cref="ColoredDoorDefinitions.Colors"/>). Each paint draws the cap facing a way and
/// showing a look.
/// </summary>
internal abstract partial class DoorCapPaint
{
    /// <summary>Only the paints below draw a cap.</summary>
    private DoorCapPaint()
    {
    }

    /// <summary>The paint of a cap coloured <paramref name="color"/>, which that colour's definition holds.</summary>
    internal static DoorCapPaint OfColor(ColoredDoorColor color) => new ColoredPaint(color);

    /// <summary>A coloured cap's paint, pictured by the coloured-door frames of <paramref name="color"/>.</summary>
    /// <param name="color">The cap's colour.</param>
    private sealed partial class ColoredPaint(ColoredDoorColor color) : DoorCapPaint
    {
    }
}

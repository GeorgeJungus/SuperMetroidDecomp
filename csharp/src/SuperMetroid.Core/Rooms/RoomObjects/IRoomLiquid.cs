namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>The room liquid as room objects read and move it (#1395, #1987). The room FX state implements it.</summary>
public interface IRoomLiquid
{
    /// <summary>Moves the liquid's surface to room line <paramref name="line"/>, keeping its fraction.</summary>
    void SetLiquidLevel(int line);

    /// <summary>Sets the liquid moving toward its target at <paramref name="speed"/> once it has waited <paramref name="delay"/> updates.</summary>
    void MoveLiquidAfter(int delay, SignedEightEight speed);
}

using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// What one room-object step reaches: the room-object owners, the room, the frame's inputs and the step's own outcome.
/// Family steps, per-frame steps and room-object behaviours all run against it.
/// </summary>
/// <param name="RoomObjects">The room's room-object owners.</param>
/// <param name="Level">The room's level data, which block draws and terrain changes write.</param>
/// <param name="Frame">What the room objects read from the rest of the update.</param>
/// <param name="Outcome">
/// The step's outcome, which its pickups, station actions and thrown projectiles join for the update to act on (#2514).
/// </param>
internal readonly partial record struct RoomObjectStepContext(
    IRoomObjects RoomObjects, RoomLevelData Level, RoomObjectFrameInputs Frame, RoomObjectStepOutcome Outcome)
{
    /// <summary>Draws <paramref name="draw"/> at the place's block through its family, as a timed draw does.</summary>
    internal void Draw(RoomObjectPlace place, RoomObjectDraw draw) => Ensure.NotNull(draw).Draw(Level, place.Block, RoomObjects.Drawing);
}

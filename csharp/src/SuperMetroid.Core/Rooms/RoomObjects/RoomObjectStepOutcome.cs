namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// What one room-object step leaves for the update that ran it to act on (#2514): the items collected, the stations'
/// actions and the enemy projectiles the room objects threw, each in the order the step made them. Every step builds its
/// own outcome and returns it; nothing in it outlives the update that acts on it.
/// </summary>
public sealed partial class RoomObjectStepOutcome
{
}

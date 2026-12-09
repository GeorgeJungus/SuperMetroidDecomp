namespace SuperMetroid.Core.Rooms.Doors;

/// <summary>
/// What Samus's collision with the room's door blocks has left for the game to act on (#2545): the door she entered, which
/// the door transition goes through, and her stand at the elevator's door, which reaches the elevator on the next update.
/// Both belong to the room: the door waits through a message box the same update opened, the pause's last darkening
/// updates and the transition's own updates until the destination loads, and a room left behind takes both with it.
/// </summary>
internal sealed partial class RoomDoorContacts
{
    /// <summary>
    /// Samus's stand at the elevator's door, which waits for the elevator. Every gameplay update runs the enemies before
    /// Samus's collision, so the elevator takes a stand her collision makes at the start of the next update's enemies, never
    /// on the update she made it. The one-update delay is gameplay-observable: the elevator leaves an update after she stands
    /// at its door.
    /// </summary>
    internal ElevatorStandAtDoor ElevatorStand { get; } = new();

    /// <summary>
    /// The door Samus's collision entered, until the door transition goes through it or the reserve refill's beginning
    /// forgets it; null while she has entered none. The first door she enters is the one she goes through.
    /// </summary>
    public DoorDefinition? EnteredDoor { get; private set; }

    /// <summary>Acts on one of Samus's door-block contacts: a door she enters, or her stand at the elevator's door.</summary>
    /// <param name="contact">The contact her collision made.</param>
    internal void Meet(DoorContact contact)
    {
        Ensure.NotNull(contact).React(MeetReactions, this);
    }

    /// <summary>What <c>Meet</c> does on each <see cref="DoorContact"/>, built once (#2553).</summary>
    private static DoorContactReactions<RoomDoorContacts> MeetReactions { get; } = new(
        EntersDoor: static (entered, owner) => owner.EnteredDoor ??= entered.Door,
        StandsAtElevator: static (_, owner) => owner.ElevatorStand.Stand(),
        BrushesElevator: static (_, _) =>
        {
        });
}

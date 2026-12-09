namespace SuperMetroid.Core.Progression;

/// <summary>
/// The installed key of each <see cref="StoryEvent"/> (#2520), written out so renaming a member never changes a name
/// the installation, an installed document or a save spells it by.
/// </summary>
internal static partial class StoryEventKeys
{
    /// <summary>
    /// The order a save lists the story events that have happened (#2543), written out beside the keys so reordering
    /// StoryEvent's members never changes the bytes of a save the game writes. A save is read in any order.
    /// </summary>
    internal static IReadOnlyList<StoryEvent> SavedOrder { get; } =
    [
        StoryEvent.ZebesAwake,
        StoryEvent.BabyMetroidAteSidehopper,
        StoryEvent.MotherBrainGlassDestroyed,
        StoryEvent.PhantoonStatueGrey,
        StoryEvent.RidleyStatueGrey,
        StoryEvent.DraygonStatueGrey,
        StoryEvent.KraidStatueGrey,
        StoryEvent.TourianUnlocked,
        StoryEvent.MaridiaNoobTubeBroken,
        StoryEvent.LowerNorfairChozoLoweredAcid,
        StoryEvent.ShaktoolClearedPath,
        StoryEvent.ZebesTimebombSet,
        StoryEvent.CrittersEscaped,
        StoryEvent.FirstMetroidHallCleared,
        StoryEvent.FirstMetroidShaftCleared,
        StoryEvent.SecondMetroidHallCleared,
        StoryEvent.SecondMetroidShaftCleared,
        StoryEvent.BabyMetroidEncounterMusicSkipped,
        StoryEvent.OutranSpeedBoosterLavaquake,
    ];
}

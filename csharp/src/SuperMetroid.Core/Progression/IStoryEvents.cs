namespace SuperMetroid.Core.Progression;

/// <summary>The story events that have happened, which room objects and enemies read and mark.</summary>
public interface IStoryEvents
{
    /// <summary>Marks <paramref name="storyEvent"/> as having happened.</summary>
    void Set(StoryEvent storyEvent);
}

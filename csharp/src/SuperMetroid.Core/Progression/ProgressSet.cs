namespace SuperMetroid.Core.Progression;

/// <summary>
/// Which members of a fixed kind of progress have happened (#1553): the story events that have happened, the item
/// locations collected, the doors opened for good. Each member is a named identity; the set lists them in the order its
/// kind declares them and rejects anything that is not one of them.
/// </summary>
/// <typeparam name="T">The kind of progress.</typeparam>
public sealed partial class ProgressSet<T>
    where T : notnull
{
    /// <summary>
    /// Every member of the kind, in its declared order. Members are found by equality in the lists themselves, so the set
    /// holds nothing derived from its members' hash codes, which a copy of the set made in another process could not use.
    /// </summary>
    private readonly IReadOnlyList<T> _kind;

    /// <summary>The members that have happened, each once.</summary>
    private readonly List<T> _happened = [];

    /// <summary>Creates the set of <paramref name="kind"/>'s members, none of which has happened.</summary>
    /// <param name="kind">Every member of the kind, in its declared order, each once.</param>
    /// <exception cref="ArgumentException"><paramref name="kind"/> lists a member twice.</exception>
    public ProgressSet(IReadOnlyList<T> kind)
    {
        _kind = Ensure.NotNull(kind);
        var members = new HashSet<T>(kind.Count);
        for (int place = 0; place < kind.Count; place++)
        {
            if (!members.Add(kind[place]))
                throw new ArgumentException($"{kind[place]} is listed twice.", nameof(kind));
        }
    }

    /// <summary>Whether <paramref name="member"/> has happened.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="member"/> is not one of the kind.</exception>
    public bool Contains(T member) => _happened.Contains(Member(member));

    /// <summary>Records that <paramref name="member"/> has happened.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="member"/> is not one of the kind.</exception>
    public void Add(T member)
    {
        if (!Contains(member))
            _happened.Add(member);
    }

    /// <summary><paramref name="member"/>, rejecting anything that is not one of the kind.</summary>
    private T Member(T member) =>
        _kind.Contains(member) ? member : throw new ArgumentOutOfRangeException(nameof(member), member, $"{member} is not a {typeof(T).Name} of this set.");
}

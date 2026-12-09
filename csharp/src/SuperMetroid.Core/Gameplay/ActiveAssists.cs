using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus;

namespace SuperMetroid.Core.Gameplay;

/// <summary>
/// The assists a gameplay runtime plays under (<see cref="Current"/>), and the owner of the two that change saved
/// progress: the granted loadout and the encounter reset applied when a save is loaded.
/// </summary>
internal sealed partial class ActiveAssists
{
    /// <summary>The assists the runtime currently plays under.</summary>
    public GameplayAssists Current { get; private set; }
}

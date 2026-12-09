using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Samus;

namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// Which way a Torizo faces and which foot it leads with, read from the state its entity owns (#2030, #2237), and the side
/// of it Samus is on, as its attack branches test it.
/// </summary>
internal static partial class TorizoFacing
{
    /// <summary>The Torizo's posture: its facing, its leading foot and whether it is turning around.</summary>
    internal static TorizoPosture Posture(TorizoEnemyState torizoEnemyState) =>
        torizoEnemyState.Posture;

    /// <summary>Whether the Torizo faces right.</summary>
    internal static bool FacesRight(TorizoEnemyState torizoEnemyState) => Posture(torizoEnemyState).Facing == HorizontalDirection.Right;
}

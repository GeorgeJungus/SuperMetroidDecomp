using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies;

namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// Torizo's state beyond what every enemy has. The Torizo's entity owns it as its species state (#2030).
/// </summary>
public sealed partial class TorizoEnemyState
{
    /// <summary>Which way Torizo faces, which foot leads and whether it is turning around (#2237).</summary>
    internal TorizoPosture Posture { get; set; }
}

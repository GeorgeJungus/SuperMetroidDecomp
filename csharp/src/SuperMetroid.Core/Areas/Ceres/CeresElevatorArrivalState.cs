using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Areas.Ceres.Artwork;

namespace SuperMetroid.Core.Areas.Ceres;

/// <summary>
/// The Ceres elevator arrival a new game starts with: the moving pad that lowers Samus and the stationary platform behind
/// it, which hides the landing recess until she lands and both leave.
/// </summary>
public sealed partial class CeresElevatorArrivalState : SuperMetroid.Core.Enemies.IActorInFrontOfSamus
{
}

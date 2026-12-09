namespace SuperMetroid.Core.Samus;

/// <summary>
/// Hands Samus's movement from one owner to another (<c>SamusMovementOwner</c>), each owner that ends another's
/// hold through its own operation (#2553). The shinespark, Crystal Flash, Draygon's hold and the drain keep their own state
/// after another owner takes over, so the owner that takes her movement, or the owner that gives it back to her pose, ends
/// their hold on it: none of them may resume once the newer owner lets go. Each owner ends exactly the holds it ends in
/// the game, which is not always every other hold: Draygon's hold leaves a shinespark beneath it until her release ends
/// it, and a knockback lets a stored shine stay stored. Her pose, the grapple and a knockback take her movement by their
/// own state, ending no other hold, so they have no operation here.
/// </summary>
internal static partial class SamusMovementHandOver
{
    /// <summary>
    /// The shinespark's windup takes Samus's movement from Crystal Flash. The new owner then starts its own state: this
    /// ends only the holds of the owners it displaces.
    /// </summary>
    /// <param name="samus">The Samus whose movement changes hands.</param>
    internal static void ToShinespark(SamusState samus) => Ensure.NotNull(samus).CrystalFlash.RelinquishMovement();
}

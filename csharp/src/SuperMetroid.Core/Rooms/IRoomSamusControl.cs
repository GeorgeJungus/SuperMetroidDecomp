namespace SuperMetroid.Core.Rooms;

/// <summary>The control locks room stations put on Samus and release (#1395). Samus's control implements it.</summary>
public interface IRoomSamusControl
{
    /// <summary>
    /// Locks Samus at a refill or map station: the player is locked out and nothing moves or animates her until the
    /// pause menu closes.
    /// </summary>
    void LockAtStation();
}

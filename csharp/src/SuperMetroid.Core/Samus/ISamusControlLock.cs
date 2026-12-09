namespace SuperMetroid.Core.Samus;

/// <summary>The stationary-script lock on Samus's controls.</summary>
public interface ISamusControlLock
{
    /// <summary>Locks Samus in place, taking her controls away.</summary>
    void DisableControls();
}

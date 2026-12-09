using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Rooms;

/// <summary>
/// Samus as room objects read and change her (#1395): her position and extent, energy and ammunition, equipment, the
/// controls stations lock, and the few questions room objects ask about her motion. Samus implements it.
/// </summary>
public interface IRoomSamus
{
    /// <summary>Samus's position in the room.</summary>
    FixedPosition<RoomPixels> Position { get; set; }

    /// <summary>Current energy.</summary>
    int Health { get; set; }

    /// <summary>Energy capacity.</summary>
    int MaxHealth { get; set; }

    /// <summary>Missiles carried.</summary>
    int Missiles { get; set; }

    /// <summary>Missile capacity.</summary>
    int MaxMissiles { get; set; }

    /// <summary>The controls stations lock and release.</summary>
    IRoomSamusControl Control { get; }

    /// <summary>Whether Samus is in a shinespark pose.</summary>
    bool IsShinesparking { get; }

    /// <summary>Whether Samus is running at speed-boosting speed.</summary>
    bool IsActivelySpeedBoosting { get; }
}

using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.Core.Samus;

/// <summary>Samus as room objects read and change her (#1395); every member reads or writes <paramref name="samus"/>.</summary>
internal sealed partial class SamusRoomView(SamusState samus) : IRoomSamus
{
    /// <inheritdoc/>
    public FixedPosition<RoomPixels> Position { get => samus.Position; set => samus.Position = value; }

    /// <inheritdoc/>
    public int Health { get => samus.Health; set => samus.Health = value; }

    /// <inheritdoc/>
    public int MaxHealth { get => samus.MaxHealth; set => samus.MaxHealth = value; }

    /// <inheritdoc/>
    public int Missiles { get => samus.Missiles; set => samus.Missiles = value; }

    /// <inheritdoc/>
    public int MaxMissiles { get => samus.MaxMissiles; set => samus.MaxMissiles = value; }

    /// <inheritdoc/>
    public IRoomSamusControl Control => samus.Control;

    /// <inheritdoc/>
    public bool IsShinesparking => SamusPoseMetadata.IsShinesparkPose(samus.Pose);

    /// <inheritdoc/>
    public bool IsActivelySpeedBoosting => samus.HorizontalSpeed.IsActivelySpeedBoosting;
}

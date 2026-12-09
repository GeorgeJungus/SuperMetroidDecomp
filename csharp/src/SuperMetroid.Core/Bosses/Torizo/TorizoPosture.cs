namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// A Bomb or Golden Torizo's posture (#2237): the way it faces, the foot its last step left forward, and whether it is
/// turning around. A step sets the facing and the foot and ends any turn; the turning cue sets the turn alone.
/// </summary>
/// <param name="Facing">The way the Torizo faces.</param>
/// <param name="LeadingFoot">The foot the Torizo's last step left forward, the one it stepped on.</param>
internal readonly partial record struct TorizoPosture(HorizontalDirection Facing, HorizontalDirection LeadingFoot)
{
    /// <summary>Whether the Torizo is turning around; its drool then sprays in every direction.</summary>
    internal bool IsTurning { get; private init; }
}

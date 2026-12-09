using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.Core.Samus;

/// <summary>
/// Samus's bomb jump (#1470, #2558), from the blast that starts it until it ends: which way it launches her, and whether
/// her pose handling has armed it. A blast starts it with a direction; the pose handling either rejects it, ending it, or
/// arms it, after which the same jump cannot be armed again. The rising arc reads the direction until the jump ends. A
/// bomb jump always has a direction; when Samus is not bomb jumping she holds none.
/// </summary>
public readonly partial record struct SamusBombJump
{
    /// <summary>Stores a jump not yet armed; a jump is made with <c>FromBlast</c> and <c>Arm</c>.</summary>
    private SamusBombJump(SamusBombJumpDirection direction) => Direction = direction;

    /// <summary>Which way the jump launches Samus.</summary>
    public SamusBombJumpDirection Direction { get; }

    /// <summary>Whether Samus's pose handling has armed the jump.</summary>
    public bool IsArmed { get; private init; }

    /// <summary>Whether the jump waits for Samus's pose handling to arm or reject it.</summary>
    public bool AwaitsPoseHandling => !IsArmed;
}

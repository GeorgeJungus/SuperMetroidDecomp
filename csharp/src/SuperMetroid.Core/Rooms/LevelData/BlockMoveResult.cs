namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>Observable result of one room-block movement scan.</summary>
public readonly partial record struct BlockMoveResult(
    SignedSixteenSixteen AcceptedDisplacement,
    bool Collided,
    SolidEnemyCollisionResult? EnemyCollision = null)
{
}

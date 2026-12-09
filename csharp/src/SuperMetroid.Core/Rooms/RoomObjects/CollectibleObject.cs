using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// An item or tank lying in the room (#1554). It holds its kind,
/// its presentation (exposed, in a Chozo orb or in a shot block) and its phase as domain values, and shows what its phase
/// shows on the shared animation player (<see cref="CollectibleSequenceAnimations"/>, #2480): an exposed item alternates
/// its two looks until Samus touches it; a Chozo orb cycles its shell until a shot breaks it; a shot block reveals its
/// item for a while and then conceals it again. A touch is collected on the next update, ahead of the image the item
/// shows; the item then waits for its pickup message and, once the message closes, shows its empty block and leaves, or
/// leaves its shot block empty and respawns it.
/// </summary>
/// <param name="kind">The item or tank.</param>
/// <param name="presentation">How the item lies: exposed, in a Chozo orb or in a shot block.</param>
/// <param name="terrain">The terrain the item writes its looks into: a tank's own blocks, or the block pair an item that shows its own picture took.</param>
/// <param name="phase">The phase the item's setup leaves it in.</param>
/// <param name="location">Where the item lies in the game's item record, as its placement named it.</param>
/// <param name="savedTerrain">The block the item's setup left at its place, which a shot block's return restores.</param>
internal sealed partial class CollectibleObject(
    InWorldCollectibleKind kind,
    CollectiblePresentation presentation,
    CollectibleTerrain terrain,
    CollectiblePhase phase,
    ItemLocation location,
    RoomTerrainBlock savedTerrain) : RoomObjectBehaviour
{
    /// <summary>Inventory or capacity item granted when this item is collected.</summary>
    public InWorldCollectibleKind Kind { get; } = kind;
    /// <summary>Current reveal, visible, message, empty, or respawn phase.</summary>
    public CollectiblePhase Phase { get; private set; } = phase;

    /// <summary>
    /// A touch or a shot reached the item in a phase that takes it, which the item reacts to on its next update (#2545):
    /// a touched item is collected, a shot orb bursts and a shot block crumbles. Reaching it again before then changes
    /// nothing.
    /// </summary>
    /// <exception cref="InvalidOperationException">The item's phase takes no touch or shot.</exception>
    internal void Trigger() => Phase = Phase switch
    {
        CollectiblePhase.Visible or CollectiblePhase.VisibleTouched => CollectiblePhase.VisibleTouched,
        CollectiblePhase.ShotBlockVisible or CollectiblePhase.ShotBlockVisibleTouched => CollectiblePhase.ShotBlockVisibleTouched,
        CollectiblePhase.ChozoOrb or CollectiblePhase.ChozoOrbShot => CollectiblePhase.ChozoOrbShot,
        CollectiblePhase.ShotBlock or CollectiblePhase.ShotBlockShot => CollectiblePhase.ShotBlockShot,
        CollectiblePhase.CollectedShotBlock or CollectiblePhase.CollectedShotBlockShot => CollectiblePhase.CollectedShotBlockShot,
        CollectiblePhase.CollectedEmpty or CollectiblePhase.ChozoOrbBurst or CollectiblePhase.ShotBlockReveal or
            CollectiblePhase.CollectedShotBlockReveal or CollectiblePhase.ShotBlockReconceal or
            CollectiblePhase.CollectedShotBlockEmpty or CollectiblePhase.CollectedShotBlockRespawn or
            CollectiblePhase.AwaitingMessage or CollectiblePhase.ResumeAfterMessage or CollectiblePhase.EmptyAwaitingDelete =>
            throw new InvalidOperationException($"Collectible {Kind} in {Phase} takes no touch or shot."),
        _ => throw new InvalidOperationException($"Undefined {nameof(CollectiblePhase)} {Phase}."),
    };
}

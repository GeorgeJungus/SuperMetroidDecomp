using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Escape;
using SuperMetroid.Core.Rooms.Backgrounds;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// Shared state behind Mother Brain's two enemies, the body and the brain.
/// Most of these values belong to neither enemy. A dedicated object therefore keeps both enemies' places in the room
/// separate while one owner serves the two.
/// </summary>
public sealed partial class MotherBrainEnemyState : SuperMetroid.Core.Enemies.BossBodies.IBossBodyShowing
{
    /// <summary>
    /// The enemy holding her body's place (#2558), which owns the encounter: its definition's damage is her contact damage,
    /// which her body's, brain's and neck's touches and her laser deal.
    /// </summary>
    public RoomEnemyOccupant BodyOccupant { get; }

    /// <summary>Her body, which owns the encounter and runs first.</summary>
    public RoomEnemyPlace Body => BodyOccupant.Place;

    /// <summary>Her head, the brain, which her room lists right after her body: her body's setup begins the encounter with it (#2298).</summary>
    public RoomEnemyPlace Head { get; }

    /// <summary>The contact regions that currently hurt Samus: the brain alone at room entry, all three from the ascent.</summary>
    public MotherBrainHitboxParts HitboxesEnabled { get; internal set; }
    /// <summary>The brain's independent action, selecting its custom head-only or head-and-neck draw setup.</summary>
    public MotherBrainBrainAction BrainAction { get; internal set; }

    /// <summary>
    /// The body phase's timer (<see cref="BossCountdown"/>): every timed body phase counts it down and moves on as
    /// it runs out.
    /// </summary>
    public BossCountdown PhaseTimer { get; } = new();

    /// <summary>
    /// Body-animation state written by private animation cues. The body AI reads this
    /// pose independently of the current frame, notably while waiting for the slow
    /// post-ascent uncrouch to publish <see cref="MotherBrainBodyPose.Standing"/>.
    /// </summary>
    public MotherBrainBodyPose Pose { get; internal set; }

    /// <summary>The colours the encounter has loaded over its sprites, her body layer and her room (#1512).</summary>
    internal MotherBrainColours Colours { get; } = new();

    /// <summary>
    /// Her brain's own animation (#641, #1600, #2317), separate from the head place, which shows her brain's hit area; it
    /// plays at her brain's draw.
    /// </summary>
    public MotherBrainBrainAnimation Brain { get; }

    /// <summary>
    /// The body enemy's animation and where it stands (#641, #1600), or null before its first animation, while her body
    /// shows her brain's hit area (#2220).
    /// </summary>
    internal AnimationPlayback<MotherBrainBodySegment>? BodyPlayback { get; set; }
    /// <summary>
    /// How far both neck angles turn each update the neck moves (<see cref="MotherBrainNeckTurnDefinitions"/>), forward or
    /// back as each angle's movement says.
    /// </summary>
    public RotationAngle NeckTurnPerUpdate { get; internal set; }
    /// <summary>How the lower neck moves: not at all, bobbing down and up, or a one-way lower or raise; reaching a limit changes it.</summary>
    public MotherBrainNeckMovement LowerNeckMovement { get; internal set; }
    /// <summary>How the upper neck moves; it moves after the lower neck, so a raise targets the lower neck's newly updated angle.</summary>
    public MotherBrainNeckMovement UpperNeckMovement { get; internal set; }

    /// <summary>How far her final death's fade of her body has come.</summary>
    public MotherBrainFadeProgress DeathBodyFade { get; } = new(MotherBrainFadeDefinitions.DeathBody);

    /// <summary>How far her corpse's greying has come.</summary>
    public MotherBrainFadeProgress CorpseGreying { get; } = new(MotherBrainFadeDefinitions.CorpseFade);

    /// <summary>Allows the head animation's mouth-drool generation, enabled during live combat and cleared by low-power/death transitions.</summary>
    public bool DroolGenerationEnabled { get; internal set; }
    /// <summary>Allows the head's small purple breath/dust producer, enabled after stretching and disabled for the drained corpse interval.</summary>
    public bool SmallPurpleBreathGenerationEnabled { get; internal set; }
}

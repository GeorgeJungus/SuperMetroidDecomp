using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Fx;

/// <summary>
/// The colour effects a room, or a frontend screen, runs (#1554): its glows, flashes, fades and Samus's heat shimmer,
/// each a <see cref="RoomColourEffect"/> that keeps its own step, countdown, colours and condition.
/// </summary>
/// <remarks>
/// <para>
/// A room's pictures load in their standard colours, but many rooms immediately animate some of them with the effects the
/// room's effect starts. Landing Site is one of them: its lightning flashes the scrolling-sky horizon's colours.
/// </para>
/// <para>
/// The effects take their turns in the order they started (<see cref="effects"/>), which Samus's heat shimmer
/// (<see cref="ColourEffectId.SamusInHeat"/>) observes. Any number of effects run at once.
/// </para>
/// </remarks>
public sealed partial class ColourEffectSystem : IGameplayShadingSource
{
    /// <summary>
    /// The running effects, in turn order: the order they started (#1592, #1598), an effect that starts joining after every
    /// running effect. The order is observable through Samus's heat shimmer: started first in every heated room, it takes
    /// its turn before the room's heat glow that publishes the heat phase, so the shimmer, which restarts her suit's pulse
    /// on that phase, follows a new phase one update late. The effects whose turns gameplay observes, the heat shimmer
    /// that burns Samus, the heat glow that paces it and the beacon that sounds, are all started by the room's effect as
    /// the room loads and run until the room ends.
    /// </summary>
    internal readonly List<RoomColourEffect> effects = [];
    /// <summary>
    /// The effects whose animations ran to their end (#1597), in the order they settled: each keeps its final frame on its
    /// colours, without taking a turn, until an effect showing the same colours settles after it or the room ends.
    /// </summary>
    private readonly List<RoomColourEffect> settled = [];

    /// <summary>
    /// Starts an effect outside the room's effect during gameplay: Samus's load appearance, a background statue's grey-out
    /// or the escape's flashes. It must start: the start is rejected loudly when it does not. A frontend screen starts its
    /// effects with <c>StartScreen</c>, and an effect an enemy shows starts with that enemy
    /// (<see cref="StartShownOn"/>).
    /// </summary>
    /// <exception cref="InvalidOperationException">The effect did not start: its start skips it, or an enemy shows it.</exception>
    public void Start(
        ColourEffectId effect,
        SuperMetroid.Core.Progression.SamusEquipmentFlags equippedItems,
        bool areaMiniBossDefeated = false)
    {
        if (!TryStart(effect, equippedItems, areaMiniBossDefeated, ColourEffectTarget.OfGameplay(effect)))
            throw new InvalidOperationException($"Colour effect {effect} could not start.");
    }

    /// <summary>
    /// Starts an effect whose frames <paramref name="enemy"/> shows on its draws (#2288): a sprite statue's grey-out, handed
    /// the statue it greys, as the gunship's glow is handed the gunship (#1783). It must start: the start is rejected loudly
    /// when it does not.
    /// </summary>
    /// <exception cref="InvalidOperationException">The effect did not start: its start skips it, or no enemy shows it.</exception>
    internal void StartShownOn(ColourEffectId effect, IGlowingEnemy enemy, SamusEquipmentFlags equippedItems)
    {
        if (!TryStart(effect, equippedItems, areaMiniBossDefeated: false, new ColourEffectTarget.OnGlowingEnemy(enemy)))
            throw new InvalidOperationException($"Colour effect {effect} could not start.");
    }

    /// <summary>Starts <paramref name="effect"/> after the running effects, unless its start skips it.</summary>
    /// <param name="effect">The effect to start.</param>
    /// <param name="equippedItems">Samus's equipment, which selects suit-dependent animations.</param>
    /// <param name="areaMiniBossDefeated">Whether the area's mini-boss is dead.</param>
    /// <param name="target">What the effect shows its frames on (#2544), which accepts only an effect showing its colours.</param>
    /// <returns>Whether the effect started.</returns>
    /// <exception cref="InvalidOperationException">The effect names a start of no defined kind, or its target shows none of its colours.</exception>
    private bool TryStart(
        ColourEffectId effect,
        SuperMetroid.Core.Progression.SamusEquipmentFlags equippedItems,
        bool areaMiniBossDefeated,
        ColourEffectTarget target)
    {
        ColourEffectDefinition definition = ColourEffectAnimations.Definition(effect);
        if (definition.Start == ColourEffectStart.SkippedOnceAreaMiniBossIsDead && areaMiniBossDefeated)
            return false;
        ColourEffectId framesOf = FramesStartedBy[definition.Start](effect, equippedItems);

        effects.Add(new RoomColourEffect(effect, framesOf, target));
        return true;
    }

    /// <summary>
    /// The effect whose frames each start plays (#2553): its own, or for the heat shimmer the pulse of the same live suit
    /// Samus wears, in its frames, Gravity before Varia.
    /// </summary>
    private static IdentityTable<ColourEffectStart, Func<ColourEffectId, SuperMetroid.Core.Progression.SamusEquipmentFlags, ColourEffectId>> FramesStartedBy => field ??= new(
        new Dictionary<ColourEffectStart, Func<ColourEffectId, SuperMetroid.Core.Progression.SamusEquipmentFlags, ColourEffectId>>
        {
            [ColourEffectStart.Plain] = static (effect, _) => effect,
            [ColourEffectStart.ChoosesHeatAnimationForSuit] = static (_, equipped) =>
                ColourEffectHeatAnimations.Pulse(ColourEffectHeatAnimations.SuitFor(equipped)),
            [ColourEffectStart.SkippedOnceAreaMiniBossIsDead] = static (effect, _) => effect,
        });

    /// <summary>
    /// Lays the shade of each look the effects showing on the room's pictures show now over them (#1512, #1597, #2544), in
    /// the order <c>Shown</c> gives them: the settled effects' final frames, then the running effects' frames in turn
    /// order.
    /// </summary>
    public void ShadeGameplay(GameplayShadingBuilder frame)
    {
        Ensure.NotNull(frame);
        foreach (ShowingEffect showing in ShowingEffects())
        {
            if (showing.Effect.Target == ColourEffectTarget.RoomPictures)
                frame.Shade(GameplayPictures.Room, ColourEffectShades.Of(showing.Effect.Colours, showing.Frame));
        }
    }

    /// <summary>
    /// Each effect that shows a look now with the frame it shows, in the order the looks are laid (#1597, #1598): each settled
    /// effect's final frame in the order they settled, then each running effect's frame in turn order.
    /// </summary>
    private IEnumerable<ShowingEffect> ShowingEffects()
    {
        foreach (RoomColourEffect effect in settled)
        {
            if (effect.Frame is { } frame)
                yield return new ShowingEffect(effect, frame);
        }
        foreach (RoomColourEffect effect in effects)
        {
            if (!effect.Ended && effect.Frame is { } frame)
                yield return new ShowingEffect(effect, frame);
        }
    }

    /// <summary>An effect that shows a look now, with the frame it shows.</summary>
    /// <param name="Effect">The effect.</param>
    /// <param name="Frame">The frame it shows.</param>
    private readonly partial record struct ShowingEffect(RoomColourEffect Effect, ColourEffectFrame Frame);
}

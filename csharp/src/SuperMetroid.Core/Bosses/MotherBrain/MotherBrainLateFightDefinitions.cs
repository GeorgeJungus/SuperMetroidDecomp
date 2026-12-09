namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The waits, reaches and limits of Mother Brain's late fight (#2254): her rainbow beam, her revival and the Baby's last
/// attacks, her third phase's walks and recoils, and her third-phase death through the escape's start. Each wait is the
/// updates it lasts, its last being the update it runs out on (#2311).
/// </summary>
internal static partial class MotherBrainLateFightDefinitions
{
    /// <summary>The energy at or above which Samus can stand as the rainbow beam takes her.</summary>
    internal const int SamusStandsInBeamHealth = 700;

    /// <summary>The energy below which Samus, after a rainbow beam, is finished off.</summary>
    internal const int FinishOffSamusHealth = 400;

    /// <summary>The updates she idles, exploding, at the back of the room as she dies.</summary>
    internal const int IdleExplodingUpdates = 129;

    /// <summary>Where she stumbles to, in the middle of the room, as she dies.</summary>
    internal const int DyingStumbleX = 96;

    /// <summary>The updates before her dying brain's effects stop.</summary>
    internal const int BeforeBrainEffectsStopUpdates = 33;

    /// <summary>The updates each step of her dying body's fade lasts.</summary>
    internal const int BodyFadeStepUpdates = 17;

    /// <summary>The updates of her last few explosions after her body is gone.</summary>
    internal const int FinalExplosionsUpdates = 17;

    /// <summary>The updates the room shakes as her severed brain lands.</summary>
    internal const int BrainLandingShakeUpdates = 20;

    /// <summary>The updates her landed brain settles, from the update after it lands, before she lies still to grey.</summary>
    internal const int BrainSettlesUpdates = 6;

    /// <summary>The updates before her corpse turns grey.</summary>
    internal const int BeforeCorpseGreyUpdates = 33;

    /// <summary>The updates her grey corpse tips over.</summary>
    internal const int CorpseTipsOverUpdates = 257;

    /// <summary>
    /// Where each dust cloud of her rotting corpse shows from her brain before its random spread to the right: sixteen
    /// pixels left of it and sixteen below.
    /// </summary>
    internal static readonly Offset16<RoomPixels> CorpseDustFromBrain = new(-16, 16);

    /// <summary>The updates of the pause before the escape, once her corpse has rotted away.</summary>
    internal const int BeforeEscapeUpdates = 21;

    /// <summary>The updates the room holds, from the update after the brain is parked, before the escape starts.</summary>
    internal const int HoldBeforeEscapeUpdates = 7;

    /// <summary>
    /// The updates the escape's start waits, the first being the hold's last, before its music, quake, red flashing and
    /// text start.
    /// </summary>
    internal const int EscapeStartUpdates = 2;

    /// <summary>The updates before the escape's subtitle or text starts.</summary>
    internal const int EscapeTextDelayUpdates = 33;

    /// <summary>The updates the escape door's dust bursts before the escape timer starts.</summary>
    internal const int EscapeDoorCountdownUpdates = 33;
}

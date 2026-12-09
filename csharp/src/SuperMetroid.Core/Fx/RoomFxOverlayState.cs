using System.Diagnostics.CodeAnalysis;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.Doors;
using SuperMetroid.Core.Earthquakes;

namespace SuperMetroid.Core.Fx;

/// <summary>
/// Game-owned room effect the room's effect selection shows for the door Samus entered by.
/// </summary>
/// <remarks>
/// The room's liquid has a level, a target level it moves toward, a speed and a wait before it moves. The room effect's
/// load gives them, and a room with no effect has neither level nor target. Room objects and enemies then move the liquid
/// with its own operations (<c>SetLiquidLevel</c>, <c>SetLiquidSpeed</c>, <c>MoveLiquidAfter</c>,
/// <c>MoveLiquidTo</c>, <c>EndLiquidWaitNextUpdate</c>, <c>HaltLiquid</c>), whatever the effect
/// shows on its overlay; the liquid's motion acts on them on its next pass.
/// The overlay effects are lava, acid, water, spores, Landing Site rain, and Climb fog.
/// </remarks>
public sealed partial class RoomFxOverlayState : IGameplayShadingSource
{
    /// <summary>
    /// The loop of the effect's own block animation (lava, acid, rain or spores), selecting the frame its pictures show, or
    /// null for an effect that shows none (<see cref="BlockAnimationLoops.OnEffectOverlay"/>).
    /// </summary>
    private readonly SuperMetroid.Core.Animation.AnimationPlayer<BlockAnimation, ArtworkFrame, SuperMetroid.Core.Animation.NoAnimationCue>? effectOverlayAnimation;

    /// <summary>
    /// The room's Fireflea darkness, which its Fireflea effect starts as the room loads and which lasts as long as the
    /// room; null when the room's effect is not Fireflea darkness (#2053).
    /// </summary>
    public FirefleaFxState? Fireflea { get; internal set; }

    /// <summary>
    /// The tint the last effect loaded selected for the effect overlay's blend colours (#1512), or null while no effect
    /// has loaded one and the colours stay the tileset's.
    /// </summary>
    internal RoomEffectTint? Tint { get; set; }
    /// <summary>
    /// Rain, fog, and spores texture drift, its fractions kept between updates. Its whole pixels shift the effect overlay's
    /// scroll before the next velocity step.
    /// </summary>
    private TextureDrift drift;
    /// <summary>
    /// Rain's sideways texture drift each frame, the wind chosen from the random number when the room loads; it only
    /// blows across. The fall is <see cref="RainFall"/>.
    /// </summary>
    private readonly PixelVelocity<OverlayPixels> rainWind;
    /// <summary>Previous camera point, used to make rain follow camera movement.</summary>
    private Position16<RoomPixels> previousCamera;
    /// <summary>
    /// Water's effect overlay surface drift, its fraction kept between updates, whose whole pixels offset the surface
    /// texture. It only moves across.
    /// </summary>
    private TextureDrift waterDrift;
    /// <summary>Where water's surface wave on the effect overlay stands in its cycle.</summary>
    private WaveCycle waterOverlayWave;
    /// <summary>Where water's optional sideways background wave stands in its cycle.</summary>
    private WaveCycle waterBackgroundWave;
    /// <summary>
    /// The screen line of the liquid's surface below the camera's top, negative for a surface above the screen, used to
    /// clip the effect plane; null while the liquid has no surface or none has been placed on the screen yet.
    /// </summary>
    private int? waterSurfaceScreenY;
    /// <summary>
    /// The screen line the liquid was last placed on the screen at (<c>RoomFxOverlayRenderSnapshot.LiquidSurfaceLine</c>),
    /// or null while it is not placed: none has been, or the liquid had no surface within the room then.
    /// </summary>
    private int? liquidSurfaceLine;
    /// <summary>Where lava's or acid's heat haze stands in its cycle.</summary>
    private WaveCycle lavaAcidHaze;
    /// <summary>
    /// Where the liquid's motion stands (<see cref="LiquidMotion"/>, #2560): a room's liquid begins moving on its second
    /// motion pass after the room loads, and each pass from then moves the lava, acid or water before the update draws its
    /// random number, until an enemy ends the motion directly, which stops its per-frame updates until the next room load.
    /// </summary>
    internal LiquidMotion Motion { get; set; } = LiquidMotion.AwaitingFirstPass;

    /// <summary>The kind of effect the room shows.</summary>
    public RoomFxType Type { get; internal set; }

    /// <summary>
    /// The effect overlay's live scroll: an atmosphere's across and down; a liquid's across only, as its surface line
    /// places it down (#1706).
    /// </summary>
    internal Position16<OverlayPixels> Scroll { get; set; }

    /// <summary>Whether the room's effect shows its pictures on the effect overlay over the gameplay area.</summary>
    internal bool IsRenderable => ShowsOnOverlay(Type);

    /// <summary>Whether a room of effect <paramref name="type"/> shows the effect's liquid or atmosphere on the effect overlay.</summary>
    public static bool ShowsOnOverlay(RoomFxType type) => RoomFxTypes.Of(type).Overlay != RoomFxOverlayMotion.None;

    /// <summary>
    /// The live liquid surface's room line after rising and tide processing, or null while the liquid has no surface
    /// (#1546). A tide can carry the surface above the room's top, to a negative line, where the room shows no liquid.
    /// </summary>
    public int? Surface => liveSurface?.Line;

    /// <summary>
    /// The live liquid surface while the liquid has one (<see cref="Surface"/>): published by the room's load, each liquid
    /// motion pass and each viewport priming, and moved in place while the liquid keeps a surface, so a reader that took it
    /// reads the surface as it moves.
    /// </summary>
    private RoomLiquidSurfaceLine? liveSurface;

    /// <summary>Finds the live liquid surface (<see cref="liveSurface"/>), which a liquid without a surface does not have.</summary>
    /// <param name="surface">The live surface, found when the liquid has one.</param>
    internal bool TryLiveSurface([NotNullWhen(true)] out RoomLiquidSurfaceLine? surface)
    {
        surface = liveSurface;
        return surface is not null;
    }

    /// <summary>
    /// The liquid the room effect fills the room with, as room objects have since changed it, or null for an effect with no
    /// liquid (#1695).
    /// </summary>
    public RoomLiquid? Liquid { get; internal set; }

    /// <summary>
    /// True for the liquids whose surface motion step moves the surface: lava and
    /// acid and water. That motion belongs to the liquid's motion pass.
    /// </summary>
    public bool HasMovingLiquid => RoomFxTypes.ShowsLiquid(Type);

    /// <summary>
    /// Passes the effect's own block animation (lava, acid, rain or spores) once, selecting the frame its pictures show: the
    /// cartridge's animated tiles object of the effect, which its animated tiles handler steps with the room's others,
    /// during a door's transition as in play (#3037).
    /// </summary>
    internal void StepAnimation(ArtworkFrameSelections frames)
    {
        Ensure.NotNull(frames);
        if (effectOverlayAnimation is not null)
            BlockAnimationLoops.Pass(effectOverlayAnimation, frames);
    }

    /// <summary>
    /// Runs the effect's overlay display for one update of a door's transition (#3047): where the cartridge's HDMA objects
    /// run, through the room left's waits and fade out until the door's header deletes them, and through the room entered's
    /// updates from its animated tiles' step on. The overlay of a Fireflea room, or of an effect that shows none, has
    /// nothing placed there; while time is frozen nothing moves.
    /// </summary>
    /// <param name="camera">The camera the overlay is placed against.</param>
    /// <param name="timeIsFrozen">Whether time is frozen.</param>
    internal void StepDisplayDuringDoor(Position16<RoomPixels> camera, bool timeIsFrozen)
    {
        if (Fireflea is not null || !IsRenderable || timeIsFrozen)
            return;
        StepOverlayDisplay(camera);
    }

    /// <summary>
    /// The cartridge's HDMA objects of the effect, for one update: the liquid placed on the screen from its surface with its
    /// waves or haze, or the rain's, spores' or fog's scroll moved on.
    /// </summary>
    private void StepOverlayDisplay(Position16<RoomPixels> camera)
    {
        if (Motion.IsStopped && HasMovingLiquid)
            return;

        if (RoomFxTypes.IsLavaOrAcid(Type))
        {
            StepLavaAcid(camera);
            return;
        }

        if (RoomFxTypes.UsesWater(Type))
        {
            StepWater(camera);
            return;
        }

        if (RoomFxTypes.Of(Type).Overlay == RoomFxOverlayMotion.Rain)
        {
            Offset16<OverlayPixels> cameraDelta = previousCamera.AsOverlayScroll() - camera.AsOverlayScroll();
            Scroll = Position16<OverlayPixels>.Zero + cameraDelta + drift.Whole;
            drift += rainWind;
            drift += RainFall;
            previousCamera = camera;
            return;
        }

        if (RoomFxTypes.Of(Type).Overlay == RoomFxOverlayMotion.Spores)
        {
            // Spores sample each signed running sum before adding its velocity.
            // Unlike rain, spores are anchored to the current camera, not its delta.
            Scroll = camera.AsOverlayScroll() + drift.Whole;
            drift += SporesRise;
            return;
        }

        // Fog anchors to the foreground; its texture drifts right as it rises.
        Scroll = camera.AsOverlayScroll() + drift.Whole;
        drift += FogDrift;
    }

    /// <summary>
    /// The surface's screen line below <paramref name="camera"/>'s top, negative for a surface above the screen, or null
    /// without a surface: the surface's room line less the camera's, a camera above the room's top lying on a negative line.
    /// </summary>
    private int? SurfaceScreenLine(Position16<RoomPixels> camera) =>
        Surface is int line ? line - (camera - Position16<RoomPixels>.Zero).Y : null;

    /// <summary>
    /// Places the liquid on the screen below <paramref name="camera"/> (#1706): its surface's screen line, which the effect
    /// overlay shows the liquid from while the surface lies within the room, and the overlay's horizontal scroll, the
    /// camera's moved by <paramref name="surfaceDrift"/>. A liquid scrolls only across: its surface line places it down.
    /// </summary>
    private void PlaceLiquid(Position16<RoomPixels> camera, Offset16<OverlayPixels> surfaceDrift)
    {
        waterSurfaceScreenY = SurfaceScreenLine(camera);
        // A surface above the room's top is a negative room line, which shows no surface.
        liquidSurfaceLine = Surface is >= 0 ? waterSurfaceScreenY : null;
        Scroll = (camera.AsOverlayScroll() + surfaceDrift).WithY(0);
    }

    /// <summary>
    /// Lays the shade of the tint the last effect selected over the room effect's pictures and over the HUD's
    /// (#1512), each group pre-coloured in it on its own sheet (#1731).
    /// </summary>
    public void ShadeGameplay(GameplayShadingBuilder frame)
    {
        Ensure.NotNull(frame);
        if (Tint is not { } tint)
            return;
        frame.Shade(GameplayPictures.FxOverlay, RoomEffectTintShading.Of(tint));
        frame.Shade(GameplayPictures.Hud, RoomEffectTintShading.Of(tint));
    }

    /// <summary>
    /// Places the water on the screen where its motion pass (<c>AdvanceLiquidMotion(SharedGameState, bool)</c>) left
    /// its surface and runs both circular wave clocks.
    /// </summary>
    private void StepWater(Position16<RoomPixels> camera)
    {
        PlaceLiquid(camera, waterDrift.Whole);

        waterOverlayWave = waterOverlayWave.Advanced(WaterWaveDefinitions.OverlayWavePhaseDuration,
            WaterWaveDefinitions.SurfaceWaveform.Length);

        if (Liquid is RoomWater { SurfaceDrift: true })
            waterDrift += WaterSurfaceDrift;

        if (!RunsWaterBackgroundWave)
            return;
        waterBackgroundWave = waterBackgroundWave.Advanced(WaterWaveDefinitions.BackgroundWavePhaseDuration,
            WaterWaveDefinitions.BackgroundWaveform.Length);
    }

    /// <summary>
    /// Whether the effect runs the water's background wave: a water effect whose water has one. The Tourian entrance
    /// statue's FX starts only the water surface's motion; its second motion moves the statue vertically instead of
    /// installing the ordinary background X wave.
    /// </summary>
    private bool RunsWaterBackgroundWave => RoomFxTypes.Of(Type).WavesBackground && Liquid is RoomWater { BackgroundWave: true };

    /// <summary>
    /// Runs the visible outputs of the lava/acid effect and its heat haze. The liquid surface its motion pass
    /// (<c>AdvanceLiquidMotion(SharedGameState, bool)</c>) left and the effect overlay follow the room camera,
    /// while the heat haze moves on through its cycle at its own cadence.
    /// </summary>
    private void StepLavaAcid(Position16<RoomPixels> camera)
    {
        // Lava and acid lie on the screen from their surface line as water does, the strip's surface row on that line.
        PlaceLiquid(camera, Offset16<OverlayPixels>.Zero);

        if (Liquid is not RoomLavaOrAcid { Haze: HeatHazeDirection.Horizontal or HeatHazeDirection.Vertical })
            return;
        lavaAcidHaze = lavaAcidHaze.Advanced(HazePhaseDuration, LavaAcidWaveDefinitions.HazePhaseCount);
    }

    /// <summary>
    /// How long each phase of lava's or acid's heat haze lasts: the vertical haze's for a vertical haze, else the
    /// horizontal one's, which also starts the clock of a liquid with no haze.
    /// </summary>
    private int HazePhaseDuration => Liquid is RoomLavaOrAcid { Haze: HeatHazeDirection.Vertical }
        ? LavaAcidWaveDefinitions.VerticalWavePhaseDuration
        : LavaAcidWaveDefinitions.HorizontalWavePhaseDuration;

    /// <summary>Rain's texture fall each frame (<see cref="AtmosphereDriftDefinitions.RainFallSpeed"/>).</summary>
    private static readonly PixelVelocity<OverlayPixels> RainFall =
        new(SignedEightEight.Zero, -AtmosphereDriftDefinitions.RainFallSpeed);

    /// <summary>The spores' texture rise each frame (<see cref="AtmosphereDriftDefinitions.SporesRiseSpeed"/>).</summary>
    private static readonly PixelVelocity<OverlayPixels> SporesRise =
        new(SignedEightEight.Zero, -AtmosphereDriftDefinitions.SporesRiseSpeed);

    /// <summary>
    /// The fog's texture drift each frame: right by <see cref="AtmosphereDriftDefinitions.FogDriftSpeed"/> as it rises by
    /// <see cref="AtmosphereDriftDefinitions.FogRiseSpeed"/>.
    /// </summary>
    private static readonly PixelVelocity<OverlayPixels> FogDrift =
        new(AtmosphereDriftDefinitions.FogDriftSpeed, -AtmosphereDriftDefinitions.FogRiseSpeed);

    /// <summary>Water's surface drift each frame while its water's <see cref="RoomWater.SurfaceDrift"/> is set.</summary>
    private static readonly PixelVelocity<OverlayPixels> WaterSurfaceDrift =
        new(WaterWaveDefinitions.SurfaceDriftSpeed, SignedEightEight.Zero);
}

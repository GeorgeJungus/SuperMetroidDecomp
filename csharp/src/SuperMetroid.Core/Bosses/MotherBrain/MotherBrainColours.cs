using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The colours Mother Brain's encounter shows (#1512, #1544, #1597), each owner's its own: her own sprites (her brain, her
/// neck and her attacks), her body layer, the Baby, her glass shards and tube projectiles, and her room. Each shows the
/// current step of each effect her fight has reached, in the fixed order the fight reaches them: her fake death's fade,
/// her ascent's attack colours, her beam's colours, the Baby's drain to grey, her revival, her health and her death's
/// fade over her body; her room's grey and then its lights over her room; the Baby's arrival and then its fade over the
/// Baby. A later effect shows over the earlier ones where it colours the same part of her.
/// </summary>
internal sealed partial class MotherBrainColours : IGameplayShadingSource
{
    /// <summary>
    /// The image each fade layer last showed (<see cref="MotherBrainFadeLayer"/>): her brain's fake-death fade or its
    /// revival, the Baby's drain of her body, her revival, her death's fade, her corpse's fade, her room's lights
    /// recovering and the Baby's fade; a layer no fade has reached yet shows none.
    /// </summary>
    private readonly Dictionary<MotherBrainFadeLayer, MotherBrainFadeImage> fades = [];

    /// <summary>Her beam's colours over her whole body: a rainbow phase or the colours it restores, or null before any.</summary>
    private PictureShade? beam;

    /// <summary>The health band her whole body shows, or null before her revival enables it.</summary>
    private MotherBrainHealthBand? healthBand;

    /// <summary>Her room's flash step, or its steady grey once the flash stops, or null before the fake death.</summary>
    private PictureShade? roomGrey;

    /// <summary>Whether her room's lights have gone out as the Baby dies; their recovery shows over it.</summary>
    private bool lightsOut;

    /// <summary>The shading her body layer shows: her whole body's colouring.</summary>
    internal PictureShading BodyLayerShading => OverBody(PictureShading.Standard);

    /// <summary>The shading her fight lays over her room's pictures: its grey, then its lights.</summary>
    internal PictureShading RoomShading
    {
        get
        {
            PictureShading shading = PictureShading.Standard;
            if (roomGrey is { } grey)
                shading = shading.With(grey);
            if (Shown(MotherBrainFadeLayer.RoomLights) is { } recovering)
                return shading.With(MotherBrainShades.Fade(recovering));
            return lightsOut ? shading.With(MotherBrainShades.LightsOut) : shading;
        }
    }

    /// <summary>The image <paramref name="layer"/> last showed, or null before any of its fades reached it.</summary>
    private MotherBrainFadeImage? Shown(MotherBrainFadeLayer layer) => fades.TryGetValue(layer, out MotherBrainFadeImage image) ? image : null;

    /// <summary>
    /// <paramref name="under"/> with her whole body's colouring over it: her beam's colours, the drain over the rainbow it
    /// ran out on, her revival over the drain's grey, her health and her death's fade, each where it has started.
    /// </summary>
    private PictureShading OverBody(PictureShading under)
    {
        PictureShading shading = under;
        if (beam is { } colours)
            shading = shading.With(colours);
        if (Shown(MotherBrainFadeLayer.BodyDrain) is { } drained)
            shading = shading.With(MotherBrainShades.Fade(drained));
        if (Shown(MotherBrainFadeLayer.BodyRevival) is { } revived)
            shading = shading.With(MotherBrainShades.Fade(revived));
        if (healthBand is { } band)
            shading = shading.With(MotherBrainShades.Health(band));
        return Shown(MotherBrainFadeLayer.BodyDeath) is { } dying ? shading.With(MotherBrainShades.Fade(dying)) : shading;
    }

    /// <inheritdoc />
    public void ShadeGameplay(GameplayShadingBuilder frame)
    {
        Ensure.NotNull(frame);
        foreach (PictureShade shade in BodyLayerShading.Shades)
            frame.Shade(GameplayPictures.BossBody, shade);
        foreach (PictureShade shade in RoomShading.Shades)
            frame.Shade(GameplayPictures.Room, shade);
    }
}

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// What a gameplay blend looks like (#1407, #1514): Fireflea's darkness (<c>FirefleaDarknessBlend</c>), Phantoon's
/// translucent body (<c>PhantoonTranslucenceBlend</c>), a room effect lying behind the room
/// (<c>EffectBehindRoomBlend</c>), or the X-ray's dimming outside its cone (<c>XrayDimmingBlend</c>). Each
/// describes the effect it shows; the backend draws it.
/// </summary>
public abstract partial record GameplayBlend
{
}

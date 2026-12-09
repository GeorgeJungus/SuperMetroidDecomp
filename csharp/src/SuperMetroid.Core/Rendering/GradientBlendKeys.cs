namespace SuperMetroid.Core.Rendering;

/// <summary>
/// The written key of each <see cref="GradientBlend"/> (#2520), written out so renaming a member never changes a name
/// the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class GradientBlendKeys
{
    /// <summary>Each GradientBlend member's written key.</summary>
    internal static WrittenKeys<GradientBlend> Written { get; } = new(new Dictionary<GradientBlend, string>
    {
        [GradientBlend.DarkensFloorAndBackdrop] = "DarkensFloorAndBackdrop",
        [GradientBlend.BrightensFloorBackdropAndSprites] = "BrightensFloorBackdropAndSprites",
    });
}

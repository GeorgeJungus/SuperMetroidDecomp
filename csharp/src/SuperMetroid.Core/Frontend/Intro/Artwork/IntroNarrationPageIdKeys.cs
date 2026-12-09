namespace SuperMetroid.Core.Frontend.Intro.Artwork;

/// <summary>
/// The written key of each <see cref="IntroNarrationPageId"/> (#2520), written out so renaming a member never changes
/// a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class IntroNarrationPageIdKeys
{
    /// <summary>Each IntroNarrationPageId member's written key.</summary>
    internal static WrittenKeys<IntroNarrationPageId> Written { get; } = new(new Dictionary<IntroNarrationPageId, string>
    {
        [IntroNarrationPageId.ZebesBattle] = "ZebesBattle",
        [IntroNarrationPageId.HatchedLarva] = "HatchedLarva",
        [IntroNarrationPageId.DeliveryToCeres] = "DeliveryToCeres",
        [IntroNarrationPageId.ScientistsFindings] = "ScientistsFindings",
        [IntroNarrationPageId.DistressSignal] = "DistressSignal",
        [IntroNarrationPageId.CeresUnderAttack] = "CeresUnderAttack",
    });
}

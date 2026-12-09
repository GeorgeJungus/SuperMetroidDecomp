namespace SuperMetroid.Core.Progression;

/// <summary>Queries over Samus's equipment and beam flags.</summary>
public static partial class SamusEquipmentFlagExtensions
{
    /// <summary>Tests whether an item set contains at least one requested equipment flag.</summary>
    /// <param name="items">Collected or equipped items.</param>
    /// <param name="flags">One or more items to test.</param>
    /// <returns><see langword="true"/> when the two sets hold an item in common.</returns>
    public static bool HasAny(this SamusEquipmentFlags items, SamusEquipmentFlags flags) => (items & flags) != SamusEquipmentFlags.None;
}

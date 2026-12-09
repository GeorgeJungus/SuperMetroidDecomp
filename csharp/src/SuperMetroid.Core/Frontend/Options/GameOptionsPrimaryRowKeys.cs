namespace SuperMetroid.Core.Frontend.Options;

/// <summary>
/// The written key of each <see cref="GameOptionsPrimaryRow"/> (#2520, #2565), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class GameOptionsPrimaryRowKeys
{
    /// <summary>Each GameOptionsPrimaryRow member's written key.</summary>
    internal static WrittenKeys<GameOptionsPrimaryRow> Written { get; } = new(new Dictionary<GameOptionsPrimaryRow, string>
    {
        [GameOptionsPrimaryRow.StartGame] = "StartGame",
        [GameOptionsPrimaryRow.EnglishText] = "EnglishText",
        [GameOptionsPrimaryRow.JapaneseText] = "JapaneseText",
        [GameOptionsPrimaryRow.ControllerSettings] = "ControllerSettings",
        [GameOptionsPrimaryRow.SpecialSettings] = "SpecialSettings",
    });
}

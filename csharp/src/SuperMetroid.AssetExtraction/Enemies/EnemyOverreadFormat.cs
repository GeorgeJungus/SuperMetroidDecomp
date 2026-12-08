namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Defines the installed enemy overread file (#1500).</summary>
internal static partial class EnemyOverreadFormat
{
    /// <summary>
    /// Supported enemy overread schema revision; revision one held Magdollite's apex growth and the falling spark's
    /// unauthored launch, and revision two keys Magdollite's apex growth by the enemy place an arm occupies (#1961);
    /// revision three states the falling spark's drift as one amount of pixels (#2555).
    /// </summary>
    internal const int Version = 3;
}

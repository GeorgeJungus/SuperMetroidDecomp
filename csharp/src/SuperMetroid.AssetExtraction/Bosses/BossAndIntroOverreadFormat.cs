namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Defines the installed boss and intro overread file.</summary>
internal static partial class BossAndIntroOverreadFormat
{
    /// <summary>
    /// Supported schema revision. Revision one held Kraid's, Crocomire's and the egg shell's decoded reads (#1500); revision
    /// two names Crocomire's for the volley's last shot (#2464); revision three states each egg-shell fall step as one amount of
    /// pixels (#2555).
    /// </summary>
    internal const int Version = 3;
}

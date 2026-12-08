namespace SuperMetroid.Core.Frontend.Artwork;

/// <summary>
/// The screens' content as the game reads it from the installation, with the identity of the files it was read from.
/// </summary>
public sealed partial record InstalledScreenContent : ScreenContent
{
    /// <summary>Uppercase SHA-256 identity of length-framed map rules, station masks, and installed presentation resources in fixed order; an edit in place changes the identity.</summary>
    public required string ContentIdentity { get; init; }
}

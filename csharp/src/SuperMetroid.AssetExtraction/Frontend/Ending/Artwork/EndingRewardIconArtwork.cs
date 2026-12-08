using System.Text.Json;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>
/// The installed post-credits reward icon (#1409): its full 128x128 Mode 7 map, unlike the repeated half-map of the earlier
/// atmospheric scenes, and how many Mode 7 characters its artwork holds. The installed reward icon sheet pictures the
/// characters; their pixels belong to the import pipeline that reads the installed artwork.
/// </summary>
public partial class EndingRewardIconArtwork
{
    /// <summary>Retains the validated full map and the installed characters' count.</summary>
    /// <param name="map">The row-ordered tile indices of the full 128x128 map.</param>
    /// <param name="characterCount">The installed Mode 7 characters.</param>
    internal EndingRewardIconArtwork(byte[] map, int characterCount)
    {
        Map = map;
        CharacterCount = characterCount;
    }

    /// <summary>The 16384 row-ordered tile indices the sixteen reward-chunk loads lay out.</summary>
    public ReadOnlyMemory<byte> Map { get; }

    /// <summary>The installed Mode 7 characters.</summary>
    public int CharacterCount { get; }
}

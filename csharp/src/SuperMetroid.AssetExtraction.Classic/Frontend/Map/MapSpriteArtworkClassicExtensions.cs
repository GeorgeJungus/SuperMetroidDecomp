using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="MapSpriteArtwork"/> only the classic game's installation uses.</summary>
public static partial class MapSpriteArtworkClassicExtensions
{
    extension(MapSpriteArtwork)
    {
        /// <summary>The map sprite sheet's frames, one per named role.</summary>
        public static IEnumerable<string> SheetFrames => MapSpriteArtwork.FrameNames.Select(frame => frame.Name);
    }
}

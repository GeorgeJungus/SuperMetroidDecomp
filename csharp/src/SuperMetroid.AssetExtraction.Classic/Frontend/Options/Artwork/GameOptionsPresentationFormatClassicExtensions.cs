using SuperMetroid.Core.Frontend.Options;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Options.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Options.Artwork;

/// <summary>The members of <see cref="GameOptionsPresentationFormat"/> only the classic game's installation uses.</summary>
public static partial class GameOptionsPresentationFormatClassicExtensions
{
    extension(GameOptionsPresentationFormat)
    {
        /// <summary>Every frame of the options sheet: each page's heading, then each of the missile's pictures.</summary>
        public static IEnumerable<string> SheetFrames =>
            GameOptionsPresentationFormat.MenuPages.Select(GameOptionsNames.HeadingSpriteName).Concat(MenuMissileFrames.Names);
    }
}

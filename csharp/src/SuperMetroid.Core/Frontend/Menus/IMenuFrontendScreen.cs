using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Frontend.Menus;

/// <summary>
/// A menu screen drawn from its part of the installed screen content and the installed sprite sheets (#1392, #2203): it rebinds the content
/// when it changes and the sheets with every binding.
/// </summary>
internal interface IMenuFrontendScreen : IFrontendScreen
{
}

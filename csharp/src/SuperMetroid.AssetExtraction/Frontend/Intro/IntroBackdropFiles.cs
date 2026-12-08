using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>
/// Installs the opening backdrops (#1544) in the opening cinematic's artwork: the solid colour the narration and the Ceres
/// scenes show where nothing is drawn, as one JSON document a player edits in place. The import takes each backdrop from
/// the first colour of the scene's own colours when it extracts them; the game reads these colours and neither palette
/// document, which only the import reads to pre-colour the opening's sheets.
/// </summary>
public static partial class IntroBackdropFiles
{
    /// <summary>The installed document's file name.</summary>
    public const string FileName = "intro-backdrops.json";

    /// <summary>Revision 2 of the backdrop document, the only revision the reader accepts: 2 writes each colour as <c>#rrggbb</c> (#2564).</summary>
    public const int Version = 2;

    /// <summary>The backdrops the scenes' extracted colours show: the first colour of each.</summary>
    /// <param name="opening">The opening narration's extracted colours, whose first background colour is its backdrop.</param>
    /// <param name="flight">The Ceres flight's extracted colours, whose first colour is its backdrop.</param>
    internal static IntroBackdrops Decode(IntroCinematicPalette opening, CeresFlightPalette flight)
    {
        Ensure.NotNull(opening);
        Ensure.NotNull(flight);
        return new IntroBackdrops(opening.Backdrop, flight.Backdrop);
    }
}

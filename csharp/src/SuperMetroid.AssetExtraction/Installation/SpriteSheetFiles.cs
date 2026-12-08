using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Frontend.Ending;
using SuperMetroid.Core.Frontend.Title;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Frontend.Ending;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Frontend.CeresCinematics;

namespace SuperMetroid.AssetExtraction.Installation;

/// <summary>
/// Installs the pre-coloured sprite sheets (#1392, #1635): for each sheet its frame manifest, which the sheet catalog names
/// (#1693), its pictures held in the installation's picture store (<see cref="PictureStoreFiles"/>). A player edits the
/// installed files in place.
/// </summary>
public static partial class SpriteSheetFiles
{
    /// <summary>The Ceres floor's shots in the order the floor sheet holds them (#2567).</summary>
    internal static readonly IReadOnlyList<CeresFloorShot> CeresFloorShotOrder = Ensure.EveryMemberOnce<CeresFloorShot>(
    [
        CeresFloorShot.FlightFront,
        CeresFloorShot.FlightRear,
        CeresFloorShot.Station,
        CeresFloorShot.Explosion,
        CeresFloorShot.ZebesApproach,
    ]);

    /// <summary>
    /// Composes every sheet as the installation holds it, in the sheets' own order: what the picture store writes
    /// (<see cref="PictureStoreFiles"/>, #1635) and the Godot game's pictures are cut from.
    /// </summary>
    /// <param name="cartridge">The cartridge's decoded parts, and the cartridge for frames no installed artwork holds and for the ending's colours (#1544).</param>
    internal static NamedInstalledSheet[] Compose(DecodedCartridge cartridge)
    {
        Ensure.NotNull(cartridge);
        ISnesAddressSpace bus = cartridge.Cartridge;
        // The ending's colours and the escape timer's sheet read the cartridge bus, so they are read on this thread; every
        // other sheet composes from the installed sources and those colours in parallel (#1530), each into its own place,
        // so the order stays the sheets' own.
        var sources = new SpriteSheetSourceCatalog(cartridge, EndingPaletteImport.Read(bus));
        IReadOnlyList<SpriteSheetId> sheets = SpriteSheetDefinitions.Sheets;
        // Each place holds its sheet's name with its composition.
        var composed = new NamedComposedSheet[sheets.Count];
        InstallationWork.For(0, sheets.Count, index =>
        {
            SpriteSheetId sheet = sheets[index];
            if (sheet != SpriteSheetId.EscapeTimer)
                composed[index] = new NamedComposedSheet(SpriteSheetDefinitions.FileNames[sheet], sources.Compose(sheet));
        });
        for (int index = 0; index < sheets.Count; index++)
        {
            SpriteSheetId sheet = sheets[index];
            if (sheet == SpriteSheetId.EscapeTimer)
                composed[index] = new NamedComposedSheet(SpriteSheetDefinitions.FileNames[sheet], EscapeTimerSheetComposer.Compose(bus));
        }
        return InstalledSheetFamily.Convert(composed);
    }
}

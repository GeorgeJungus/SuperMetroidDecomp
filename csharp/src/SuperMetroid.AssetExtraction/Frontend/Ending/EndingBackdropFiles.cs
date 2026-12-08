using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>
/// Installs the ending scenes' backdrops (#1544): the solid colour each scene shows behind every layer, as one JSON
/// document a player edits in place. The import takes each from the first colour of the scene's whole screen of colours,
/// and the backdrops of the space behind the exploding planet from the first colour of each frame of the space's colour
/// effect (#1637); the game loads no other ending colour, as every picture it draws is pre-coloured.
/// </summary>
public static partial class EndingBackdropFiles
{
    /// <summary>The installed document's file name.</summary>
    internal const string FileName = "ending-backdrops.json";

    /// <summary>
    /// Revision 4 of the backdrop document, the only revision the reader accepts: 2 holds the space's backdrops (#1637), 3
    /// names no cartridge, which the installation receipt records (#1693), and 4 writes each colour as <c>#rrggbb</c> (#2564).
    /// </summary>
    public const int Version = 4;

    /// <summary>The backdrops the cartridge's ending scenes show.</summary>
    /// <param name="bus">Cartridge import source for the scenes' colours.</param>
    /// <exception cref="InvalidDataException">A scene's colour has an unrepresentable high bit, or a frame of the space's colours is missing.</exception>
    internal static EndingBackdrops Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        EndingPaletteSet colours = EndingPaletteImport.Read(bus);
        EndingSpaceBackdrops space = EndingSpaceBackdropColours.From(
            RoomPaletteFxPresentationFile.Compile(RoomPaletteFxPresentationExtractor.Document(bus)));
        return new EndingBackdrops(colours[EndingPaletteId.Escape].Backdrop, colours[EndingPaletteId.Explosion].Backdrop,
            colours[EndingPaletteId.Credits].Backdrop, colours[EndingPaletteId.PostCredits].Backdrop, space);
    }
}

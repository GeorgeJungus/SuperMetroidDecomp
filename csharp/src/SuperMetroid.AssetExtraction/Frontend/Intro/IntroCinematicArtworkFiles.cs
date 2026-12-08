using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Ending;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>
/// Installs and loads the opening-scene documents the game binds: the opening's and the Ceres approach's backdrops and the
/// Ceres scenes' actor placements. The pages, layouts, maps, sprite compositions and colours the sheets are composed from are
/// decoded in memory (<see cref="IntroArtworkDecoder"/>) and filed nowhere.
/// </summary>
public static partial class IntroCinematicArtworkFiles
{
    /// <summary>Installs the backdrops and the three actor layouts into <paramref name="directory"/>, created if absent.</summary>
    /// <param name="cartridge">The cartridge's decoded parts.</param>
    /// <param name="directory">The component's directory; no file may already exist there.</param>
    internal static void Extract(DecodedCartridge cartridge, string directory)
    {
        Ensure.NotNull(cartridge);
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        Directory.CreateDirectory(directory);
        ImportIntroCinematicArtwork intro = cartridge.Intro;
        // The game reads the scenes' backdrops, taken once from their decoded colours, and neither palette (#1544).
        using (FileStream backdrops = Create(IntroBackdropFiles.FileName))
            backdrops.Write(IntroBackdropFiles.Extract(intro.Palette, intro.FlightPalette));
        using (FileStream flight = Create(CeresFlightActorLayoutFormat.FileName))
            CeresFlightActorLayoutFile.Write(flight, IntroArtworkDecoder.FlightActorsDocument(cartridge.Cartridge));
        using (FileStream reveal = Create(CeresRevealActorLayoutFormat.FileName))
            CeresRevealActorLayoutFile.Write(reveal, IntroArtworkDecoder.RevealActorsDocument(cartridge.Cartridge));
        using (FileStream destruction = Create(CeresDestructionActorLayoutFormat.FileName))
            CeresDestructionActorLayoutFile.Write(destruction, IntroArtworkDecoder.DestructionActorsDocument(cartridge.Cartridge));

        FileStream Create(string name) => new(Path.Combine(directory, name), FileMode.CreateNew, FileAccess.Write);
    }

    /// <summary>What the game binds of the opening (#1616), decoded from the cartridge: its backdrops and the Ceres scenes' actor placements.</summary>
    internal static IntroCinematicArtwork Decode(DecodedCartridge cartridge)
    {
        Ensure.NotNull(cartridge);
        ImportIntroCinematicArtwork intro = cartridge.Intro;
        IntroBackdrops backdrops = IntroBackdropFiles.Decode(intro.Palette, intro.FlightPalette);
        return new IntroCinematicArtwork(backdrops.Opening,
            new CeresFlightArtwork(backdrops.CeresFlight, CeresFlightActorLayoutFile.Compile(IntroArtworkDecoder.FlightActorsDocument(cartridge.Cartridge))),
            new CeresDestructionArtwork(CeresRevealActorLayoutFile.Compile(IntroArtworkDecoder.RevealActorsDocument(cartridge.Cartridge)),
                CeresDestructionActorLayoutFile.Compile(IntroArtworkDecoder.DestructionActorsDocument(cartridge.Cartridge))));
    }

    /// <summary>
    /// Loads what the game binds of the opening (#1616): its backdrops and the Ceres scenes' actor placements, each read as
    /// installed. The game draws every picture from the installed sheets, so it reads none of the artwork they are composed
    /// from, nor the import's manifest of it (#1693).
    /// </summary>
    public static IntroCinematicArtwork LoadCinematic(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        IntroBackdrops backdrops = ReadBackdrops(directory);
        return new IntroCinematicArtwork(backdrops.Opening, new CeresFlightArtwork(backdrops.CeresFlight, ReadFlightActors(directory)),
            ReadCeresDestruction(directory));
    }


    /// <summary>The opening's and the Ceres scenes' installed backdrops.</summary>
    /// <exception cref="InvalidDataException">The backdrop document does not decode; the error names its file.</exception>
    private static IntroBackdrops ReadBackdrops(string directory)
    {
        (string path, byte[] selected) = ReadInstalledFile(directory, IntroBackdropFiles.FileName);
        try
        {
            return IntroBackdropFiles.Read(new MemoryStream(selected, writable: false));
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"Invalid opening backdrops {path}: {error.Message}", error);
        }
    }

    /// <summary>The Ceres approach's installed rear-view actor placements.</summary>
    /// <exception cref="InvalidDataException">The placement document does not decode; the error names its file.</exception>
    private static CeresFlightActorPlacements ReadFlightActors(string directory)
    {
        (string path, byte[] selected) = ReadInstalledFile(directory, CeresFlightActorLayoutFormat.FileName);
        try
        {
            return CeresFlightActorLayoutFile.Read(new MemoryStream(selected, writable: false));
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"Invalid Ceres flight actors {path}: {error.Message}", error);
        }
    }

    /// <summary>The destruction and Zebes-reveal actors' installed placements.</summary>
    /// <exception cref="InvalidDataException">A placement document does not decode; the error names both files.</exception>
    private static CeresDestructionArtwork ReadCeresDestruction(string directory)
    {
        (string actorsPath, byte[] actors) = ReadInstalledFile(directory, CeresRevealActorLayoutFormat.FileName);
        (string destructionActorsPath, byte[] destructionActors) = ReadInstalledFile(directory, CeresDestructionActorLayoutFormat.FileName);
        try
        {
            return CeresDestructionArtworkFile.Read(
                new MemoryStream(actors, writable: false),
                new MemoryStream(destructionActors, writable: false));
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException(
                $"Invalid destruction artwork ({actorsPath}, {destructionActorsPath}): {error.Message}",
                error);
        }
    }

    /// <summary>The bytes installed as <paramref name="name"/> in <paramref name="directory"/>, with the path they were read from.</summary>
    private static SelectedArtworkFile ReadInstalledFile(string directory, string name)
    {
        string installedPath = Path.Combine(directory, name);
        return new SelectedArtworkFile(installedPath, File.ReadAllBytes(installedPath));
    }

}

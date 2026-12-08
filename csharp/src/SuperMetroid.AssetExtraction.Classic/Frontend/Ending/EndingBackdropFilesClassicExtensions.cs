using System.Text.Json;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>The members of <see cref="EndingBackdropFiles"/> only the classic game's installation uses.</summary>
public static partial class EndingBackdropFilesClassicExtensions
{
    extension(EndingBackdropFiles)
    {
        /// <summary>Writes the backdrops the cartridge's ending scenes show.</summary>
        /// <param name="bus">Cartridge import source for the scenes' colours.</param>
        /// <param name="directory">Destination directory, created if absent; the document must not already exist.</param>
        /// <exception cref="InvalidDataException">A scene's colour has an unrepresentable high bit, or a frame of the space's colours is missing.</exception>
        public static void Extract(ISnesAddressSpace bus, string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            EndingBackdrops backdrops = EndingBackdropFiles.Decode(bus);
            Directory.CreateDirectory(directory);
            byte[] json = JsonSerializer.SerializeToUtf8Bytes(new EndingBackdropDocument
            {
                Version = EndingBackdropFiles.Version,
                Escape = InstalledColourText.Format(backdrops.Escape),
                Explosion = InstalledColourText.Format(backdrops.Explosion),
                Credits = InstalledColourText.Format(backdrops.Credits),
                PostCredits = InstalledColourText.Format(backdrops.PostCredits),
                SpaceBehindExplodingPlanet = [.. EndingSpaceBackdropColours.InFrameOrder(backdrops.Space).Select(InstalledColourText.Format)],
            }, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Ending.EndingBackdropDocument>(ArtworkJson.Options));
            using var output = new FileStream(Path.Combine(directory, EndingBackdropFiles.FileName), FileMode.CreateNew, FileAccess.Write);
            output.Write(json);
        }

        /// <summary>Loads the installed backdrops without cartridge access.</summary>
        /// <param name="directory">Installed directory holding the backdrop document.</param>
        /// <exception cref="InvalidDataException">
        /// The document is invalid, names another version, holds a backdrop for other than every frame of the
        /// space's colours, or a colour is not written as <c>#rrggbb</c> or lies off the game's fade scale.
        /// </exception>
        public static EndingBackdrops Load(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            string path = Path.Combine(directory, EndingBackdropFiles.FileName);
            EndingBackdropDocument document = JsonAssetDocument.Read(
                new MemoryStream(File.ReadAllBytes(path), writable: false), ClassicJson.Info<EndingBackdropDocument>(ArtworkJson.Options), $"ending backdrops {path}");
            if (document.Version != EndingBackdropFiles.Version)
                throw new InvalidDataException($"Ending backdrops {path} are revision {document.Version}, not {EndingBackdropFiles.Version}.");
            if (document.SpaceBehindExplodingPlanet is not { Length: > 0 } space || space.Length != EndingSpaceBackdropColours.FrameCount)
                throw new InvalidDataException($"Ending backdrops {path}: the space behind the exploding planet requires a backdrop for each of its {EndingSpaceBackdropColours.FrameCount} frames.");
            return new EndingBackdrops(Colour(document.Escape, nameof(document.Escape)), Colour(document.Explosion, nameof(document.Explosion)),
                Colour(document.Credits, nameof(document.Credits)), Colour(document.PostCredits, nameof(document.PostCredits)),
                EndingSpaceBackdropColours.FromFrameOrder([.. space.Select((colour, frame) => Colour(colour, $"space frame {frame}"))]));

            RgbColor Colour(string? colour, string scene) => InstalledColourText.ParseOnFadeScale(colour, $"Ending backdrops {path}: the {scene} backdrop");
        }
    }
}

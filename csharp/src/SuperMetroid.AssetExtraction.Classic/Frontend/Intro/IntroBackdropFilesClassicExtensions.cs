using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>The members of <see cref="IntroBackdropFiles"/> only the classic game's installation uses.</summary>
public static partial class IntroBackdropFilesClassicExtensions
{
    extension(IntroBackdropFiles)
    {
        /// <summary>The backdrops the scenes' extracted colours show, as the document's bytes.</summary>
        /// <param name="opening">The opening narration's extracted colours, whose first background colour is its backdrop.</param>
        /// <param name="flight">The Ceres flight's extracted colours, whose first colour is its backdrop.</param>
        internal static byte[] Extract(IntroCinematicPalette opening, CeresFlightPalette flight)
        {
            IntroBackdrops backdrops = IntroBackdropFiles.Decode(opening, flight);
            return JsonSerializer.SerializeToUtf8Bytes(new IntroBackdropDocument
            {
                Version = IntroBackdropFiles.Version,
                Opening = InstalledColourText.Format(backdrops.Opening),
                CeresFlight = InstalledColourText.Format(backdrops.CeresFlight),
            }, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Intro.IntroBackdropDocument>(ArtworkJson.Options));
        }

        /// <summary>Reads the installed opening backdrops.</summary>
        /// <param name="json">The installed document, read from its current position.</param>
        /// <exception cref="InvalidDataException">
        /// The document is invalid or names another version, or a backdrop is missing, is not written as <c>#rrggbb</c> or lies
        /// off the game's fade scale.
        /// </exception>
        public static IntroBackdrops Read(Stream json)
        {
            IntroBackdropDocument document = JsonAssetDocument.Read(json, ClassicJson.Info<IntroBackdropDocument>(ArtworkJson.Options), "opening backdrops");
            if (document.Version != IntroBackdropFiles.Version)
                throw new InvalidDataException($"Opening backdrops require version {IntroBackdropFiles.Version}.");
            return new IntroBackdrops(Colour(document.Opening, "opening backdrop"), Colour(document.CeresFlight, "Ceres flight backdrop"));

            static RgbColor Colour(string? colour, string name) => InstalledColourText.ParseOnFadeScale(colour, $"Opening backdrops' {name}");
        }
    }
}

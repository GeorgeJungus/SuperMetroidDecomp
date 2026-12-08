using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Colours;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Death;
using SuperMetroid.AssetExtraction.Cartridge;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusDeathPaletteArtworkFiles"/> only the classic game's installation uses.</summary>
public static partial class SamusDeathPaletteArtworkFilesClassicExtensions
{
    extension(SamusDeathPaletteArtworkFiles)
    {
        /// <summary>
        /// Installs what the game works with of her death, by purpose, into <paramref name="directory"/>: the death step each
        /// explosion frame shows and the colour the room whitens to at each whiteout step.
        /// </summary>
        internal static void Install(string directory, SamusDeathSteps steps)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            Ensure.NotNull(steps);
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(Path.Combine(directory, SamusDeathPaletteArtworkFiles.StepFileName), JsonSerializer.SerializeToUtf8Bytes(new SamusDeathPaletteArtworkFiles.StepDocument(SamusDeathPaletteArtworkFiles.StepFormatVersion,
                SamusDeathSheetDefinitions.Explosion.Distinct().ToDictionary(frame => SamusDeathExplosionFrameKeys.Installed.Of(frame), frame => steps.ExplosionShade(frame).Step, StringComparer.Ordinal),
                [.. SamusWhiteoutShade.All.Select(shade => InstalledColourText.Format(steps.WhiteoutColour(shade)))]), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.SamusDeathPaletteArtworkFiles.StepDocument>(SamusDeathPaletteArtworkFiles.JsonOptions)));
        }

        /// <summary>
        /// Loads the installed death steps, as the player may have edited them: the death step each explosion frame shows and the
        /// colour the room whitens to at each whiteout step.
        /// </summary>
        /// <param name="directory">The component's directory, holding the death-step document.</param>
        /// <returns>What the game reads of her death sequence; her death colours are pre-coloured on her sheets.</returns>
        /// <exception cref="InvalidDataException">Strict JSON, version, counts or steps are invalid, or a whiteout colour is not written as <c>#rrggbb</c> on the game's fade scale; errors identify the file.</exception>
        /// <exception cref="IOException">A required installed file cannot be read.</exception>
        public static SamusDeathSteps LoadSteps(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            SamusArtworkFile installed = SamusArtworkFile.Read(Path.Combine(directory, SamusDeathPaletteArtworkFiles.StepFileName));
            return installed.WithContext(() => SamusDeathPaletteArtworkFiles.BuildSteps(installed.Json<SamusDeathPaletteArtworkFiles.StepDocument>(SamusDeathPaletteArtworkFiles.JsonOptions)));
        }

        /// <summary>Validates the death-step document and builds the steps the game reads.</summary>
        private static SamusDeathSteps BuildSteps(SamusDeathPaletteArtworkFiles.StepDocument document)
        {
            if (document.Version != SamusDeathPaletteArtworkFiles.StepFormatVersion || document.ExplosionSteps is null || document.Whiteout is null)
                throw new InvalidDataException("Samus death steps have an invalid structure.");
            if (document.Whiteout.Length != SamusWhiteoutShade.All.Count)
                throw new InvalidDataException("Samus death steps hold one whiteout colour per whiteout step.");
            var explosion = new Dictionary<SamusDeathExplosionFrame, SamusDeathShade>();
            foreach ((string key, int step) in document.ExplosionSteps)
            {
                if (!SamusDeathExplosionFrameKeys.Installed.TryParse(key, out SamusDeathExplosionFrame frame) || !explosion.TryAdd(frame, new SamusDeathShade(step)))
                    throw new InvalidDataException($"Samus death steps name explosion frame '{key}', which is no explosion frame or is named twice.");
            }
            // The whiteout's colours are listed in the order of its steps.
            return new SamusDeathSteps(explosion, SamusWhiteoutShade.All.ToDictionary(shade => shade,
                shade => InstalledColourText.ParseOnFadeScale(document.Whiteout[shade.Step], $"Samus death whiteout step {shade.Step}")));
        }
    }
}

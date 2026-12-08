using System.Text.Json;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Audio;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>The members of <see cref="ExtractedAudioAssetCatalog"/> only the classic game's installation uses.</summary>
public static partial class ExtractedAudioAssetCatalogClassicExtensions
{
    extension(ExtractedAudioAssetCatalog)
    {
        /// <summary>Loads and validates every stream named by an extracted manifest.</summary>
        /// <param name="importDataDirectory">The audio's import-data root containing the manifest and all of its relative upload/WAV files; referenced paths must remain beneath this root.</param>
        /// <returns>An address-keyed catalog whose upload and PCM bytes are loaded into memory and whose authored definitions have passed compatibility validation.</returns>
        /// <exception cref="InvalidDataException">The schema, hashes, required bank identities, sample aliases, or authored definitions are invalid.</exception>
        /// <exception cref="FileNotFoundException">The manifest or a referenced audio file is missing.</exception>
        public static ExtractedAudioAssetCatalog Load(string importDataDirectory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(importDataDirectory);
            string root = Path.GetFullPath(importDataDirectory);
            string manifestPath = Path.Combine(root, ExtractedAudioAssetCatalog.ManifestFileName);
            if (!File.Exists(manifestPath))
            {
                throw new FileNotFoundException(
                    $"Extracted audio manifest was not found at '{manifestPath}'. Run the asset extractor's audio command.",
                    manifestPath);
            }

            AudioAssetManifest manifest = ExtractedAudioAssetCatalog.DeserializeManifest(manifestPath);
            if (manifest.FormatVersion != AudioAssetManifest.CurrentFormatVersion)
            {
                throw new InvalidDataException(
                    $"Audio manifest '{manifestPath}' uses format {manifest.FormatVersion}; expected {AudioAssetManifest.CurrentFormatVersion}.");
            }

            return ExtractedAudioAssetCatalog.Build(manifest,
                entry => File.ReadAllBytes(ExtractedAudioAssetCatalog.ResolveContainedPath(root, entry.StreamFile)),
                definition =>
                {
                    string path = ExtractedAudioAssetCatalog.ResolveContainedPath(root, definition.WavFile);
                    // A sample fails only when it does not decode or has the wrong shape.
                    (int sampleRate, short[] pcm) = PcmWaveFile.ReadMonoPcm16(File.ReadAllBytes(path), path);
                    return (path, sampleRate, pcm);
                });
        }

        /// <summary>Resolves an audio manifest resource beneath the import-data root and rejects escapes or missing files.</summary>
        private static string ResolveContainedPath(string root, string relativePath)
        {
            if (Path.IsPathRooted(relativePath))
                throw new InvalidDataException($"Audio manifest path '{relativePath}' must be relative.");
            string path = Path.GetFullPath(Path.Combine(root, relativePath));
            string prefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
            if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Audio manifest path '{relativePath}' escapes '{root}'.");
            if (!File.Exists(path))
                throw new FileNotFoundException($"Extracted audio stream '{path}' is missing.", path);
            return path;
        }

        /// <summary>
        /// Streams the multi-megabyte manifest from its UTF-8 file rather than decoding it into one
        /// UTF-16 string first; the stream reader accepts the same optional byte-order mark.
        /// </summary>
        private static AudioAssetManifest DeserializeManifest(string path)
        {
            using var file = File.OpenRead(path);
            try
            {
                return JsonSerializer.Deserialize<AudioAssetManifest>(file, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Audio.Synthesis.AudioAssetManifest>(AudioAssetJson.Options))
                    ?? throw new InvalidDataException($"Audio manifest '{path}' deserialized to null.");
            }
            catch (JsonException error)
            {
                throw new InvalidDataException($"Audio manifest '{path}' is not a manifest of its format.", error);
            }
        }
    }
}

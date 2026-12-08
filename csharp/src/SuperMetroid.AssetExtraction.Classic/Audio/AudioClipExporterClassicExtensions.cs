using SuperMetroid.Core;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.World.RoomStates;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>The members of <see cref="AudioClipExporter"/> only the classic game's installation uses.</summary>
internal static partial class AudioClipExporterClassicExtensions
{
    extension(AudioClipExporter)
    {
        /// <summary>Renders every track and every effect of <paramref name="catalog"/> into <paramref name="audioDirectory"/>.</summary>
        /// <exception cref="InvalidDataException">A track has no period, or an effect does not render as its program structure requires.</exception>
        internal static void Export(ExtractedAudioAssetCatalog catalog, string audioDirectory) =>
            AudioClipExporter.Export(catalog, audioDirectory, AudioClipExporter.AllTracks(catalog), AudioClipExporter.AllSoundEffects(catalog));

        /// <summary>
        /// Renders the given tracks and effects into <paramref name="audioDirectory"/> at the native rate and writes the
        /// manifest, for the classic game: its music loops where the cartridge's whole state comes round again.
        /// </summary>
        internal static void Export(
            ExtractedAudioAssetCatalog catalog,
            string audioDirectory,
            IReadOnlyList<AudioClipExporter.MusicKey> tracks,
            IReadOnlyList<AudioClipExporter.SoundEffectKey> effects)
        {
            AudioClipManifest manifest = AudioClipExporter.Render(catalog, AudioClipExporter.WavFiles(audioDirectory, ClipRate.Native), tracks, effects, ClipRate.Native, MusicLoopPoint.RepeatedState);
            File.WriteAllText(
                Path.Combine(Path.GetFullPath(audioDirectory), InstalledAudioClips.ManifestFileName),
                JsonSerializer.Serialize(manifest, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Audio.AudioClipManifest>(InstalledAudioClips.ManifestOptions)));
        }

        /// <summary>Keeps each clip as a WAV file at <paramref name="rate"/>, at its path beneath <paramref name="audioDirectory"/>.</summary>
        private static Action<string, short[]> WavFiles(string audioDirectory, ClipRate rate)
        {
            string root = Path.GetFullPath(audioDirectory);
            return (relative, pcm) =>
            {
                string path = Path.Combine(root, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(path) ?? throw new InvalidOperationException($"Clip path '{path}' has no directory."));
                PcmWaveFile.WriteStereoPcm16(path, rate.SampleRate, pcm);
            };
        }
    }
}

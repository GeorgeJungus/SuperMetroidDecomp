using SuperMetroid.Core.Audio;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>The members of <see cref="InstalledSoundEffectClip"/> only the classic game's installation uses.</summary>
public static partial class InstalledSoundEffectClipClassicExtensions
{
    extension(InstalledSoundEffectClip installedSoundEffectClip)
    {
        /// <summary>The entry the game plays; a method, so the manifest does not store it.</summary>
        public SoundEffectClipEntry PlayedEntry() => new(installedSoundEffectClip.Sound, installedSoundEffectClip.Policy, installedSoundEffectClip.Shape.PlayedShape());

        /// <summary>The entry the game plays in each data set of <see cref="ByDataSet"/>.</summary>
        public IEnumerable<SoundEffectSetClipEntry> PlayedSetEntries() =>
            installedSoundEffectClip.ByDataSet.Select(set => new SoundEffectSetClipEntry(set.DataSet, new SoundEffectClipEntry(installedSoundEffectClip.Sound, installedSoundEffectClip.Policy, set.Shape.PlayedShape())));
    }
}

using System.Text.Json.Nodes;
using SuperMetroid.AssetExtraction.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Audio;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The game's sounds and music. The Godot game plays one file for each name it asks for: a sound's is the old
/// sound's name after the library it is in, and a piece of music's the old track's name. A sound that goes on and on
/// is the old game's channels, each looping on its own: its first channel's file is the sound's, and each other one's
/// lies beside it with its number before the ending (<c>name.1.ogg</c>), which the game plays together with it. A
/// set's version of a sound that plays some layer as another version already does is a list of its layers' files
/// instead (<c>name.layers.json</c>), so each layer is written once however many versions play it. A
/// request that only stops sounds has a name too, and its file is of nothing: played where its library sounds, it ends
/// what was sounding.
/// </summary>
internal sealed partial class EngineAudio
{
    /// <summary>The tree the sounds and the music are written into.</summary>
    private readonly EngineAssetTree _tree;

    private EngineAudio(EngineAssetTree tree) => _tree = tree;

    /// <summary>The folders of the asset tree the Godot game's definition names for its sounds and its music.</summary>
    private const string SoundFolder = "sounds", MusicFolder = "music";

    /// <summary>
    /// The file that says, for each sound some set of music plays differently, which sets those are: each has the
    /// sound's file again in a folder of the sounds named for the set.
    /// </summary>
    private const string SoundVersionsFile = "audio/sound_versions.json";

    /// <summary>The data file of the tracks a set of music keeps differently: for each, the sets that have a file of it of their own.</summary>
    private const string MusicVersionsFile = "audio/music_versions.json";

    /// <summary>
    /// The data file of what each library of the old game's sound program lets be heard over what it plays: the sounds
    /// that hold their library, and for how many updates after they start, or while they sound for one that goes on
    /// and on; those heard over a hold; and the sounds that put their library in low-health mode, those that clear it,
    /// and those heard through it.
    /// </summary>
    private const string SoundHearingFile = "audio/sound_hearing.json";

    /// <summary>
    /// Whether a looping piece of music loops after one pass of its song (<see cref="MusicLoopPoint.RepeatedRecord"/>):
    /// about half the music to render, encode and keep, for the moments after each turn of the loop being the first
    /// pass's opening rather than the cartridge's later passes'. Turned off, every turn plays as the cartridge plays it.
    /// </summary>
    private const bool LoopMusicAfterOnePass = true;

    /// <summary>The folder of an installation the Godot game's own clips are rendered into from its ROM, then removed.</summary>
    internal const string InstallationScratchFolder = "rebirth-audio";

    /// <summary>
    /// Writes every sound, every stop of sounds, and every piece of music, from clips rendered for the Godot game at its
    /// own rate (<see cref="ClipRate.Rebirth"/>): the installed clips are at the S-DSP's rate the classic game's sound
    /// clock is built on, while the Godot game plays its files through a mixer tied to no clock. The clips are rendered
    /// from the audio data of the ROM, extracted again for them, which reads nothing else.
    /// </summary>
    /// <param name="tree">The tree they are written into.</param>
    /// <param name="romFile">The ROM file.</param>
    /// <param name="scratch">The folder the clips are rendered into, made and removed here.</param>
    internal static void Write(EngineAssetTree tree, string romFile, string scratch)
    {
        if (Directory.Exists(scratch))
            Directory.Delete(scratch, recursive: true);
        try
        {
            byte[] rom;
            using (Stream source = File.OpenRead(romFile))
                rom = SupportedCartridge.Read(source);
            string importData = Path.Combine(scratch, "import"), clips = Path.Combine(scratch, "clips");
            SpcAudioAssetExtractor.Extract(new CartridgeImportAddressSpace(rom), importData);
            ExtractedAudioAssetCatalog catalog = ExtractedAudioAssetCatalog.Load(importData);
            // Each clip's encoding is begun as soon as its render is made, on the scheduler the sounds are written on.
            var encodings = new EngineSoundEncodings(clips, ClipRate.Rebirth.SampleRate, TaskScheduler.Current);
            try
            {
                AudioClipManifest manifest = AudioClipExporter.Render(
                    catalog, clips, AudioClipExporter.AllTracks(catalog), AudioClipExporter.AllSoundEffects(catalog), ClipRate.Rebirth,
                    LoopMusicAfterOnePass ? MusicLoopPoint.RepeatedRecord : MusicLoopPoint.RepeatedState,
                    music => encodings.Begin(music.Clip, music.LoopStart),
                    effect => BeginLayers(encodings, effect));
                new EngineAudio(tree).Write(manifest, encodings);
            }
            catch (Exception failure)
            {
                // The encodings begun end before the clips they read are removed, and any that failed is told too.
                try
                {
                    encodings.Finish();
                }
                catch (AggregateException alsoFailed)
                {
                    throw new AggregateException([failure, .. alsoFailed.InnerExceptions]);
                }

                throw;
            }

            encodings.Finish();
        }
        finally
        {
            // The clips are rendered only to be written into the game's files.
            if (Directory.Exists(scratch))
                Directory.Delete(scratch, recursive: true);
        }
    }

    /// <summary>
    /// The layers a shape plays, each the clip and where it loops: a one-shot is one layer, of nothing where the old game
    /// plays it with nothing to hear; a never-ending sound is a layer for each channel, each looping on its own, as the
    /// old game plays it, never mixed into one run through every channel's loop at once, which lasts minutes. The
    /// installation names a clip by what is in it, so equal layers are equal sounds.
    /// </summary>
    private static SoundLayer[] LayersOf(SoundEffectId sound, InstalledSoundEffectShape shape) => shape switch
    {
        InstalledOneShotSoundEffect { Clip: { } clip } => [new SoundLayer(clip, null)],
        InstalledOneShotSoundEffect => [new SoundLayer(null, null)],
        InstalledLoopingSoundEffect looping => [.. looping.Layers.Select(layer => new SoundLayer(layer.Clip, layer.LoopStart))],
        _ => throw new InvalidDataException($"The sound {sound} is of a shape this does not know."),
    };

    /// <summary>Begins encoding every layer of every version of <paramref name="effect"/> that is written (<see cref="Write(AudioClipManifest, EngineSoundEncodings)"/>).</summary>
    private static void BeginLayers(EngineSoundEncodings encodings, InstalledSoundEffectClip effect)
    {
        // A request that only stops sounds has its own file of nothing.
        if (EngineNames.Sound(effect.Sound) is null)
            return;
        foreach (InstalledSoundEffectShape shape in effect.ByDataSet.Select(set => set.Shape).Prepend(effect.Shape))
        {
            foreach (SoundLayer layer in LayersOf(effect.Sound, shape))
            {
                if (layer.Clip is { } clip)
                    encodings.Begin(clip, layer.LoopStart);
            }
        }
    }

    /// <summary>
    /// Writes every sound, every stop of sounds, and every piece of music from the clips <paramref name="manifest"/>
    /// indexes, each file from its clip's encoding in <paramref name="encodings"/>, begun as the clip was rendered.
    /// </summary>
    private void Write(AudioClipManifest manifest, EngineSoundEncodings encodings)
    {
        void WriteSound(string file, AudioClipFile clip, long? loopStart) => _tree.WriteSound(file, encodings.Of(clip, loopStart));

        // A file of one silent frame: a sound the old game plays with nothing to hear, or a request that only stops sounds.
        void WriteSilence(string file) => _tree.WriteSound(file, encodings.Silence);

        void WriteLayer(string file, SoundLayer layer)
        {
            if (layer.Clip is { } clip)
                WriteSound(file, clip, layer.LoopStart);
            else
                WriteSilence(file);
        }

        // Writes a sound's layers as the sound at file: its first layer there, and each other numbered beside it.
        void WriteLayers(string file, SoundLayer[] layers, Dictionary<SoundLayer, string> placed)
        {
            for (int layer = 0; layer < layers.Length; layer++)
            {
                string layerFile = layer == 0 ? file : $"{file[..^4]}.{layer}.ogg";
                WriteLayer(layerFile, layers[layer]);
                placed.TryAdd(layers[layer], layerFile);
            }
        }

        // One file for each sound, as the old game plays it where the set of music loaded changes nothing of it; and,
        // for a sound some set plays differently because it redefines an instrument the sound plays, one more for
        // each such set, in a folder named for the set. The game is told which sounds have a file for which sets.
        var written = new HashSet<string>(StringComparer.Ordinal);
        var versions = new JsonObject();
        foreach (InstalledSoundEffectClip entry in manifest.SoundEffects)
        {
            // A request that only stops sounds has its own file of nothing, below.
            if (EngineNames.Sound(entry.Sound) is not { } name)
                continue;
            if (!written.Add(name))
                throw new InvalidDataException($"The installation keeps the sound {entry.Sound} twice.");
            // Where each layer written of this sound is, so another version that plays it names that file.
            var placed = new Dictionary<SoundLayer, string>();
            SoundLayer[] own = LayersOf(entry.Sound, entry.Shape);
            WriteLayers($"{SoundFolder}/{name}.ogg", own, placed);
            var sets = new JsonArray();
            foreach (InstalledSoundEffectSetShape set in entry.ByDataSet)
            {
                SoundLayer[] layers = LayersOf(entry.Sound, set.Shape);
                if (layers.SequenceEqual(own))
                    continue;
                string folder = $"{SoundFolder}/{EngineAssetWriter.MusicSetName(set.DataSet)}";
                if (!layers.Any(placed.ContainsKey))
                {
                    WriteLayers($"{folder}/{name}.ogg", layers, placed);
                }
                else
                {
                    // Some layer another version already plays: the set's version is the list of its layers' files,
                    // each layer no version has yet written in the set's folder, numbered as it lies in the sound.
                    var files = new JsonArray();
                    for (int layer = 0; layer < layers.Length; layer++)
                    {
                        if (!placed.TryGetValue(layers[layer], out string? file))
                        {
                            file = $"{folder}/{name}.{layer}.ogg";
                            WriteLayer(file, layers[layer]);
                            placed.Add(layers[layer], file);
                        }

                        files.Add(file);
                    }

                    _tree.WriteData($"{folder}/{name}.layers.json", new JsonObject { ["layers"] = files });
                }

                sets.Add(EngineAssetWriter.MusicSetName(set.DataSet));
            }

            if (sets.Count > 0)
                versions[name] = sets;
        }

        _tree.WriteData(SoundVersionsFile, versions);
        WriteSoundHearing(manifest);

        // Every sound the old game can ask for has its file.
        foreach (SoundEffectId sound in EverySound())
        {
            if (!written.Contains(EngineNames.Sound(sound)!))
                throw new InvalidDataException($"The installation keeps no clip for the sound {sound}.");
        }

        foreach (SoundEffectId stop in EveryStop())
            WriteSilence($"{SoundFolder}/{EngineNames.Stop(stop)}.ogg");

        // One file for each track, as the first set listed with it keeps it; and, where another set keeps the same
        // track differently, one more for that set, in a folder named for the set. The game is told which tracks have
        // a file for which sets.
        var musicVersions = new JsonObject();
        foreach (MusicTrack track in Enum.GetValues<MusicTrack>())
        {
            MusicClipEntry[] kept = [.. manifest.Music.Where(listed => listed.Track == track)];
            if (kept.Length == 0)
                throw new InvalidDataException($"The installation keeps no clip for the music {track}.");
            MusicClipEntry entry = kept[0];
            WriteSound($"{MusicFolder}/{EngineAssetWriter.MusicName(track)}.ogg", entry.Clip, entry.LoopStart);
            var sets = new JsonArray();
            foreach (MusicClipEntry other in kept.Skip(1))
            {
                if (other.Clip.Path == entry.Clip.Path && other.LoopStart == entry.LoopStart)
                    continue;
                WriteSound($"{MusicFolder}/{EngineAssetWriter.MusicSetName(other.AudioSet)}/{EngineAssetWriter.MusicName(track)}.ogg", other.Clip, other.LoopStart);
                sets.Add(EngineAssetWriter.MusicSetName(other.AudioSet));
            }

            if (sets.Count > 0)
                musicVersions[EngineAssetWriter.MusicName(track)] = sets;
        }

        _tree.WriteData(MusicVersionsFile, musicVersions);
    }

    /// <summary>One layer of a sound: its clip, or none for a moment of nothing, and the frame it loops from, or none for a layer played once.</summary>
    private readonly partial record struct SoundLayer(AudioClipFile? Clip, long? LoopStart);

    /// <summary>Every sound of the old game's three libraries.</summary>
    /// <summary>
    /// Writes what each library lets be heard over what it plays (<see cref="SoundHearingFile"/>), from each request's
    /// policy as the old game's driver keeps it: a sound that takes the library's priority holds it until its logical
    /// end, which turns away every request that does not ignore the priority; the library's low-health mode turns away
    /// every request that does not ignore the mode. A request a hold turns away the update its logical end falls in is
    /// turned away: the hold is the whole updates its logical end is after its start.
    /// </summary>
    private void WriteSoundHearing(AudioClipManifest manifest)
    {
        if (manifest.SampleRate % 60 != 0)
            throw new InvalidDataException($"The clips are at {manifest.SampleRate} frames a second, which is no whole number of frames an update.");
        long perUpdate = manifest.SampleRate / 60;
        var holding = new JsonObject();
        JsonArray whileSounding = [], heardOverHolds = [], enters = [], clears = [], heardThrough = [];
        foreach (InstalledSoundEffectClip entry in manifest.SoundEffects)
        {
            string name = EngineNames.SoundOrStop(entry.Sound);
            SoundEffectClipPolicy policy = entry.Policy;
            if (policy.Priority == SoundEffectPriorityEffect.High)
            {
                switch (entry.Shape)
                {
                    case InstalledOneShotSoundEffect one:
                        holding[name] = one.ActiveFrames / perUpdate;
                        break;
                    case InstalledLoopingSoundEffect:
                        whileSounding.Add(name);
                        break;
                    default:
                        throw new InvalidDataException($"The sound {entry.Sound} is of a shape this does not know.");
                }
            }

            if (policy.IgnoresPriority)
                heardOverHolds.Add(name);
            if (policy.LowHealthMode == LowHealthModeEffect.Enter)
                enters.Add(name);
            else if (policy.LowHealthMode == LowHealthModeEffect.Clear)
                clears.Add(name);
            if (policy.IgnoresLowHealthMode)
                heardThrough.Add(name);
        }

        _tree.WriteData(SoundHearingFile, new JsonObject
        {
            ["holding"] = holding,
            ["holding_while_sounding"] = whileSounding,
            ["heard_over_holds"] = heardOverHolds,
            ["entering_low_health"] = enters,
            ["clearing_low_health"] = clears,
            ["heard_through_low_health"] = heardThrough,
        });
    }

    private static IEnumerable<SoundEffectId> EverySound()
    {
        foreach (SamusSound sound in Enum.GetValues<SamusSound>())
            yield return sound;
        foreach (EnemySound sound in Enum.GetValues<EnemySound>())
            yield return sound;
        foreach (RoomSound sound in Enum.GetValues<RoomSound>())
            yield return sound;
    }

    /// <summary>Every request of the old game's three libraries that only stops sounds.</summary>
    private static IEnumerable<SoundEffectId> EveryStop()
    {
        foreach (SamusSoundStop stop in Enum.GetValues<SamusSoundStop>())
            yield return stop;
        foreach (EnemySoundStop stop in Enum.GetValues<EnemySoundStop>())
            yield return stop;
        foreach (RoomSoundStop stop in Enum.GetValues<RoomSoundStop>())
            yield return stop;
    }
}

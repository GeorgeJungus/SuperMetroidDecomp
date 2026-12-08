namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Makes the assets of Super Metroid Rebirth, the Godot game, from the player's own ROM: the one door by which the
/// program beside the Windows game and the Android game itself have them made.
/// </summary>
public static partial class RebirthAssets
{
    /// <summary>
    /// Makes the assets from the ROM at <paramref name="rom"/> into the folder <paramref name="assets"/>, telling
    /// <paramref name="progress"/> how far it has come each time that changes. The ROM is read and never changed.
    /// </summary>
    /// <remarks>
    /// The folder holds all of the assets or is not touched: they are written into a folder beside it, named as it is
    /// with <c>.making</c> after, which takes its place only once every file is written. The sounds and the music are
    /// rendered in another, named with <c>.audio</c> after. Both are removed whatever happens, and any
    /// left by a run that was cut short are removed first; they lie beside the assets so that they are on the same
    /// storage, which on a handheld is the one place the game may write this much.
    /// </remarks>
    /// <param name="rom">The ROM file.</param>
    /// <param name="assets">The folder the game reads its assets from.</param>
    /// <param name="progress">Told how far the making has come, one report at a time, from whichever thread did the work.</param>
    public static void Make(string rom, string assets, IProgress<RebirthAssetsProgress> progress)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rom);
        ArgumentException.ThrowIfNullOrWhiteSpace(assets);
        ArgumentNullException.ThrowIfNull(progress);
        assets = Path.TrimEndingDirectorySeparator(Path.GetFullPath(assets));
        string making = assets + ".making", audio = assets + ".audio";
        Remove(making);
        Remove(audio);
        var tally = new Tally(progress);
        try
        {
            EngineAssetWriter.Write(rom, audio, making, tally, tally.Wrote);
            Remove(assets);
            Directory.Move(making, assets);
        }
        finally
        {
            Remove(making);
            Remove(audio);
        }
    }

    /// <summary>
    /// What tells the assets one extractor makes from another's (#4566): the identity of the extractor's code, with the
    /// encoder and generators it runs, and of the old game's code it reads its definitions from, as their tokens are,
    /// and of the data it carries in itself, byte for byte. Assets made under another are to be made again. It is the
    /// same for the same code however it is built: an assembly's own identity changes with every build of it.
    /// </summary>
    public static string Version { get; } = $"{CodeIdentity.Value} {Core.CodeIdentity.Value} {CarriedData()}";

    /// <summary>The SHA-256, in hexadecimal, of the names and bytes of every resource the extractor carries in itself.</summary>
    private static string CarriedData()
    {
        System.Reflection.Assembly own = typeof(RebirthAssets).Assembly;
        using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
        foreach (string name in own.GetManifestResourceNames().Order(StringComparer.Ordinal))
        {
            hash.AppendData(System.Text.Encoding.UTF8.GetBytes(name + "\0"));
            using Stream resource = own.GetManifestResourceStream(name) ?? throw new InvalidOperationException($"The extractor's resource {name} could not be opened.");
            using var bytes = new MemoryStream();
            resource.CopyTo(bytes);
            hash.AppendData(bytes.ToArray());
        }
        return Convert.ToHexStringLower(hash.GetHashAndReset());
    }

    /// <summary>Removes a folder and all in it, if it is there.</summary>
    private static void Remove(string folder)
    {
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
    }

    /// <summary>
    /// Keeps how far a making has come and tells its watcher each time that changes, one report at a time however
    /// many threads are at work. It is the listener the writing names its parts to.
    /// </summary>
    private sealed partial class Tally(IProgress<RebirthAssetsProgress> progress) : IProgress<string>
    {
        /// <summary>Taken around each change and its report.</summary>
        private readonly Lock _gate = new();
        private string _doing = "";
        private int _part;
        private int _files;

        /// <summary>Takes the part of the writing now starting.</summary>
        public void Report(string value)
        {
            lock (_gate)
            {
                _doing = value;
                _part++;
                Tell();
            }
        }

        /// <summary>Takes how many files have been written.</summary>
        internal void Wrote(int files)
        {
            lock (_gate)
            {
                _files = files;
                Tell();
            }
        }

        private void Tell() => progress.Report(new RebirthAssetsProgress(_doing, _part, EngineAssetWriter.PartCount, _files));
    }
}

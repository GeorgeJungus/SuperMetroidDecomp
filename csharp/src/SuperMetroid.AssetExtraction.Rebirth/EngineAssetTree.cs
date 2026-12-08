using System.Buffers;
using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The tree of files the Godot game loads its assets from: pictures as PNG and data as JSON, each named by its path
/// within the tree, with forward slashes, as the game names it.
/// </summary>
/// <remarks>
/// A file is taken at once and made on one of the tree's own threads, one for each of the processor's, so that the
/// pictures are encoded on every core while the writer goes on, beside whatever else is at work there (the sounds and
/// the music): the tree holds a file from the moment it is given. Once made, it is put on the disk by threads of their
/// own (<see cref="FolderWrites"/>), so nothing that makes files waits on the disk. What is made from a picture's
/// pixels is made as the picture is given (<see cref="WhenGiven"/>); a part that reads pictures back once others are
/// done declares which before any is given (<see cref="KeepForReading"/>), and reads their pixels as they were given
/// (<see cref="ReadPicture"/>), and a map of regions as its greys (<see cref="ReadRegionMap"/>): nothing written is
/// decoded again. <see cref="WrittenContents"/> waits for every file to be on the disk.
/// The first file that fails to be written fails the next thing given to the tree or read from it, and
/// <see cref="Finish"/> waits for every file and fails with every failure. Disposing the tree ends its threads.
/// </remarks>
internal sealed partial class EngineAssetTree : IDisposable
{
    /// <summary>
    /// The paths given so far, each with the making of its file, which gives the SHA-256 of its bytes in hexadecimal, and
    /// its writing to the disk.
    /// </summary>
    private readonly Dictionary<string, (Task<string> Made, Task OnDisk)> _written = new(StringComparer.Ordinal);

    /// <summary>Every writing begun: each first writing of a path to the disk, and each second making of one.</summary>
    private readonly List<Task> _writings = [];

    /// <summary>Taken around <see cref="_written"/> and <see cref="_writings"/>: the sounds and the music are written alongside the rest.</summary>
    private readonly Lock _writtenGate = new();

    /// <summary>
    /// The writings waiting for a thread: no more than twice as many as there are threads, as each holds what its file
    /// is made from (a picture's pixels), so the writer does not run far ahead of the writing.
    /// </summary>
    private readonly WaitingWork<Action> _waiting = new(Environment.ProcessorCount * 2);

    /// <summary>The threads the files are made on.</summary>
    private readonly Thread[] _writers;

    /// <summary>Each folder of the tree a file has been given in, with the files waiting to be put in it.</summary>
    private readonly ConcurrentDictionary<string, FolderWrites> _folders = new(StringComparer.Ordinal);

    /// <summary>The folders with files waiting, each given to one thread of <see cref="_diskWriters"/> at a time.</summary>
    private readonly WaitingWork<FolderWrites> _foldersWaiting = new();

    /// <summary>
    /// The threads the files are put on the disk by. The disk adds one file to a folder at a time, so each takes a
    /// folder with files waiting and puts them in, alone; the folders are filled all at once.
    /// </summary>
    private readonly Thread[] _diskWriters;

    /// <summary>
    /// The bytes each picture was encoded as, by its size and the SHA-256 of its pixels: most pictures are written more
    /// than once, at their twins' paths and again at their own, and the encoding depends on nothing else. Read only.
    /// </summary>
    private readonly ConcurrentDictionary<(int Width, int Height, string Pixels), byte[]> _encodedPictures = new();

    /// <summary>The first failure of a writing; null while none has failed.</summary>
    private Exception? _failure;

    /// <summary>
    /// What is done with the pictures given, each by its own rule (<see cref="WhenGiven"/>): the pictures whose paths it
    /// takes, and what is done with each. Replaced whole, under <see cref="_writtenGate"/>, as one is added.
    /// </summary>
    private (Func<string, bool> Pictures, PictureGiven Given)[] _whenGiven = [];

    /// <summary>Each picture kept for reading back, by its path, with its size and its pixels row by row.</summary>
    private readonly ConcurrentDictionary<string, (Extent16<ImagePixels> Size, RgbaPixel[] Pixels)> _kept = new(StringComparer.Ordinal);

    /// <summary>Told how many files have been written, after each; null when nobody watches.</summary>
    private readonly Action<int>? _onWritten;

    /// <summary>The buffers every picture is encoded with on this thread.</summary>
    [ThreadStatic]
    private static RgbaPngBuffers? t_buffers;

    /// <summary>
    /// The maps of regions given so far, by the path beside their picture: each map's size, its greys, and what tells it
    /// from another; written together, each map once, by <see cref="WriteRegionMaps"/>. Taken around by <see cref="_writtenGate"/>.
    /// </summary>
    private readonly Dictionary<string, (int Width, int Height, byte[] Greys, string Content)> _regionMaps = new(StringComparer.Ordinal);

    /// <summary>Each map of regions the same as another picture's, by the path beside its picture, and the path it was written at.</summary>
    private readonly Dictionary<string, string> _sharedRegionMaps = new(StringComparer.Ordinal);

    /// <summary>The data file of the maps of regions shared: <c>{ "maps": { path beside its picture: path written } }</c>.</summary>
    internal const string SharedRegionMapsPath = "pictures/region_maps.json";

    /// <summary>
    /// Each picture given so far, by its size and the SHA-256 of its pixels, with the path it was given at, where the
    /// tree refuses copies (<see cref="WritePicture"/>); null where it does not.
    /// </summary>
    private readonly ConcurrentDictionary<(int Width, int Height, string Pixels), string>? _drawn;

    /// <summary>A tree rooted at <paramref name="root"/>, which is created if it is not there.</summary>
    /// <param name="root">The directory the tree is in.</param>
    /// <param name="refuseCopies">
    /// Whether a picture drawn twice is refused (<see cref="WritePicture"/>): so it is where the extractor is worked on,
    /// and not where the games make their assets, which are spared the cost.
    /// </param>
    /// <param name="written">Told how many files have been written, after each; null when nobody watches.</param>
    internal EngineAssetTree(string root, bool refuseCopies, Action<int>? written = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        _drawn = refuseCopies ? new() : null;
        _onWritten = written;
        _root = Path.GetFullPath(root);
        Directory.CreateDirectory(_root);
        _writers = new Thread[Environment.ProcessorCount];
        for (int index = 0; index < _writers.Length; index++)
        {
            _writers[index] = new Thread(WriteWaiting) { IsBackground = true, Name = $"Asset tree writer {index}" };
            _writers[index].Start();
        }
        _diskWriters = new Thread[Environment.ProcessorCount];
        for (int index = 0; index < _diskWriters.Length; index++)
        {
            _diskWriters[index] = new Thread(PutFoldersWaiting) { IsBackground = true, Name = $"Asset tree disk writer {index}" };
            _diskWriters[index].Start();
        }
    }

    /// <summary>Ends the tree's threads, once every writing given has been done.</summary>
    public void Dispose()
    {
        _waiting.CompleteAdding();
        foreach (Thread writer in _writers)
            writer.Join();
        _waiting.Dispose();
        // Only the making threads give folders files, so once they are done no folder is given another.
        _foldersWaiting.CompleteAdding();
        foreach (Thread writer in _diskWriters)
            writer.Join();
        _foldersWaiting.Dispose();
    }

    /// <summary>What each disk writer does: the folders with files waiting, one at a time, until the tree is disposed.</summary>
    private void PutFoldersWaiting()
    {
        foreach (FolderWrites folder in _foldersWaiting.Taken())
            folder.PutWaiting();
    }

    /// <summary>What each of the tree's threads does: the writings waiting, one at a time, until the tree is disposed.</summary>
    private void WriteWaiting()
    {
        foreach (Action writing in _waiting.Taken())
            writing();
    }

    /// <summary>The directory the tree is in.</summary>
    private readonly string _root;

    /// <summary>Whether a file has been given at <paramref name="path"/>.</summary>
    internal bool Holds(string path)
    {
        lock (_writtenGate)
            return _written.ContainsKey(path);
    }

    /// <summary>The path of every file given so far, for a part that writes beside what others wrote (the glowing enemies' emission maps).</summary>
    internal IReadOnlyList<string> WrittenPaths
    {
        get
        {
            lock (_writtenGate)
                return [.. _written.Keys];
        }
    }

    /// <summary>
    /// The path of every file given so far, once all are written, with the SHA-256 of its bytes in hexadecimal, which
    /// files with the same bytes share (the pictures' twins).
    /// </summary>
    internal IReadOnlyList<(string Path, string Content)> WrittenContents
    {
        get
        {
            Finish();
            lock (_writtenGate)
                return [.. _written.Select(each => (each.Key, each.Value.Made.Result))];
        }
    }

    /// <summary>What is done with a picture as it is given: its path, its size and its pixels row by row, for the while of the call.</summary>
    internal delegate void PictureGiven(string path, Extent16<ImagePixels> size, ReadOnlySpan<RgbaPixel> pixels);

    /// <summary>
    /// Does <paramref name="given"/> with every picture given from now on whose path <paramref name="pictures"/> takes,
    /// on the thread that gives it, before the picture is written. Declared before the pictures are given.
    /// </summary>
    internal void WhenGiven(Func<string, bool> pictures, PictureGiven given)
    {
        ArgumentNullException.ThrowIfNull(pictures);
        ArgumentNullException.ThrowIfNull(given);
        lock (_writtenGate)
            _whenGiven = [.. _whenGiven, (pictures, given)];
    }

    /// <summary>
    /// Keeps, as given, every picture given from now on whose path <paramref name="pictures"/> takes, for a part that
    /// reads it back once others are done (<see cref="ReadPicture"/>). Declared before the pictures are given.
    /// </summary>
    internal void KeepForReading(Func<string, bool> pictures) =>
        WhenGiven(pictures, (path, size, pixels) => _kept.TryAdd(path, (size, pixels.ToArray())));

    /// <summary>The pixels of the picture given at <paramref name="path"/>, as given: the reader's own copy, to change as it will.</summary>
    /// <exception cref="InvalidOperationException">
    /// No picture is kept at the path: none was given there, or no part that reads pictures back declared it
    /// (<see cref="KeepForReading"/>).
    /// </exception>
    internal RgbaPixel[] ReadPicture(string path, out Extent16<ImagePixels> size)
    {
        ThrowIfFailed();
        if (!_kept.TryGetValue(path, out var kept))
            throw new InvalidOperationException($"No picture is kept at {path} to read back: none was given there, or no part that reads pictures back declared it.");
        size = kept.Size;
        return [.. kept.Pixels];
    }

    /// <summary>The greys of the map of regions written at <paramref name="path"/> (<see cref="RegionMapOf"/>), one a pixel.</summary>
    /// <exception cref="InvalidOperationException">No map of regions is written at the path.</exception>
    internal byte[] ReadRegionMap(string path)
    {
        lock (_writtenGate)
        {
            return _regionMaps.TryGetValue(path, out var map) && !_sharedRegionMaps.ContainsKey(path)
                ? [.. map.Greys]
                : throw new InvalidOperationException($"No map of regions is written at {path}.");
        }
    }

    /// <summary>Waits for every file given to be written, and fails with every writing that failed.</summary>
    internal void Finish()
    {
        Task[] writings;
        lock (_writtenGate)
            writings = [.. _writings];
        Task.WaitAll(writings);
    }

    /// <summary>
    /// Writes a picture of <paramref name="width"/> by <paramref name="height"/> pixels, given row by row: one the game
    /// shows. Where the tree refuses copies, a picture is drawn once (#1635, #4749): a picture with the same size and
    /// pixels as one given before, at its own path or at another, is refused. What goes with a picture, written beside it
    /// or over a layout (its front part, what of it gives off light, what glows), is not a picture of its own and is
    /// written by <see cref="WriteMap"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">The tree refuses copies, and the same picture was given before.</exception>
    /// <exception cref="InvalidOperationException">A different picture was already written at the path.</exception>
    internal void WritePicture(string path, int width, int height, ReadOnlySpan<RgbaPixel> pixels)
    {
        CheckPicture(path, width, height, pixels);
        if (_drawn is not null)
        {
            var picture = (width, height, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels))));
            if (!_drawn.TryAdd(picture, path))
            {
                string first = _drawn[picture];
                throw new InvalidDataException(first == path
                    ? $"The picture {path} ({width} by {height}) was drawn twice. A picture is drawn once (#1635, #4749): " +
                      "whatever shows it again names the picture already drawn."
                    : $"The picture {path} ({width} by {height}) has the same pixels, pixel for pixel, as the picture {first}, " +
                      "drawn before it. A picture is drawn once (#1635, #4749): whatever shows these pixels names the picture " +
                      "drawn first.");
            }
        }

        Give(path, width, height, pixels);
    }

    /// <summary>
    /// Writes a map of <paramref name="width"/> by <paramref name="height"/> pixels, given row by row: what goes with a
    /// picture, beside it (<see cref="MapPath"/>, <see cref="FrontPath"/>, <see cref="EmissionPath"/>) or over a layout,
    /// and is shown only with it. Two maps may be alike, as two different pictures may have the same part in front.
    /// </summary>
    /// <exception cref="InvalidOperationException">A different map was already written at the path.</exception>
    internal void WriteMap(string path, int width, int height, ReadOnlySpan<RgbaPixel> pixels)
    {
        CheckPicture(path, width, height, pixels);
        Give(path, width, height, pixels);
    }

    /// <exception cref="ArgumentException">The pixels are not as many as the size holds, or the path is not one within the tree.</exception>
    private static void CheckPicture(string path, int width, int height, ReadOnlySpan<RgbaPixel> pixels)
    {
        if (pixels.Length != width * height)
            throw new ArgumentException($"The picture {path} is {width} by {height} but has {pixels.Length} pixels.", nameof(pixels));
        CheckPath(path);
    }

    /// <summary>Takes a picture or map, checked, to be written: tells those who take what is given, and writes it.</summary>
    private void Give(string path, int width, int height, ReadOnlySpan<RgbaPixel> pixels)
    {
        var size = new Extent16<ImagePixels>(width, height);
        foreach ((Func<string, bool> taken, PictureGiven given) in Volatile.Read(ref _whenGiven))
        {
            if (taken(path))
                given(path, size, pixels);
        }
        int count = pixels.Length;
        RgbaPixel[] copy = ArrayPool<RgbaPixel>.Shared.Rent(count);
        pixels.CopyTo(copy);
        Write(path, () => Encoded(size, copy.AsSpan(0, count)), () => ArrayPool<RgbaPixel>.Shared.Return(copy));
    }

    /// <summary>The picture of <paramref name="size"/> with <paramref name="pixels"/> encoded, once for all its writings.</summary>
    private byte[] Encoded(Extent16<ImagePixels> size, ReadOnlySpan<RgbaPixel> pixels)
    {
        var picture = (size.X, size.Y, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels))));
        // Two threads may encode the same picture at once; both make the same bytes, and the first kept is used.
        return _encodedPictures.TryGetValue(picture, out byte[]? encoded)
            ? encoded
            : _encodedPictures.GetOrAdd(picture, RgbaPng.Encode(size, pixels, Buffers));
    }

    /// <summary>
    /// The path of the part of the picture at <paramref name="picture"/> that lies in front of the things standing in a
    /// room, which lies beside it: a picture of a room's tiles has one where some of it is drawn over what stands there.
    /// </summary>
    internal static string FrontPath(string picture) => picture.EndsWith(".png", StringComparison.Ordinal)
        ? picture[..^4] + ".front.png"
        : throw new ArgumentException($"A front part lies beside a picture, which {picture} is not.", nameof(picture));

    /// <summary>
    /// The path of the emission map that lies beside the picture at <paramref name="picture"/>: the picture's own pixels
    /// where it gives off light of its own, clear elsewhere (the experiment of #3999).
    /// </summary>
    internal static string EmissionPath(string picture) => MapPath(picture, "emission");

    /// <summary>
    /// The path of the map named <paramref name="map"/> that lies beside the picture at <paramref name="picture"/>, as
    /// the game's content library looks for it (<c>ContentLibrary.LoadMapOf</c>): its name before the picture's ending.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="picture"/> is not a picture.</exception>
    internal static string MapPath(string picture, string map) => picture.EndsWith(".png", StringComparison.Ordinal)
        ? picture[..^4] + $".{map}.png"
        : throw new ArgumentException($"A map lies beside a picture, which {picture} is not.", nameof(picture));

    /// <summary>The most regions a picture's map of regions tells apart.</summary>
    internal const int MostRegions = 256;

    /// <summary>The path of the map of regions that lies beside the picture at <paramref name="picture"/>.</summary>
    internal static string RegionMapPath(string picture) => picture.EndsWith(".png", StringComparison.Ordinal)
        ? picture[..^4] + ".regions.png"
        : throw new ArgumentException($"A map of regions lies beside a picture, which {picture} is not.", nameof(picture));

    /// <summary>
    /// Gives the map of regions of the picture at <paramref name="picture"/>: a map of the same size in greys, each pixel
    /// as far from white as the number of the region the picture's pixel there lies in, so the first region is white.
    /// What changes a picture's colours where it is drawn reads it to tell apart two parts of the picture that have one
    /// colour and are changed differently. A map of the first region alone tells nothing apart, and none is written:
    /// a picture with no map reads as all in the first region. The maps are written together (<see cref="WriteRegionMaps"/>),
    /// each the same map once.
    /// </summary>
    /// <exception cref="InvalidDataException">A region's number is not one a map can hold.</exception>
    /// <exception cref="InvalidOperationException">A different map was already given for the picture.</exception>
    internal void WriteRegionMap(string picture, int width, int height, ReadOnlySpan<int> regions)
    {
        if (regions.Length != width * height)
            throw new ArgumentException($"The picture {picture} is {width} by {height} but has {regions.Length} regions.", nameof(regions));
        var greys = new byte[regions.Length];
        bool tellsApart = false;
        for (int pixel = 0; pixel < regions.Length; pixel++)
        {
            int region = regions[pixel];
            if (region < 0 || region >= MostRegions)
                throw new InvalidDataException($"The picture {picture} has a pixel in the region {region}; a map of regions holds 0 through {MostRegions - 1}.");
            greys[pixel] = (byte)(MostRegions - 1 - region);
            tellsApart |= region != 0;
        }

        if (!tellsApart)
            return;
        string path = RegionMapPath(picture);
        string content = $"{width}x{height}:{Convert.ToHexString(SHA256.HashData(greys))}";
        lock (_writtenGate)
        {
            if (_regionMaps.TryGetValue(path, out var given) && given.Content != content)
                throw new InvalidOperationException($"Two different maps of regions were given for the picture {picture}.");
            _regionMaps[path] = (width, height, greys, content);
        }
    }

    /// <summary>
    /// Writes every map of regions given, in greys, one value a pixel: each map once, at the path beside the first of
    /// its pictures by name, and the rest of its pictures listed as sharing it (<see cref="SharedRegionMapsPath"/>), as
    /// a boss's pose drawn in each of its states of colour shares one map. Written once every picture that has a map has
    /// given it, before anything reads one.
    /// </summary>
    internal void WriteRegionMaps()
    {
        (string Path, int Width, int Height, byte[] Greys, string Content)[] maps;
        lock (_writtenGate)
            maps = [.. _regionMaps.Select(each => (each.Key, each.Value.Width, each.Value.Height, each.Value.Greys, each.Value.Content))];
        var shared = new JsonObject();
        foreach (var alike in maps.GroupBy(map => map.Content))
        {
            var ordered = alike.OrderBy(map => map.Path, StringComparer.Ordinal).ToArray();
            var first = ordered[0];
            var size = new Extent16<ImagePixels>(checked((ushort)first.Width), checked((ushort)first.Height));
            CheckPath(first.Path);
            Write(first.Path, () => RgbaPng.EncodeGrey(size, first.Greys, Buffers));
            foreach (var other in ordered.Skip(1))
            {
                lock (_writtenGate)
                    _sharedRegionMaps[other.Path] = first.Path;
            }
        }

        foreach (KeyValuePair<string, string> pair in _sharedRegionMaps.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            shared[pair.Key] = pair.Value;
        WriteData(SharedRegionMapsPath, new JsonObject { ["maps"] = shared });
    }

    /// <summary>
    /// The path the map of regions of the picture at <paramref name="picture"/> is written at, once the maps are written:
    /// beside it, or another picture's that it shares. A picture with no map has none at either.
    /// </summary>
    internal string RegionMapOf(string picture)
    {
        string beside = RegionMapPath(picture);
        lock (_writtenGate)
            return _sharedRegionMaps.GetValueOrDefault(beside, beside);
    }

    /// <summary>Writes a data file.</summary>
    /// <exception cref="InvalidOperationException">Different data was already written at the path.</exception>
    internal void WriteData(string path, JsonObject data)
    {
        ArgumentNullException.ThrowIfNull(data);
        EngineDefaults.Check(path, data);
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
            data.WriteTo(writer);
        Write(path, stream.ToArray());
    }

    /// <summary>Writes a file's bytes, once; writing the same bytes again changes nothing.</summary>
    private void Write(string path, byte[] bytes)
    {
        CheckPath(path);
        Write(path, () => bytes);
    }

    /// <summary>The buffers pictures are encoded with on the calling thread.</summary>
    private static RgbaPngBuffers Buffers => t_buffers ??= new RgbaPngBuffers();

    /// <exception cref="ArgumentException"><paramref name="path"/> is not a path within the tree with forward slashes.</exception>
    private static void CheckPath(string path)
    {
        if (path.Contains('\\') || path.StartsWith('/') || path.Contains(".."))
            throw new ArgumentException($"An asset is named by its path within the tree, with forward slashes: {path}", nameof(path));
    }

    /// <summary>
    /// Takes the file at <paramref name="path"/>, whose bytes <paramref name="make"/> makes, and writes it on another
    /// thread, once: a second file given at the path is made too, and must have the same bytes as the first.
    /// <paramref name="done"/> is called once the bytes are made and dealt with, whatever happened.
    /// </summary>
    /// <exception cref="InvalidOperationException">(From the writing) A different file was already given at the path.</exception>
    private void Write(string path, Func<byte[]> make, Action? done = null)
    {
        ThrowIfFailed();
        var making = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var onDisk = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        bool isFirst;
        Task<string> firstMade;
        int count = 0;
        lock (_writtenGate)
        {
            isFirst = !_written.TryGetValue(path, out var given);
            if (isFirst)
            {
                _written[path] = (making.Task, onDisk.Task);
                count = _written.Count;
                _writings.Add(onDisk.Task);
            }
            else
            {
                _writings.Add(making.Task);
            }
            firstMade = isFirst ? making.Task : given.Made;
        }

        _waiting.Add(() =>
        {
            try
            {
                byte[] bytes = make();
                string content = Convert.ToHexString(SHA256.HashData(bytes));
                if (!isFirst)
                {
                    if (firstMade.GetAwaiter().GetResult() != content)
                        throw new InvalidOperationException($"Two different files were written as the asset {path}.");
                    making.SetResult(content);
                }
                else
                {
                    making.SetResult(content);
                    string full = Path.Combine(_root, path.Replace('/', Path.DirectorySeparatorChar));
                    FolderWrites folder = _folders.GetOrAdd(Path.GetDirectoryName(full)!, made => new FolderWrites(this, made));
                    if (folder.Give(new FileWrite(full, bytes, onDisk, count)))
                        _foldersWaiting.Add(folder);
                }
            }
            catch (Exception exception)
            {
                Interlocked.CompareExchange(ref _failure, exception, null);
                making.TrySetException(exception);
                onDisk.TrySetException(exception);
            }
            finally
            {
                done?.Invoke();
            }
        });
    }

    /// <summary>A file made and waiting to be put on the disk.</summary>
    /// <param name="Full">Its full path.</param>
    /// <param name="Bytes">Its bytes.</param>
    /// <param name="OnDisk">Done once it is on the disk.</param>
    /// <param name="Count">How many files had been given when it was.</param>
    private sealed partial record FileWrite(string Full, byte[] Bytes, TaskCompletionSource OnDisk, int Count);

    /// <summary>
    /// One folder of the tree and the files waiting to be put in it. The disk adds one file to a folder at a time: threads
    /// creating files in one folder at once wait on each other, and in turn hold up every thread making files, so a
    /// folder's files are put in by one thread at a time, while the folders are filled at once.
    /// </summary>
    private sealed partial class FolderWrites(EngineAssetTree tree, string folder)
    {
        /// <summary>The files waiting, in the order they were made.</summary>
        private readonly ConcurrentQueue<FileWrite> _waiting = new();

        /// <summary>Whether the folder has been made on the disk; only the thread putting its files in reads it.</summary>
        private bool _made;

        /// <summary>1 while the folder is waiting for a disk writer or held by one, 0 while it is not.</summary>
        private int _held;

        /// <summary>
        /// Gives the folder <paramref name="file"/>; true when the folder was idle and must now be given to a disk writer,
        /// false when one already holds it, or is to, and will put the file in.
        /// </summary>
        internal bool Give(FileWrite file)
        {
            _waiting.Enqueue(file);
            return Interlocked.CompareExchange(ref _held, 1, 0) == 0;
        }

        /// <summary>
        /// Puts in every file waiting, and every file given while it does, then lets the folder go: a file given as it
        /// lets go is put in by this thread too, as the folder is not given to another.
        /// </summary>
        internal void PutWaiting()
        {
            do
            {
                while (_waiting.TryDequeue(out FileWrite? file))
                    Put(file);
                Volatile.Write(ref _held, 0);
            }
            while (!_waiting.IsEmpty && Interlocked.CompareExchange(ref _held, 1, 0) == 0);
        }

        /// <summary>Puts <paramref name="file"/> on the disk: one create, with its whole length given at once, and one write.</summary>
        private void Put(FileWrite file)
        {
            try
            {
                if (!_made)
                {
                    Directory.CreateDirectory(folder);
                    _made = true;
                }
                using (Microsoft.Win32.SafeHandles.SafeFileHandle handle = File.OpenHandle(file.Full, FileMode.CreateNew, FileAccess.Write,
                    FileShare.None, FileOptions.None, file.Bytes.Length))
                    RandomAccess.Write(handle, file.Bytes, 0);
                tree._onWritten?.Invoke(file.Count);
                file.OnDisk.SetResult();
            }
            catch (Exception exception)
            {
                Interlocked.CompareExchange(ref tree._failure, exception, null);
                file.OnDisk.SetException(exception);
            }
        }
    }

    /// <summary>Fails with the first failure of a writing, if one has failed.</summary>
    private void ThrowIfFailed()
    {
        if (Volatile.Read(ref _failure) is { } failure)
            ExceptionDispatchInfo.Throw(failure);
    }
}

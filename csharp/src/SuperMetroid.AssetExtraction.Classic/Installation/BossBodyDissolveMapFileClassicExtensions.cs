using System.Collections.Immutable;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Enemies.BossBodies;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Installation;

/// <summary>The members of <see cref="BossBodyDissolveMapFile"/> only the classic game's installation uses.</summary>
internal static partial class BossBodyDissolveMapFileClassicExtensions
{
    extension(BossBodyDissolveMapFile)
    {
        /// <summary>The map file under the content directory <paramref name="content"/>.</summary>
        internal static string PathIn(string content) =>
            Path.Combine(content, GameInstallationLayout.DissolveMapDirectoryName, BossBodyDissolveMapFile.FileName);

        /// <summary>Encodes <paramref name="maps"/>, each by its tag, in the order given.</summary>
        /// <exception cref="ArgumentException">A tag is named twice.</exception>
        internal static byte[] Encode(IEnumerable<KeyValuePair<string, PictureDissolve>> maps)
        {
            Ensure.NotNull(maps);
            var documents = new Dictionary<string, BossBodyDissolveMapFile.MapDocument>(StringComparer.Ordinal);
            foreach ((string tag, PictureDissolve map) in maps)
            {
                if (!documents.TryAdd(tag, BossBodyDissolveMapFile.Encoded(Ensure.NotNull(map))))
                    throw new ArgumentException($"Dissolve map {tag} is named twice.", nameof(maps));
            }
            return JsonSerializer.SerializeToUtf8Bytes(new BossBodyDissolveMapFile.Document(BossBodyDissolveMapFile.Version, documents), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Installation.BossBodyDissolveMapFile.Document>(BossBodyDissolveMapFile.Options));
        }

        /// <summary>One map's runs.</summary>
        private static BossBodyDissolveMapFile.MapDocument Encoded(PictureDissolve map)
        {
            Extent16<ImagePixels> size = map.Size;
            ImmutableArray<DissolvingPixel?> pixels = map.Pixels;
            var rows = new int[size.Y][][];
            var runs = new List<int[]>();
            for (int y = 0; y < size.Y; y++)
            {
                runs.Clear();
                int start = 0;
                for (int x = 1; x <= size.X; x++)
                {
                    if (x < size.X && pixels[(y * size.X) + x] == pixels[(y * size.X) + start])
                        continue;
                    runs.Add(pixels[(y * size.X) + start] is { } pixel ? [pixel.Band, pixel.ErasedAfterSteps, x - start] : [x - start]);
                    start = x;
                }
                rows[y] = [.. runs];
            }
            return new BossBodyDissolveMapFile.MapDocument(size, rows);
        }

        /// <summary>Every map <paramref name="bytes"/>, the map file, holds, by tag.</summary>
        /// <param name="bytes">The map file.</param>
        /// <param name="name">Names the file in a failure.</param>
        /// <exception cref="InvalidDataException">
        /// The file is malformed or of another revision, or a map's row is missing, its runs do not cover exactly its width or a
        /// run names a band and steps no dissolving or kept pixel holds.
        /// </exception>
        internal static Dictionary<string, PictureDissolve> Decode(byte[] bytes, string name)
        {
            BossBodyDissolveMapFile.Document document = JsonAssetDocument.Read(new MemoryStream(bytes, writable: false), ClassicJson.Info<BossBodyDissolveMapFile.Document>(BossBodyDissolveMapFile.Options), $"dissolve maps {name}");
            if (document.Version != BossBodyDissolveMapFile.Version)
                throw new InvalidDataException($"Dissolve maps {name} have revision {document.Version}, not {BossBodyDissolveMapFile.Version}.");
            if (document.Maps is null)
                throw new InvalidDataException($"Dissolve maps {name} list no maps.");
            var maps = new Dictionary<string, PictureDissolve>(StringComparer.Ordinal);
            foreach ((string tag, BossBodyDissolveMapFile.MapDocument map) in document.Maps)
                maps.Add(tag, BossBodyDissolveMapFile.Decoded($"{name} map {tag}", map));
            return maps;
        }

        /// <summary>One map's pixels.</summary>
        /// <exception cref="InvalidDataException">A row is missing, its runs do not cover exactly the map's width, or a run is invalid.</exception>
        private static PictureDissolve Decoded(string name, BossBodyDissolveMapFile.MapDocument map)
        {
            Extent16<ImagePixels> size = map.Size;
            if (map.Rows is null || map.Rows.Length != size.Y)
                throw new InvalidDataException($"Dissolve map {name} does not hold {size.Y} rows, the height of its picture.");
            var pixels = new DissolvingPixel?[size.X * size.Y];
            for (int y = 0; y < size.Y; y++)
            {
                int[][] runs = map.Rows[y] ?? throw new InvalidDataException($"Dissolve map {name} has no row {y}.");
                int x = 0;
                foreach (int[] run in runs)
                {
                    DissolvingPixel? pixel;
                    int count;
                    switch (run)
                    {
                        case [int kept]:
                            pixel = null;
                            count = kept;
                            break;
                        case [int band, int steps, int erased] when band >= 0 && steps >= 1:
                            pixel = new DissolvingPixel(band, steps);
                            count = erased;
                            break;
                        default:
                            throw new InvalidDataException(
                                $"Dissolve map {name} row {y} has run [{string.Join(", ", run)}] at {x}: not a kept run or a band and steps erasing it.");
                    }
                    if (count <= 0 || x + count > size.X)
                        throw new InvalidDataException($"Dissolve map {name} row {y} has a run of {count} pixels at {x}, outside its {size.X} pixels.");
                    pixels.AsSpan((y * size.X) + x, count).Fill(pixel);
                    x += count;
                }
                if (x != size.X)
                    throw new InvalidDataException($"Dissolve map {name} row {y} covers {x} of its {size.X} pixels.");
            }
            return new PictureDissolve(size, [.. pixels]);
        }
    }
}

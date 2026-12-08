using System.Collections.Immutable;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The members of <see cref="SpriteSheetFile"/> only the classic game's installation uses.</summary>
public static partial class SpriteSheetFileClassicExtensions
{
    extension(SpriteSheetFile)
    {
        /// <summary>
        /// Cuts a sheet manifest's frames from the sheet's image, of the manifest's size, whose pixels and maps
        /// <paramref name="decode"/> produces when the image is first drawn (#1430).
        /// </summary>
        /// <param name="document">The sheet's manifest: its image's size, frame list and shades.</param>
        /// <param name="name">The sheet's installed name.</param>
        /// <param name="decode">Produces the image's pixels and maps.</param>
        /// <exception cref="InvalidDataException">The manifest names an empty image, or places a frame off the image.</exception>
        public static SpriteSheet Load(InstalledSheetDocument document, string name, Func<SpriteImagePixels> decode)
        {
            Ensure.NotNull(document);
            Ensure.NotNull(decode);
            SpriteImage image;
            try
            {
                image = new SpriteImage(name, document.Size, SpriteSheetFile.ColoursOf(document), decode);
            }
            catch (ArgumentException error)
            {
                throw new InvalidDataException($"Sprite sheet {name}: {error.Message}", error);
            }
            return SpriteSheetFile.CutFrames(document, name, image);
        }

        /// <summary>Reads and checks a sheet manifest.</summary>
        /// <exception cref="InvalidDataException">The manifest is malformed or of another revision.</exception>
        internal static InstalledSheetDocument ReadDocument(Stream manifest, string name)
        {
            InstalledSheetDocument document = JsonAssetDocument.Read(manifest, ClassicJson.Info<InstalledSheetDocument>(SpriteSheetFile.Options), $"sprite sheet {name}");
            if (document.Version != SpriteSheetFile.Version)
                throw new InvalidDataException($"Sprite sheet {name} has manifest revision {document.Version}, not {SpriteSheetFile.Version}.");
            return document;
        }

        /// <summary>The shades the image is pre-coloured in and its scene's backdrop, as a sheet manifest names them by colour key (#1633).</summary>
        /// <exception cref="InvalidDataException">
        /// A shade lists no colours, or a shade or the backdrop names a colour not written as <c>#rrggbb</c>, a negative region,
        /// or one key twice.
        /// </exception>
        internal static PictureColours ColoursOf(InstalledSheetDocument document)
        {
            Ensure.NotNull(document);
            var shades = ImmutableDictionary.CreateBuilder<PictureShade, PictureRecolouring>();
            foreach ((string key, InstalledSheetShadeDocument? shade) in document.Shades ?? [])
            {
                string context = $"Sprite sheet shade {key}";
                if (shade is null || shade.Substitutions is not { } substitutions)
                    throw new InvalidDataException($"{context} lists no colours.");
                try
                {
                    shades.Add(PictureShade.FromKey(key), new PictureRecolouring([.. substitutions.Select(substitution =>
                        (substitution ?? throw new InvalidDataException($"{context} names a null colour.")).ToSubstitution(context))])
                    {
                        Blends = shade.Blends,
                    });
                }
                catch (ArgumentException error)
                {
                    throw new InvalidDataException($"{context}: {error.Message}", error);
                }
            }
            return new PictureColours
            {
                Backdrop = document.Backdrop?.ToKey("Sprite sheet backdrop"),
                Shades = shades.ToImmutable(),
            };
        }

        /// <summary>Cuts a manifest's frames from the sheet image and keeps the names of the frames that show nothing.</summary>
        /// <exception cref="InvalidDataException">
        /// The manifest lists no frames, a null frame, places a frame off the image, or names a frame that shows nothing twice,
        /// as null, or as a pictured frame too.
        /// </exception>
        internal static SpriteSheet CutFrames(InstalledSheetDocument document, string name, SpriteImage image)
        {
            var frames = new Dictionary<string, SpriteSheetFrame>(StringComparer.Ordinal);
            foreach ((string frameName, InstalledSheetFrameDocument frame) in document.Frames)
                frames.Add(frameName, SpriteSheetFile.Cut(image, name, frameName, frame));
            var blanks = new HashSet<string>(StringComparer.Ordinal);
            foreach (string blank in document.Blank ?? [])
            {
                if (frames.ContainsKey(blank))
                    throw new InvalidDataException($"Sprite sheet {name} frame {blank} is pictured and shows nothing.");
                if (!blanks.Add(blank))
                    throw new InvalidDataException($"Sprite sheet {name} names frame {blank} as showing nothing twice.");
            }
            return new SpriteSheet(image, frames, blanks);
        }

        /// <summary>Cuts one frame from the sheet image.</summary>
        private static SpriteSheetFrame Cut(SpriteImage image, string sheet, string name, InstalledSheetFrameDocument document)
        {
            try
            {
                return new SpriteSheetFrame(image, document.Corner, document.Size, document.Origin)
                {
                    Depth = document.Depth,
                    Blends = document.Blends,
                };
            }
            catch (ArgumentException error)
            {
                throw new InvalidDataException($"Sprite sheet {sheet} frame {name}: {error.Message}", error);
            }
        }
    }

    extension(SpriteSheet sheet)
    {
        /// <summary>The names of the sheet's pictured frames.</summary>
        internal IEnumerable<string> FrameNames => sheet.frames.Keys;

        /// <summary>The names of the frames the sheet holds as showing nothing (#1513).</summary>
        internal IEnumerable<string> BlankFrameNames => sheet.blanks;

        /// <summary>
        /// Whether the sheet holds exactly the frames named <paramref name="names"/>, each either pictured or as one that
        /// shows nothing.
        /// </summary>
        public bool HoldsExactly(IEnumerable<string> names) =>
            sheet.FrameNames.Concat(sheet.BlankFrameNames).ToHashSet(StringComparer.Ordinal).SetEquals(names);
    }
}

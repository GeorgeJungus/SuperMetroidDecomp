using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map;
using SuperMetroid.Core.Frontend.Map.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads and writes the installed map-arrow document.</summary>
public static partial class MapArrowFile
{

    /// <summary>Compiles a parsed document, as <see cref="Read"/> does after parsing.</summary>
    internal static MapArrowPresentation Compile(MapArrowDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != MapArrowFormat.Version || document.Arrows is null || document.Arrows.Count != MapScrollControls.Directions.Length)
            throw new InvalidDataException($"Map arrows require version {MapArrowFormat.Version} and Left/Right/Up/Down definitions.");
        return new(Require(MapScrollDirection.Left), Require(MapScrollDirection.Right), Require(MapScrollDirection.Up),
            Require(MapScrollDirection.Down));
        MapArrowVisual Require(MapScrollDirection direction)
        {
            string name = MapScrollDirectionKeys.Installed.Of(direction);
            if (!document.Arrows.TryGetValue(name, out var entry) || entry is null || entry.X is < 0 or > 255 || entry.Y is < 0 or > 223)
                throw new InvalidDataException($"Map arrow {name} requires screen X=0..255/Y=0..223.");
            return new(entry.Position);
        }
    }
}

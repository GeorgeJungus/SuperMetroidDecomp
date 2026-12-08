using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>Reads and writes the installed world-map label anchors.</summary>
public static partial class WorldMapLabelFile
{

    /// <summary>Compiles a parsed document, as <see cref="Read"/> does after parsing.</summary>
    internal static WorldMapLabelPositions Compile(WorldMapLabelDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != WorldMapLabelFormat.Version || document.Areas is null || document.Areas.Count != 6)
            throw new InvalidDataException("World-map labels require version 1 and exactly the six Zebes areas.");
        Offset16<ScreenPixels> RequireArea(AreaId area)
        {
            string name = AreaIdKeys.Installed.Of(area);
            if (!document.Areas.TryGetValue(name, out var point) ||
                point.X is < 1 or > 255 || point.Y is < 1 or > 223)
                throw new InvalidDataException($"World-map label {name} requires X=1..255 and Y=1..223.");
            return point;
        }
        return new(RequireArea(AreaId.Crateria), RequireArea(AreaId.Brinstar), RequireArea(AreaId.Norfair),
            RequireArea(AreaId.WreckedShip), RequireArea(AreaId.Maridia), RequireArea(AreaId.Tourian));
    }
}

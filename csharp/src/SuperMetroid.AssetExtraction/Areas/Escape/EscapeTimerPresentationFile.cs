using SuperMetroid.Core;
using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>Reads the escape timer's installed layout document into the layout the game draws with (#1502).</summary>
public static partial class EscapeTimerPresentationFile
{

    /// <summary>Compiles a parsed document, as <see cref="Load"/> does after parsing.</summary>
    internal static EscapeTimerPresentation Compile(EscapeTimerPresentationDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != EscapeTimerLayoutDefinitions.Version || document.Anchors is null ||
            document.DigitSpacing is < -256 or > 255)
            throw new InvalidDataException($"Escape timer presentation requires version {EscapeTimerLayoutDefinitions.Version}, valid anchors and spacing.");
        if (document.Anchors.Count != EscapeTimerLayoutDefinitions.Anchors.Count ||
            EscapeTimerLayoutDefinitions.Anchors.Any(anchor => !document.Anchors.ContainsKey(EscapeTimerLayoutNames.AnchorName(anchor))))
            throw new InvalidDataException("Escape timer presentation requires Label, Minutes, Seconds and Centiseconds anchors exactly once.");

        var anchors = new Dictionary<EscapeTimerAnchor, Offset16<ScreenPixels>>();
        foreach (EscapeTimerAnchor anchor in EscapeTimerLayoutDefinitions.Anchors)
        {
            Offset16<ScreenPixels> point = document.Anchors[EscapeTimerLayoutNames.AnchorName(anchor)];
            if (point.X is < -256 or > 255 || point.Y is < -224 or > 223)
                throw new InvalidDataException($"Escape timer anchor {anchor} is outside the supported screen-relative range.");
            anchors.Add(anchor, point);
        }
        return new(anchors, document.DigitSpacing);
    }
}

using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>
/// Extracts what Kraid's fingernails, Crocomire's volley and the opening cinematic's egg shell read past their data,
/// decoded from the player's cartridge (#1500), and loads it as the boss and intro overread services.
/// </summary>
public static partial class BossAndIntroOverreadFiles
{

    /// <summary>Builds every service from a validated document.</summary>
    /// <exception cref="InvalidDataException">The document has an unsupported version or a value out of its range.</exception>
    internal static BossAndIntroOverreadServices Services(BossAndIntroOverreadDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != BossAndIntroOverreadFormat.Version)
            throw new InvalidDataException("Boss and intro overread file has an unsupported version.");
        BossAndIntroOverreadDocument.ContourRecord contour = document.KraidNailPastLedges;
        IReadOnlyList<BossAndIntroOverreadDocument.FallStep> steps = document.ShellFragmentFallPastCurve;
        if (!IsSignedWord(contour.LeftOffset) || !IsSignedWord(contour.Bound) || !IsSignedWord(document.CrocomireLastShotGradient))
            throw new InvalidDataException("Boss and intro overread file holds a word outside its range.");
        var fall = new List<SignedSixteenSixteen>();
        foreach (BossAndIntroOverreadDocument.FallStep step in steps)
            fall.Add(SignedSixteenSixteen.FromPixels(step.Pixels));
        if (fall.Count == 0)
            throw new InvalidDataException("Boss and intro overread file holds no shell fragment steps.");
        return new BossAndIntroOverreadServices(
            new KraidNailPastLedges(contour.LeftOffset, contour.Bound),
            new CrocomireLastShotGradient(document.CrocomireLastShotGradient),
            new ShellFragmentFallPastCurve(fall));
    }

    /// <summary>Whether a decoded value fits a signed word.</summary>
    private static bool IsSignedWord(int value) => value is >= short.MinValue and <= short.MaxValue;
}

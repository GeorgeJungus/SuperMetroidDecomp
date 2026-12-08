using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>Editable OAM compositions of the Japanese text's next-page arrow (#1655), independent of its cadence and position.</summary>
public sealed partial class IntroNextPageArrowSpritePresentation : ICinematicSpriteFrames
{
    /// <summary>Validated arrow compositions keyed by the pose that shows them.</summary>
    private readonly Dictionary<CinematicSpritePose, SpriteComposition> frames;

    /// <inheritdoc/>
    CinematicSpriteFamily ICinematicSpriteFrames.Family => CinematicSpriteFamily.IntroNextPageArrow;

    /// <inheritdoc/>
    IReadOnlyDictionary<CinematicSpritePose, SpriteComposition> ICinematicSpriteFrames.Frames => frames;

    /// <summary>Retains the three validated frames after JSON compilation.</summary>
    private IntroNextPageArrowSpritePresentation(Dictionary<CinematicSpritePose, SpriteComposition> frames) =>
        this.frames = frames;

    /// <summary>Loads and validates the arrow's three visual frames.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The compiled presentation keyed by the poses the arrow shows.</returns>
    /// <exception cref="InvalidDataException">The JSON, version, frame set, or sprite parts are invalid.</exception>
    internal static IntroNextPageArrowSpritePresentation Compile(IntroNextPageArrowSpriteDocument document)
    {
        Ensure.NotNull(document);
        IReadOnlyList<CinematicSpriteFrameDefinition> definitions = IntroNextPageArrowSpriteDefinitions.Frames;
        if (document.Version != IntroNextPageArrowSpriteFormat.Version ||
            document.Frames is null || document.Frames.Count != definitions.Count)
            throw new InvalidDataException("The intro next-page arrow requires its three named visual frames.");
        var frames = new Dictionary<CinematicSpritePose, SpriteComposition>();
        foreach (CinematicSpriteFrameDefinition definition in definitions)
        {
            if (!document.Frames.TryGetValue(definition.Name, out SpriteVisualPart[]? visual) || visual is null)
                throw new InvalidDataException($"Intro next-page arrow frame {definition.Name} is missing.");
            frames.Add(definition.Pose, IntroCinematicSpriteCompiler.Compile(visual, definition.Name));
        }
        return new IntroNextPageArrowSpritePresentation(frames);
    }
}

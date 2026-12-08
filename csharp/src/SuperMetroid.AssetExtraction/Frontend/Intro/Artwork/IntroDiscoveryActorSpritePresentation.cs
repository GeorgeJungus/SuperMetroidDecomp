using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>Editable SR388 egg and baby OAM art; animation and motion remain compiled.</summary>
public sealed partial class IntroDiscoveryActorSpritePresentation : ICinematicSpriteFrames
{
    /// <summary>Validated egg, remnant, and baby compositions keyed by the poses that show them.</summary>
    private readonly Dictionary<CinematicSpritePose, SpriteComposition> frames;

    /// <inheritdoc/>
    CinematicSpriteFamily ICinematicSpriteFrames.Family => CinematicSpriteFamily.IntroDiscoveryActor;

    /// <inheritdoc/>
    IReadOnlyDictionary<CinematicSpritePose, SpriteComposition> ICinematicSpriteFrames.Frames => frames;

    /// <summary>Retains the compiled nineteen-frame selection after JSON validation.</summary>
    private IntroDiscoveryActorSpritePresentation(Dictionary<CinematicSpritePose, SpriteComposition> frames) =>
        this.frames = frames;

    /// <summary>Loads and validates all sixteen egg/remnant and three confused-baby visual frames.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The compiled presentation, its compositions keyed by the poses that show them.</returns>
    /// <exception cref="InvalidDataException">The JSON, version, frame set, or sprite parts are invalid.</exception>
    internal static IntroDiscoveryActorSpritePresentation Compile(IntroDiscoveryActorSpriteDocument document)
    {
        Ensure.NotNull(document);
        IReadOnlyList<CinematicSpriteFrameDefinition> definitions =
            IntroDiscoveryActorSpriteDefinitions.Frames;
        if (document.Version != IntroDiscoveryActorSpriteFormat.Version ||
            document.Frames is null || document.Frames.Count != definitions.Count)
            throw new InvalidDataException("Intro discovery actors require nineteen named visual frames.");
        var frames = new Dictionary<CinematicSpritePose, SpriteComposition>();
        foreach (CinematicSpriteFrameDefinition definition in definitions)
        {
            if (!document.Frames.TryGetValue(definition.Name, out SpriteVisualPart[]? visual) ||
                visual is null)
                throw new InvalidDataException($"Intro discovery actor frame {definition.Name} is missing.");
            frames.Add(definition.Pose, IntroCinematicSpriteCompiler.Compile(visual, definition.Name));
        }
        return new IntroDiscoveryActorSpritePresentation(frames);
    }
}

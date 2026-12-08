using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>Editable intro Rinka OAM art, without movement or hit behavior.</summary>
public sealed partial class IntroRinkaSpritePresentation : ICinematicSpriteFrames
{
    /// <summary>Three compiled OAM compositions keyed by the poses that show them.</summary>
    private readonly Dictionary<CinematicSpritePose, SpriteComposition> frames;

    /// <inheritdoc/>
    CinematicSpriteFamily ICinematicSpriteFrames.Family => CinematicSpriteFamily.IntroRinka;

    /// <inheritdoc/>
    IReadOnlyDictionary<CinematicSpritePose, SpriteComposition> ICinematicSpriteFrames.Frames => frames;

    /// <summary>Retains the validated frame lookup produced by the JSON compiler.</summary>
    private IntroRinkaSpritePresentation(Dictionary<CinematicSpritePose, SpriteComposition> frames) =>
        this.frames = frames;

    /// <summary>Validates and compiles all three named intro Rinka frames into independently owned visual compositions.</summary>
    /// <param name="document">The document.</param>
    /// <returns>Artwork whose compositions are keyed by the poses that show them, unaffected by subsequent edits to authoring arrays.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
    /// <exception cref="InvalidDataException">JSON is malformed, contains duplicate properties, has an unsupported version or frame set, or contains invalid OAM visual fields.</exception>
    internal static IntroRinkaSpritePresentation Compile(IntroRinkaSpriteDocument document)
    {
        Ensure.NotNull(document);
        IReadOnlyList<CinematicSpriteFrameDefinition> definitions = IntroRinkaSpriteDefinitions.Frames;
        if (document.Version != IntroRinkaSpriteFormat.Version ||
            document.Frames is null || document.Frames.Count != definitions.Count)
            throw new InvalidDataException("Intro Rinkas require three named visual frames.");
        var frames = new Dictionary<CinematicSpritePose, SpriteComposition>();
        foreach (CinematicSpriteFrameDefinition definition in definitions)
        {
            if (!document.Frames.TryGetValue(definition.Name, out SpriteVisualPart[]? visual) ||
                visual is null)
                throw new InvalidDataException($"Intro Rinka frame {definition.Name} is missing.");
            frames.Add(definition.Pose, IntroCinematicSpriteCompiler.Compile(visual, definition.Name));
        }
        return new IntroRinkaSpritePresentation(frames);
    }
}

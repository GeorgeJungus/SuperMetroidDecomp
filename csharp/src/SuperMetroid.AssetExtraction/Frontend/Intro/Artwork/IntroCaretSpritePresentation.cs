using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>Editable visible OAM composition of the intro caret, independent of its blink script.</summary>
public sealed partial class IntroCaretSpritePresentation : ICinematicSpriteFrames
{
    /// <summary>Compiled visible composition keyed by the pose that shows it.</summary>
    private readonly Dictionary<CinematicSpritePose, SpriteComposition> frames;

    /// <inheritdoc/>
    CinematicSpriteFamily ICinematicSpriteFrames.Family => CinematicSpriteFamily.IntroCaret;

    /// <inheritdoc/>
    IReadOnlyDictionary<CinematicSpritePose, SpriteComposition> ICinematicSpriteFrames.Frames => frames;

    /// <summary>Retains the validated visible-frame lookup.</summary>
    private IntroCaretSpritePresentation(Dictionary<CinematicSpritePose, SpriteComposition> frames) =>
        this.frames = frames;

    /// <summary>Loads and validates the visible caret's OAM composition, rejecting duplicate properties, unsupported schemas, missing frame names, and invalid sprite parts.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The validated presentation, its composition keyed by <see cref="CinematicSpritePose.CaretVisible"/>.</returns>
    internal static IntroCaretSpritePresentation Compile(IntroCaretSpriteDocument document)
    {
        Ensure.NotNull(document);
        var definitions = IntroCaretSpriteDefinitions.Frames;
        if (document.Frames is null ||
            document.Version != IntroCaretSpriteVersion.Current.Revision ||
            document.Frames.Count != definitions.Count)
            throw new InvalidDataException("Opening caret requires its one visible sprite frame.");

        var frames = new Dictionary<CinematicSpritePose, SpriteComposition>();
        foreach (CinematicSpriteFrameDefinition definition in definitions)
        {
            if (!document.Frames.TryGetValue(definition.Name, out SpriteVisualPart[]? visual) ||
                visual is null || visual.Length > IntroCaretSpriteDefinitions.MaximumParts)
                throw new InvalidDataException($"Opening caret frame {definition.Name} is missing or too large.");
            frames.Add(definition.Pose, IntroCinematicSpriteCompiler.Compile(visual, definition.Name));
        }
        return new IntroCaretSpritePresentation(frames);
    }
}

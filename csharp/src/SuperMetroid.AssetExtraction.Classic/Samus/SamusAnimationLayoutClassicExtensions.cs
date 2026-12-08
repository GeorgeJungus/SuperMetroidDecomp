using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusAnimationLayout"/> only the classic game's installation uses.</summary>
internal static partial class SamusAnimationLayoutClassicExtensions
{
    extension(SamusAnimationLayout samusAnimationLayout)
    {
        /// <summary>How many frames <paramref name="animation"/>'s segments span in its layout, the values its last cue carries included.</summary>
        internal static int Length(SamusPoseAnimation animation) =>
            Enumerable.Range(0, Ensure.NotNull(animation).Segments.Count).Sum(segment => SamusAnimationLayout.Span(animation, segment));

        /// <summary>
        /// The frame every frame on or past the cue ending a segment other than an animation's last goes on to, by the
        /// animation's name and the frame's name (#2395): the next value the cue carries, an unnamed run's frame, or the next
        /// segment's first frame once they are behind it. A cue that continues into the next segment goes on without one.
        /// </summary>
        /// <exception cref="InvalidDataException">A cue that continues into the next segment has frames laid out after it.</exception>
        internal Dictionary<string, IReadOnlyDictionary<string, string>> FramesAfterCues() =>
            samusAnimationLayout.programs.ToDictionary(animation => SamusAnimationNameKeys.Installed.Of(animation.Name), animation =>
            {
                var after = new Dictionary<string, string>(StringComparer.Ordinal);
                int start = 0;
                for (int index = 0; index < animation.Segments.Count - 1; index++)
                {
                    SamusAnimationSegment segment = animation.Segments[index];
                    int cue = start + segment.CueFrame;
                    int next = start + SamusAnimationLayout.Span(animation, index);
                    // A lead has no cue: its last frame plays on into the next segment's first.
                    if (segment.End is { } end)
                    {
                        if (end.ContinuesToNextSegment && next != cue + 1)
                            throw new InvalidDataException($"The {animation.Name} animation's {segment.Name} cue continues into the next segment past frames laid out after it.");
                        for (int offset = end.ContinuesToNextSegment ? cue + 1 : cue; offset < next; offset++)
                            after.Add(animation.NameOf(SamusAnimationLayout.FrameAt(animation, offset)), animation.NameOf(SamusAnimationLayout.FrameAt(animation, offset + 1)));
                    }
                    start = next;
                }
                return (IReadOnlyDictionary<string, string>)after;
            }, StringComparer.Ordinal);

        /// <summary>Every program's cue-value steps as the installation holds them, by the animation's name and frame name.</summary>
        internal Dictionary<string, IReadOnlyDictionary<string, SamusOverreadDocument.CueValueStep>> DocumentCueValueSteps() =>
            samusAnimationLayout.programs.ToDictionary(animation => SamusAnimationNameKeys.Installed.Of(animation.Name), animation => samusAnimationLayout.documentCueValueSteps[animation], StringComparer.Ordinal);

        /// <summary>
        /// What every frame past an animation's end that Samus's animation can reach reads, by the animation's name and the
        /// frame's name: the frames reached from every frame of every animation and from every named place landing in it,
        /// followed on as the animation plays (#2048).
        /// </summary>
        internal Dictionary<string, IReadOnlyDictionary<string, SamusOverreadDocument.ReadPast>> ReadsPast()
        {
            var reads = samusAnimationLayout.programs.ToDictionary(animation => animation, _ => new SortedDictionary<int, SamusOverreadDocument.ReadPast>());
            foreach (SamusAnimationLayout.ReachedPlace reached in samusAnimationLayout.Reached())
            {
                if (reached.Read.Shift > 0)
                    reads[reached.At.Animation].Add(reached.At.Offset, SamusAnimationLayout.ReadPast(reached.At.Animation, reached.Read));
            }
            return samusAnimationLayout.programs.ToDictionary(animation => SamusAnimationNameKeys.Installed.Of(animation.Name), animation =>
                (IReadOnlyDictionary<string, SamusOverreadDocument.ReadPast>)reads[animation].ToDictionary(
                    pair => animation.NameOf(SamusAnimationLayout.FrameAt(animation, pair.Key)), pair => pair.Value, StringComparer.Ordinal),
                StringComparer.Ordinal);
        }

        /// <summary>
        /// The byte the game starts the frame timer from on every frame a pose start or a cue can move an animation to that holds
        /// no delay of the animation's own, by the animation's name and the frame's name (#2553): the game reads the frame's byte
        /// as the delay whatever it holds. A pose starts its animation on its first frame, the frame after it or a named place
        /// landing in it; a restart moves it to its first frame, a repeat or the wall-jump selection to the frames they name, and
        /// the breathing loop and the drained fall's handover to the frame after their cue, each read where Samus's animation can
        /// reach it (<see cref="ReadsPast"/>).
        /// </summary>
        internal Dictionary<string, IReadOnlyDictionary<string, int>> DelaysRead(IImportCartridgeSource cartridge)
        {
            Ensure.NotNull(cartridge);
            var moved = samusAnimationLayout.programs.ToDictionary(animation => animation, _ => new SortedSet<int>());
            foreach (SamusPoseAnimation animation in samusAnimationLayout.programs)
            {
                moved[animation].Add(0);
                moved[animation].Add(SamusAnimationLayout.Offset(animation, animation.AfterStart));
                foreach (SamusAnimationPlace place in SamusAnimationPlaces.All)
                    moved[animation].Add(SamusAnimationLayout.Offset(place));
            }
            foreach (SamusAnimationLayout.ReachedPlace reached in samusAnimationLayout.Reached())
                moved[reached.At.Animation].UnionWith(samusAnimationLayout.MovedTo(reached.At.Animation, reached.At.Offset, reached.Read.Step));
            return samusAnimationLayout.programs.ToDictionary(animation => SamusAnimationNameKeys.Installed.Of(animation.Name), animation =>
                (IReadOnlyDictionary<string, int>)moved[animation]
                    .Where(offset => SamusAnimationLayout.OwnStepAt(animation, offset) is not SamusAnimationDelay)
                    .ToDictionary(offset => animation.NameOf(SamusAnimationLayout.FrameAt(animation, offset)), offset => (int)cartridge.ReadCartridgeByte(
                        SnesAddressMath.AddWithinBank(SamusOverreadSourceDefinitions.SamusAnimationProgramBank, samusAnimationLayout.starts[animation] + offset)),
                        StringComparer.Ordinal),
                StringComparer.Ordinal);
        }

        /// <summary>
        /// The places of <paramref name="animation"/>'s layout a cue read at <paramref name="offset"/>, where it reads
        /// <paramref name="step"/>, moves the animation to and starts the timer on: the start after a restart and the breathing
        /// loop, the next frame after the breathing loop and the drained fall's handover, and the frames a repeat or the
        /// wall-jump selection names. A delay, a hold and a transition move nothing.
        /// </summary>
        private int[] MovedTo(SamusPoseAnimation animation, int offset, SamusPoseAnimationStep step) => step switch
        {
            SamusAnimationInstallDrainedFall => [offset + 1],
            SamusAnimationLoopUnlessLowEnergy => [offset + 1, 0],
            SamusAnimationRestart => [0],
            SamusAnimationRepeat repeat => [samusAnimationLayout.TargetOffset(animation, offset, repeat.Target)],
            SamusAnimationWallJumpSelect select =>
            [
                samusAnimationLayout.TargetOffset(animation, offset, select.OrdinaryFrame),
                samusAnimationLayout.TargetOffset(animation, offset, select.SpaceJumpFrame),
                samusAnimationLayout.TargetOffset(animation, offset, select.ScrewAttackFrame),
            ],
            _ => [],
        };

        /// <summary>
        /// Every place of every animation's layout Samus's animation can reach, with the step it reads there: every frame of
        /// every animation and every named place landing in it, followed on as the animation plays (#2048).
        /// </summary>
        private List<SamusAnimationLayout.ReachedPlace> Reached()
        {
            var reached = new List<SamusAnimationLayout.ReachedPlace>();
            var visited = new HashSet<SamusAnimationLayout.LayoutPlace>();
            var pending = new Queue<SamusAnimationLayout.LayoutPlace>();
            void Visit(SamusPoseAnimation animation, int offset)
            {
                if (offset >= 0 && visited.Add(new SamusAnimationLayout.LayoutPlace(animation, offset)))
                    pending.Enqueue(new SamusAnimationLayout.LayoutPlace(animation, offset));
            }
            // A path that writes a frame from outside the animation may write it with a timer that runs out before the
            // animation reads it, so the animation goes on from the frame after it as well as reading it.
            foreach (SamusPoseAnimation animation in samusAnimationLayout.programs)
            {
                for (int offset = 0; offset <= SamusAnimationLayout.Length(animation); offset++)
                    Visit(animation, offset);
                foreach (SamusAnimationPlace place in SamusAnimationPlaces.All)
                {
                    Visit(animation, SamusAnimationLayout.Offset(place));
                    Visit(animation, SamusAnimationLayout.Offset(place) + 1);
                }
            }
            while (pending.TryDequeue(out SamusAnimationLayout.LayoutPlace at))
            {
                if (samusAnimationLayout.Read(at.Animation, at.Offset) is not { } read)
                    continue;
                reached.Add(new SamusAnimationLayout.ReachedPlace(at, read));
                foreach (int next in samusAnimationLayout.Following(at.Animation, at.Offset, read.Step))
                    Visit(at.Animation, next);
            }
            return reached;
        }

        /// <summary>
        /// The frame each named place lands on in every animation other than the place's own: the frame lying as far into the
        /// animation's layout as the place lies into its own, by place name and the animation's name (#2048).
        /// </summary>
        internal Dictionary<string, IReadOnlyDictionary<string, string>> PlaceLandings() =>
            SamusAnimationPlaces.All.ToDictionary(place => SamusAnimationPlaceNameKeys.Installed.Of(place.Name), place => (IReadOnlyDictionary<string, string>)samusAnimationLayout.programs
                .Where(animation => !ReferenceEquals(animation, place.Animation))
                .ToDictionary(animation => SamusAnimationNameKeys.Installed.Of(animation.Name), animation => animation.NameOf(SamusAnimationLayout.FrameAt(animation, SamusAnimationLayout.Offset(place))),
                    StringComparer.Ordinal), StringComparer.Ordinal);

        /// <summary>
        /// The places of <paramref name="animation"/>'s layout it can go on to from <paramref name="offset"/>, where it reads
        /// <paramref name="step"/>: the next frame after a delay or a hold, and the places a cue moves it to
        /// (<see cref="MovedTo"/>). A transition ends the animation.
        /// </summary>
        /// <exception cref="InvalidDataException">The step has no playback.</exception>
        private int[] Following(SamusPoseAnimation animation, int offset, SamusPoseAnimationStep step) => step switch
        {
            SamusAnimationDelay or SamusAnimationHold => [offset + 1],
            SamusAnimationInstallDrainedFall or SamusAnimationLoopUnlessLowEnergy or SamusAnimationRestart or SamusAnimationRepeat or
                SamusAnimationWallJumpSelect => samusAnimationLayout.MovedTo(animation, offset, step),
            SamusAnimationTransition or SamusAnimationTurnTransition or SamusAnimationItemTransition or
                SamusAnimationItemAirborneTransition or SamusAnimationVerticalSpeedTransition => [],
            _ => throw new InvalidDataException($"Samus animation step {step} has no playback."),
        };

        /// <summary>
        /// What <paramref name="read"/>, a read of <paramref name="animation"/> past its end, reaches as the installation names
        /// it: the later animation by its name and its frame, and the frame of the animation read each frame the cue there names
        /// moves to.
        /// </summary>
        private static SamusOverreadDocument.ReadPast ReadPast(SamusPoseAnimation animation, SamusAnimationLayout.StepRead read)
        {
            SamusPoseAnimation readAnimation = read.Animation;
            SamusAnimationFrame[] targets = read.Step switch
            {
                SamusAnimationRepeat repeat => [repeat.Target],
                SamusAnimationWallJumpSelect select => [select.OrdinaryFrame, select.SpaceJumpFrame, select.ScrewAttackFrame],
                _ => [],
            };
            var moves = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (SamusAnimationFrame target in targets)
            {
                SamusAnimationFrame named = readAnimation.Require(target);
                moves[readAnimation.NameOf(named)] = animation.NameOf(SamusAnimationLayout.FrameAt(animation, SamusAnimationLayout.Offset(readAnimation, named) + read.Shift));
            }
            return new SamusOverreadDocument.ReadPast(SamusAnimationNameKeys.Installed.Of(readAnimation.Name), readAnimation.NameOf(SamusAnimationLayout.FrameAt(readAnimation, read.Frame)), moves);
        }
    }
}

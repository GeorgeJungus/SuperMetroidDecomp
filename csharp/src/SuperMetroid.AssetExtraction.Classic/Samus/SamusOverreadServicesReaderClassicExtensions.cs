using SuperMetroid.Core.Rooms.LevelData;
using System.Globalization;
using SuperMetroid.Core;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using SamusFramesBeyondAnimation = SuperMetroid.Core.Compatibility.FramesBeyondAnimation<SuperMetroid.Core.Samus.Poses.SamusAnimationName, SuperMetroid.Core.Samus.Poses.SamusAnimationFrame, SuperMetroid.Core.Samus.Poses.SamusAnimationPlaceName, SuperMetroid.Core.Samus.Poses.SamusPoseAnimationStep>;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusOverreadServicesReader"/> only the classic game's installation uses.</summary>
internal static partial class SamusOverreadServicesReaderClassicExtensions
{
    extension(SamusOverreadServicesReader)
    {
        /// <summary>Builds every service, requiring an entry for every situation each one covers.</summary>
        /// <param name="document">The installed overread document.</param>
        /// <param name="straddledTerrain">The installed straddled terrain (#1612).</param>
        /// <exception cref="InvalidDataException">The document is incomplete or names something the game does not have.</exception>
        internal static SamusOverreadServices Read(SamusOverreadDocument document, StraddledTerrain<RoomTerrainBlock> straddledTerrain)
        {
            Ensure.NotNull(document);
            Ensure.NotNull(straddledTerrain);
            if (document.Version != SamusOverreadFormat.Version)
                throw new InvalidDataException("Samus overread file has an unsupported version.");
            var projectiles = new SamusProjectileOverreads(
                SamusOverreadServicesReader.SpaceTimeOverwrite(document.SpaceTimeOverwrites),
                SamusOverreadServicesReader.ChainsawFuseShift(document.ChainsawFuseLandings),
                SamusOverreadServicesReader.PostureAdmission(document.PostureAdmissions),
                SamusOverreadServicesReader.UnauthoredFiring(document.UnauthoredBeamLaunchSpeeds,
                    document.UnauthoredBeamCooldowns),
                SamusOverreadServicesReader.DrainedCrashDepartures(document.DrainedCrashDepartures));
            return new SamusOverreadServices(
                SamusOverreadServicesReader.FramesBeyondAnimationOf(document),
                projectiles,
                straddledTerrain);
        }

        /// <summary>
        /// What every animation reads where its frame names no step of its own (#1535, #2048): the step each cue value's frame
        /// reads, what each frame read past the animation reaches, and the frame each named place lands on in every other
        /// animation, each named as the installation names it. The installation holds each animation's outcomes once, under its
        /// name, and every pose animating by it reads them.
        /// </summary>
        /// <exception cref="InvalidDataException">An outcome is missing, names no frame, or reaches a frame that names no step.</exception>
        private static SamusFramesBeyondAnimation FramesBeyondAnimationOf(SamusOverreadDocument document)
        {
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, SamusOverreadDocument.CueValueStep>> cueValueSteps =
                document.AnimationCueValueSteps;
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> framesAfterCues =
                document.AnimationFramesAfterCues;
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, SamusOverreadDocument.ReadPast>> readsPast =
                document.AnimationReadsPast;
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> landings =
                document.AnimationPlaceLandings;
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> delaysRead =
                document.AnimationDelaysRead;
            IReadOnlyList<SamusPoseAnimation> animations = SamusAnimationDelayDefinitions.All;
            if (cueValueSteps.Count != animations.Count)
                throw new InvalidDataException($"Samus overread file holds cue-value steps for {cueValueSteps.Count} animations, not {animations.Count}.");
            if (framesAfterCues.Count != animations.Count)
                throw new InvalidDataException($"Samus overread file holds frames after cues for {framesAfterCues.Count} animations, not {animations.Count}.");
            if (readsPast.Count != animations.Count)
                throw new InvalidDataException($"Samus overread file holds reads past {readsPast.Count} animations, not {animations.Count}.");
            if (delaysRead.Count != animations.Count)
                throw new InvalidDataException($"Samus overread file holds delays read for {delaysRead.Count} animations, not {animations.Count}.");
            var animationCueValues = new Dictionary<SamusAnimationName, IReadOnlyDictionary<SamusAnimationFrame, SamusPoseAnimationStep>>();
            foreach (SamusPoseAnimation animation in animations)
            {
                if (!cueValueSteps.TryGetValue(SamusAnimationNameKeys.Installed.Of(animation.Name), out IReadOnlyDictionary<string, SamusOverreadDocument.CueValueStep>? steps))
                    throw new InvalidDataException($"Samus overread file has no cue-value steps for the {animation.Name} animation.");
                animationCueValues.Add(animation.Name, steps.ToDictionary(
                    pair => SamusOverreadServicesReader.NoStepOf(animation, animation.FrameNamed(pair.Key), "cue-value frame"),
                    pair => SamusOverreadServicesReader.CueValueStep(animation, pair.Value)));
            }
            var animationFramesAfterCues = new Dictionary<SamusAnimationName, IReadOnlyDictionary<SamusAnimationFrame, SamusAnimationFrame>>();
            foreach (SamusPoseAnimation animation in animations)
            {
                if (!framesAfterCues.TryGetValue(SamusAnimationNameKeys.Installed.Of(animation.Name), out IReadOnlyDictionary<string, string>? frames))
                    throw new InvalidDataException($"Samus overread file has no frames after the {animation.Name} animation's cues.");
                animationFramesAfterCues.Add(animation.Name, frames.ToDictionary(
                    pair => SamusOverreadServicesReader.PastCueOf(animation, animation.FrameNamed(pair.Key)), pair => animation.FrameNamed(pair.Value)));
            }
            bool HasStepAt(SamusPoseAnimation animation, SamusAnimationFrame frame) =>
                animation.TryStepAt(frame) is not null || animationCueValues[animation.Name].ContainsKey(frame);
            var animationReads = new Dictionary<SamusAnimationName, IReadOnlyDictionary<SamusAnimationFrame, SamusFramesBeyondAnimation.Read>>();
            foreach (SamusPoseAnimation animation in animations)
            {
                if (!readsPast.TryGetValue(SamusAnimationNameKeys.Installed.Of(animation.Name), out IReadOnlyDictionary<string, SamusOverreadDocument.ReadPast>? entries))
                    throw new InvalidDataException($"Samus overread file has no reads past the {animation.Name} animation.");
                animationReads.Add(animation.Name, entries.ToDictionary(
                    pair => !HasStepAt(animation, animation.FrameNamed(pair.Key))
                        ? animation.FrameNamed(pair.Key)
                        : throw new InvalidDataException($"Samus overread file reads past the {animation.Name} animation at '{pair.Key}', which names a step of its own."),
                    pair =>
                    {
                        SamusOverreadDocument.ReadPast entry = pair.Value;
                        SamusAnimationName reached = SamusOverreadServicesReader.Parse(SamusAnimationNameKeys.Installed, entry.Animation, "animation read past into");
                        SamusPoseAnimation readAnimation = SamusAnimationDelays.AnimationNamed(reached);
                        SamusAnimationFrame frame = readAnimation.FrameNamed(entry.Frame);
                        if (!HasStepAt(readAnimation, frame))
                            throw new InvalidDataException($"Samus overread file reads past the {animation.Name} animation onto '{entry.Frame}' of the {reached} animation, which names no step.");
                        return new SamusFramesBeyondAnimation.Read(reached, frame, entry.Moves
                            .ToDictionary(move => readAnimation.FrameNamed(move.Key), move => animation.FrameNamed(move.Value)));
                    }));
            }
            var places = new Dictionary<SamusAnimationPlaceName, IReadOnlyDictionary<SamusAnimationName, SamusAnimationFrame>>();
            foreach (SamusAnimationPlace place in SamusAnimationPlaces.All)
            {
                if (!landings.TryGetValue(SamusAnimationPlaceNameKeys.Installed.Of(place.Name), out IReadOnlyDictionary<string, string>? frames))
                    throw new InvalidDataException($"Samus overread file has no landings of place {place.Name}.");
                SamusPoseAnimation[] met = [.. animations.Where(animation => !ReferenceEquals(animation, place.Animation))];
                if (frames.Count != met.Length)
                    throw new InvalidDataException($"Samus overread file holds landings of place {place.Name} in {frames.Count} animations, not {met.Length}.");
                places.Add(place.Name, met.ToDictionary(animation => animation.Name, animation => frames.TryGetValue(SamusAnimationNameKeys.Installed.Of(animation.Name), out string? frame)
                    ? animation.FrameNamed(frame)
                    : throw new InvalidDataException($"Samus overread file has no landing of place {place.Name} in the {animation.Name} animation.")));
            }
            if (landings.Count != places.Count)
                throw new InvalidDataException($"Samus overread file holds landings of {landings.Count} places, not {places.Count}.");
            var animationDelaysRead = new Dictionary<SamusAnimationName, IReadOnlyDictionary<SamusAnimationFrame, int>>();
            foreach (SamusPoseAnimation animation in animations)
            {
                if (!delaysRead.TryGetValue(SamusAnimationNameKeys.Installed.Of(animation.Name), out IReadOnlyDictionary<string, int>? ticks))
                    throw new InvalidDataException($"Samus overread file has no delays read for the {animation.Name} animation.");
                animationDelaysRead.Add(animation.Name, ticks.ToDictionary(
                    pair => animation.TryDelayAt(animation.FrameNamed(pair.Key)) is null
                        ? animation.FrameNamed(pair.Key)
                        : throw new InvalidDataException($"Samus overread file reads a delay at '{pair.Key}' of the {animation.Name} animation, which holds one of its own."),
                    pair => pair.Value is >= 0 and <= byte.MaxValue
                        ? pair.Value
                        : throw new InvalidDataException($"Samus overread file reads delay {pair.Value} at '{pair.Key}' of the {animation.Name} animation, which no byte holds.")));
            }
            return new SamusFramesBeyondAnimation(animationCueValues, animationFramesAfterCues, animationReads, places, animationDelaysRead);
        }

        /// <summary>
        /// <paramref name="frame"/>, which must lie on or past the cue ending one of <paramref name="animation"/>'s segments other
        /// than its last.
        /// </summary>
        /// <exception cref="InvalidDataException">The frame is one of the segment's delays, or a frame of the last segment.</exception>
        private static SamusAnimationFrame PastCueOf(SamusPoseAnimation animation, SamusAnimationFrame frame) =>
            frame.Segment != animation.Segments[^1].Name && animation.Segment(frame.Segment) is { End: not null } segment && frame.Frame >= segment.CueFrame
                ? frame
                : throw new InvalidDataException($"Samus overread file names a frame after {animation.NameOf(frame)} of the {animation.Name} animation, which lies on no segment's cue.");

        /// <summary><paramref name="frame"/>, which must name no step of <paramref name="animation"/>'s own.</summary>
        /// <exception cref="InvalidDataException">The frame names one of the animation's own steps.</exception>
        private static SamusAnimationFrame NoStepOf(SamusPoseAnimation animation, SamusAnimationFrame frame, string what) =>
            animation.TryStepAt(frame) is null
                ? frame
                : throw new InvalidDataException($"Samus overread file names {what} {animation.NameOf(frame)} of the {animation.Name} animation, which is a step of its own.");

        /// <summary>Every SpaceTime animation position's overwrite, by shot place.</summary>
        private static SpaceTimeProgressionOverwrite<SamusProjectileSegmentBeat, ProgressionOverwrite> SpaceTimeOverwrite(
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, SamusOverreadDocument.Overwrite?>>> overwrites)
        {
            var result = new Dictionary<SamusProjectileSegmentBeat, IReadOnlyDictionary<int, ProgressionOverwrite?>>();
            foreach ((string programName, IReadOnlyDictionary<string, IReadOnlyDictionary<string, SamusOverreadDocument.Overwrite?>> positions) in overwrites)
            {
                SamusProjectileSegment program = SamusOverreadServicesReader.Parse(SamusProjectileSegmentKeys.Installed, programName, "SpaceTime program");
                // A segment's places: before each beat, and at its end.
                int steps = SamusProjectileAnimations.Segments.Beats(program).Count + 1;
                if (positions.Count != steps)
                    throw new InvalidDataException($"Samus overread file holds SpaceTime overwrites for {positions.Count} of {program}'s {steps} steps.");
                foreach ((string positionName, IReadOnlyDictionary<string, SamusOverreadDocument.Overwrite?> byPlace) in positions)
                {
                    int position = SamusOverreadServicesReader.ParseCount(positionName, $"{program} step");
                    if (position >= steps)
                        throw new InvalidDataException($"Samus overread file names step {position} of {program}, which has {steps}.");
                    IEnumerable<int> places = Enumerable.Range(0, SamusProjectileSystem.PlaceCount);
                    if (byPlace.Count != SamusProjectileSystem.PlaceCount || places.Any(place => !byPlace.ContainsKey(SamusOverreadFormat.ShotPlaceName(place))))
                        throw new InvalidDataException($"Samus overread file must hold SpaceTime's overwrite from each of the {SamusProjectileSystem.PlaceCount} shot places, by its name.");
                    result.Add(new(program, position), places.ToDictionary(place => place, place => SamusOverreadServicesReader.Overwrite(byPlace[SamusOverreadFormat.ShotPlaceName(place)])));
                }
            }
            if (result.Count == 0)
                throw new InvalidDataException("Samus overread file holds no SpaceTime overwrites.");
            return new(result);
        }

        /// <summary>One overwrite, its progress and startup route named by the identities the game knows them by.</summary>
        /// <exception cref="InvalidDataException">
        /// The overwrite names something the game does not have, names a member twice, leaves on a member it does not decide,
        /// or leaves a Zebetite count the game cannot hold.
        /// </exception>
        private static ProgressionOverwrite? Overwrite(SamusOverreadDocument.Overwrite? absent) => absent is not { } overwrite
            ? null
            : new ProgressionOverwrite(
                SamusOverreadServicesReader.Decided(overwrite.Events, SamusOverreadServicesReader.StoryEventsByName, "SpaceTime story event"),
                overwrite.ZebetitesDestroyed is null or (>= 0 and <= PersistentProgress.ZebetiteCount)
                    ? overwrite.ZebetitesDestroyed
                    : throw new InvalidDataException(
                        $"Samus overread file's SpaceTime overwrite leaves {overwrite.ZebetitesDestroyed} Zebetites destroyed, not 0 through {PersistentProgress.ZebetiteCount}."),
                overwrite.AreaBosses.ToDictionary(
                    area => SamusOverreadServicesReader.Parse(AreaIdKeys.Installed, area.Key, "SpaceTime boss area"),
                    area => area.Value.Aggregate(DefeatedBosses.None, (bosses, name) => bosses | SamusOverreadServicesReader.Parse(DefeatedBossesKeys.Installed, name, "SpaceTime boss"))),
                SamusOverreadServicesReader.Decided(overwrite.CollectedItems, SamusOverreadServicesReader.ItemLocationsByName, "SpaceTime item location"),
                SamusOverreadServicesReader.Decided(overwrite.OpenedDoors, SamusOverreadServicesReader.LockedDoorsByName, "SpaceTime door"),
                SamusOverreadServicesReader.Decided(overwrite.UsedStations, SamusOverreadServicesReader.UsedStationsByName, "SpaceTime used station"),
                overwrite.AreaMaps.ToDictionary(
                    area => SamusOverreadServicesReader.Parse(AreaIdKeys.Installed, area.Key, "SpaceTime map area"), area => area.Value),
                overwrite.SavedStartupRoute is null ? null : SamusOverreadServicesReader.Parse(SaveStartupRouteKeys.Installed, overwrite.SavedStartupRoute, "SpaceTime startup route"));

        /// <summary>What an overwrite decides for one kind of progress, its members found by name.</summary>
        /// <exception cref="InvalidDataException">A name names nothing of the kind, is listed twice, or is left on without being decided.</exception>
        private static DecidedFlags<T> Decided<T>(SamusOverreadDocument.DecidedMembers members, IReadOnlyDictionary<string, T> byName, string what)
            where T : notnull
        {
            HashSet<T> Members(IReadOnlyList<string> names, string list)
            {
                var found = new HashSet<T>();
                foreach (string name in names)
                {
                    if (!byName.TryGetValue(name, out T? member))
                        throw new InvalidDataException($"Samus overread file names no {what} '{name}'.");
                    if (!found.Add(member))
                        throw new InvalidDataException($"Samus overread file lists {what} '{name}' twice among those its overwrite {list}.");
                }
                return found;
            }
            HashSet<T> decided = Members(members.Decided, "decides");
            HashSet<T> set = Members(members.Set, "leaves on");
            if (!set.IsSubsetOf(decided))
                throw new InvalidDataException($"Samus overread file's overwrite leaves on a {what} it does not decide.");
            return new DecidedFlags<T>(decided, set);
        }

        /// <summary>Every animation position the Chainsaw fuse lands somewhere.</summary>
        private static ChainsawFuseAnimationShift<SamusProjectileSegmentBeat> ChainsawFuseShift(
            IReadOnlyDictionary<string, IReadOnlyDictionary<string, SamusOverreadDocument.Cursor>> landings)
        {
            var result = new Dictionary<SamusProjectileSegmentBeat, SamusProjectileSegmentBeat>();
            foreach ((string programName, IReadOnlyDictionary<string, SamusOverreadDocument.Cursor> positions) in landings)
            {
                SamusProjectileSegment program = SamusOverreadServicesReader.Parse(SamusProjectileSegmentKeys.Installed, programName, "Chainsaw program");
                foreach ((string positionName, SamusOverreadDocument.Cursor landing) in positions)
                    result.Add(new(program, SamusOverreadServicesReader.ParseCount(positionName, $"{program} step")), SamusOverreadServicesReader.Cursor(landing));
            }
            if (landings.Count != Enum.GetValues<SamusProjectileSegment>().Length)
                throw new InvalidDataException($"Samus overread file holds Chainsaw landings for {landings.Count} programs.");
            return new(result);
        }

        /// <summary>A decoded animation place, which must name a place of its segment: before one of its beats, or at its end.</summary>
        private static SamusProjectileSegmentBeat Cursor(SamusOverreadDocument.Cursor cursor)
        {
            Ensure.NotNull(cursor);
            SamusProjectileSegment animation = SamusOverreadServicesReader.Parse(SamusProjectileSegmentKeys.Installed, cursor.Animation, "animation position's animation");
            return (uint)cursor.Position <= (uint)SamusProjectileAnimations.Segments.Beats(animation).Count
                ? new(animation, cursor.Position)
                : throw new InvalidDataException($"Samus overread file names step {cursor.Position} of {animation}, which it does not have.");
        }

        /// <summary>Whether each pose outside the transition table admits weapons.</summary>
        private static PostureAdmissionBeyondTransitions<SamusPoseId> PostureAdmission(IReadOnlyDictionary<string, bool> admissions)
        {
            if (admissions.Count == 0)
                throw new InvalidDataException("Samus overread file holds no posture admissions.");
            return new(admissions.ToDictionary(pair => SamusOverreadServicesReader.Parse(SamusPoseIdKeys.Installed, pair.Key, "posture-admission pose"), pair => pair.Value));
        }

        /// <summary>The launch speeds and cooldowns of every Spazer and Plasma combination, which the firing tables do not author.</summary>
        private static UnauthoredBeamFiring<SamusBeamCombination> UnauthoredFiring(
            IReadOnlyDictionary<string, SamusOverreadDocument.LaunchSpeeds> speeds,
            IReadOnlyDictionary<string, SamusOverreadDocument.Cooldowns> cooldowns)
        {
            var cardinal = new Dictionary<SamusBeamCombination, SignedEightEight>();
            var diagonal = new Dictionary<SamusBeamCombination, SignedEightEight>();
            var waits = new Dictionary<SamusBeamCombination, BeamShotCooldowns>();
            foreach (SamusBeamCombination beams in Enum.GetValues<SamusBeamCombination>().Where(beams => !beams.CanBeEquipped))
            {
                if (!speeds.TryGetValue(SamusBeamCombinationKeys.Installed.Of(beams), out SamusOverreadDocument.LaunchSpeeds? pair) || pair is null)
                    throw new InvalidDataException($"Samus overread file holds no launch speeds for {beams}.");
                cardinal.Add(beams, SignedEightEight.FromPixels(pair.Cardinal));
                diagonal.Add(beams, SignedEightEight.FromPixels(pair.Diagonal));
                if (!cooldowns.TryGetValue(SamusBeamCombinationKeys.Installed.Of(beams), out SamusOverreadDocument.Cooldowns? wait) || wait is null ||
                    wait.Uncharged < 0 || wait.Charged < 0 || wait.HeldFire < 0)
                    throw new InvalidDataException($"Samus overread file holds no valid cooldowns for {beams}.");
                waits.Add(beams, new BeamShotCooldowns(wait.Uncharged, wait.Charged, wait.HeldFire));
            }
            if (speeds.Count != cardinal.Count)
                throw new InvalidDataException($"Samus overread file holds launch speeds for {speeds.Count} combinations, not {cardinal.Count}.");
            if (cooldowns.Count != waits.Count)
                throw new InvalidDataException($"Samus overread file holds cooldowns for {cooldowns.Count} combinations, not {waits.Count}.");
            return new(cardinal, diagonal, waits);
        }

        /// <summary>The echo angles of a crash finishing in each drained pose a crash can finish in.</summary>
        private static DrainedCrashEchoDepartures<SamusPoseId, ShinesparkDepartureAngles> DrainedCrashDepartures(
            IReadOnlyDictionary<string, SamusOverreadDocument.CrashDepartures> departures)
        {
            var result = new Dictionary<SamusPoseId, ShinesparkDepartureAngles>();
            foreach (SamusPoseId pose in SamusOverreadDecoding.DrainedCrashPoses)
            {
                if (!departures.TryGetValue(SamusPoseIdKeys.Installed.Of(pose), out SamusOverreadDocument.CrashDepartures? pair) || pair is null ||
                    pair.First is < 0 or > byte.MaxValue || pair.Second is < 0 or > byte.MaxValue)
                    throw new InvalidDataException($"Samus overread file holds no valid crash departures for {pose}.");
                result.Add(pose, ShinesparkEchoDefinitions.Departure(pair.First, pair.Second));
            }
            if (departures.Count != result.Count)
                throw new InvalidDataException($"Samus overread file holds crash departures for {departures.Count} poses, not {result.Count}.");
            return new(result);
        }

        /// <summary>Parses a nonnegative decimal count or index.</summary>
        private static int ParseCount(string text, string what) =>
            int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value)
                ? value
                : throw new InvalidDataException($"Samus overread file names no {what} '{text}'.");
    }
}

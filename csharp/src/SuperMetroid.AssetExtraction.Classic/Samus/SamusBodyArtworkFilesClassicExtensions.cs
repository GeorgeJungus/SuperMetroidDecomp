using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Samus.Drawing;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusBodyArtworkFiles"/> only the classic game's installation uses.</summary>
public static partial class SamusBodyArtworkFilesClassicExtensions
{
    /// <summary>
    /// What the installed body JSON holds (#1638): each pose's art origin and the body frames the body sheet pictures.
    /// </summary>
    /// <param name="Version">The body JSON's revision.</param>
    /// <param name="Poses">Each pose with a record's art origin and pictured frames, keyed by the pose's name.</param>
    internal sealed partial record GameManifest(int Version, Dictionary<SamusPoseId, PoseFrames> Poses);

    /// <summary>One pose's art origin, the body frames the body sheet pictures of it and the frames it shows.</summary>
    /// <param name="ArtOrigin">
    /// The pose's art origin, -128 through 127: how many pixels above Samus's center the arm cannon, the Grapple beam, the
    /// charge flare and the speed-booster echoes are drawn.
    /// </param>
    /// <param name="Frames">
    /// Each pictured animation frame, by its name in the pose's animation, its segment's name and the frame within the
    /// segment: how many pixels above Samus's drawn point the frame's body origin sits, negative below it.
    /// </param>
    /// <param name="Shows">
    /// Each animation frame the pose shows, by its name in the pose's animation, with the name of the picture frame it draws.
    /// </param>
    internal sealed partial record PoseFrames(int ArtOrigin, Dictionary<string, int> Frames, Dictionary<string, string> Shows);

    extension(SamusBodyArtworkFiles)
    {
        /// <summary>Installs what the game binds of the body (#1638): its frames and placements, its death steps and the arm cannon's layout.</summary>
        /// <param name="body">The decoded body.</param>
        /// <param name="directory">Stock output directory, created if needed.</param>
        public static void Extract(SamusBodyDecode body, string directory)
        {
            Ensure.NotNull(body);
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            Directory.CreateDirectory(directory);
            InstalledSamusBody installed = body.Installed;
            SamusDeathPaletteArtworkFiles.Install(directory, installed.DeathSteps);
            SamusArmCannonArtworkFiles.Install(directory, installed.ArmCannon);
            File.WriteAllBytes(Path.Combine(directory, SamusBodyArtworkFiles.ManifestFileName),
                JsonSerializer.SerializeToUtf8Bytes(new GameManifest(SamusBodyArtworkFiles.FormatVersion,
                    SamusPoseNumbers.RecordedPoses.ToDictionary(pose => pose, pose =>
                    {
                        SamusPoseAnimation animation = SamusAnimationDelays.AnimationForPose(pose);
                        return new PoseFrames(installed.ArtOrigin(pose),
                            installed.FramesOf(pose).ToDictionary(pair => animation.NameOf(pair.Key), pair => pair.Value, StringComparer.Ordinal),
                            installed.ShownFrames.PictureFrames[pose].OrderBy(pair => pair.Key, animation.FrameOrder).ToDictionary(
                                pair => animation.NameOf(pair.Key), pair => animation.NameOf(pair.Value), StringComparer.Ordinal));
                    })), global::SuperMetroid.AssetExtraction.ClassicJson.Info<GameManifest>(SamusBodyArtworkFiles.JsonOptions)));
        }

        /// <summary>
        /// Validates and compiles what the game binds of the installed Samus body, as the player may have edited it (#1638):
        /// each pose's art origin, every body frame the body sheet pictures with where it places the body, her death steps and
        /// the arm cannon's layout. No import data is read.
        /// </summary>
        /// <param name="directory">Directory containing the supported-revision body JSON and the linked installed Samus documents.</param>
        /// <exception cref="InvalidDataException">The body JSON or a linked document is invalid; diagnostics retain the offending filename.</exception>
        public static InstalledSamusBody Load(string directory)
        {
            SamusArtworkFile manifestFile = SamusArtworkFile.Read(Path.Combine(directory, SamusBodyArtworkFiles.ManifestFileName));
            GameManifest manifest = manifestFile.Json<GameManifest>(SamusBodyArtworkFiles.JsonOptions);
            SuperMetroid.Core.Samus.Death.SamusDeathSteps deathSteps = SamusDeathPaletteArtworkFiles.LoadSteps(directory);
            SamusArmCannonLayout armCannon = SamusArmCannonArtworkFiles.Load(directory);
            return manifestFile.WithContext(() =>
            {
                if (manifest.Version != SamusBodyArtworkFiles.FormatVersion || manifest.Poses is null || !SamusPoseNumbers.CoversRecordedPoses(manifest.Poses) ||
                    manifest.Poses.Values.Any(pose => pose is null || pose.Frames is null || pose.Shows is null))
                    throw new InvalidDataException("Samus body manifest does not match this installation.");
                return new InstalledSamusBody(manifest.Poses.ToDictionary(pose => pose.Key, pose => pose.Value.ArtOrigin),
                    manifest.Poses.ToDictionary(pose => pose.Key, pose =>
                    {
                        SamusPoseAnimation animation = SamusAnimationDelays.AnimationForPose(pose.Key);
                        return (IReadOnlyDictionary<SamusAnimationFrame, int>)pose.Value.Frames.ToDictionary(
                            frame => animation.FrameNamed(frame.Key), frame => frame.Value);
                    }),
                    new SamusShownFrames(manifest.Poses.ToDictionary(pose => pose.Key, pose =>
                    {
                        SamusPoseAnimation animation = SamusAnimationDelays.AnimationForPose(pose.Key);
                        return (IReadOnlyDictionary<SamusAnimationFrame, SamusAnimationFrame>)pose.Value.Shows.ToDictionary(
                            frame => animation.FrameNamed(frame.Key), frame => animation.FrameNamed(frame.Value));
                    })),
                    deathSteps, armCannon);
            });
        }
    }
}

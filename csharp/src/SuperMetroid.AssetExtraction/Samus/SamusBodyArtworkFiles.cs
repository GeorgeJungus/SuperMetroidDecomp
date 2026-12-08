using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Samus.Drawing;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Decodes Samus's split body tables once into named half pictures and their compositions (#1636, #1638, #2556), with the
/// linked atmospheric, death and arm-cannon artwork, and installs what the game binds of the body: each pose's art origin and
/// every body frame the body sheet pictures, with where that frame places the body.
/// </summary>
/// <remarks>No game mechanics or animation delay bytes are represented here.</remarks>
public static partial class SamusBodyArtworkFiles
{
    /// <summary>
    /// Installed body JSON filename (#1638): each pose's art origin and every body frame the body sheet pictures, with where
    /// that frame places the body, which is what the game binds of the body and what names the body sheet's frames.
    /// </summary>
    public const string ManifestFileName = "samus-body.json";
    /// <summary>
    /// Manifest revision containing source hashes, selectors, spritemaps stored as sprite parts, and body placements.
    /// Revision nine holds each pose's placement and its frames' own placements instead of the cartridge's offset tables
    /// (#1517). Revision ten installs with the body sheet that pictures the glitch balls, their knockbacks, the
    /// Draygon-held ball and its stand-up, which the Baby's Hyper Beam freeze and rainbow stop can install (#1535).
    /// Revision eleven keys each pose's frame list and half-table bases by the pose's name rather than its place in the
    /// cartridge's pose tables, and installs none for the records no pose names (#1595). Revision twelve installs no
    /// character page: the body halves, the arm cannon's cover tiles and the death explosion's characters are import
    /// data (#1636). Revision thirteen installs only what the game binds of the body: the extracted manifest, with its
    /// spritemaps, and the atmospheric lists and the arm cannon's appearances are import data (#1638). Revision fourteen
    /// installs the body without the cartridge's digest and the arm cannon and death documents without manifests (#1693).
    /// Revision fifteen keys each pose's frames by their names in the pose's animation, the segment and the frame within it,
    /// and installs the frames each pose shows with the picture frame each draws (#2048). Revision sixteen names each
    /// pose's art origin <c>artOrigin</c> (#2113). Revision seventeen records a frame that names no lower half with no
    /// lower group, as null (#2558). Revision eighteen stores the import data decoded: each pose frame's named
    /// half pictures, placement and compositions, one image per half picture, and no cartridge table (#2556).
    /// </summary>
    private const int FormatVersion = 18;

    /// <summary>Serializes strict camel-case manifests and rejects unknown JSON members.</summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true,
        WriteIndented = true,
        Converters = { new SamusPoseIdJsonConverter() },
    };

    /// <summary>
    /// Decodes Samus's body tables once (#2556), for the frames her animation shows as the game's layout of the programs
    /// reads them, with the linked atmospheric, death and arm-cannon artwork.
    /// </summary>
    /// <exception cref="InvalidDataException">Native DMA bounds, sizes, spritemaps, or linked cartridge sources are invalid.</exception>
    internal static SamusBodyDecode Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        SamusShownFrames shown = new SamusShownFrameAnalysis(SamusAnimationLayout.Read(bus)).Installed();
        SamusBodyDecoded decoded = SamusBodyTableDecoding.Decode(bus, shown, out IReadOnlyDictionary<SamusBodyPicture, SamusBodyTileTransfer> transfers);
        InstalledSamusDeathPalettes deathPalettes = SamusDeathPaletteArtworkFiles.Decode(bus);
        SamusArmCannonSourceArtwork armCannon = SamusArmCannonArtworkFiles.Decode(bus);
        SamusBodyCharacterArtwork characters = SamusBodyCharacterArtwork.Create(
            decoded.Parts(SamusAtmosphericArtworkFiles.Decode(bus), deathPalettes.Steps, armCannon), transfers);
        return new SamusBodyDecode(characters, characters.Body.InstalledBody(shown), deathPalettes, SamusDeathTileArtworkFiles.Decode(bus),
            SamusArmCannonArtworkFiles.DecodeCoverCharacters(armCannon, bus));
    }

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
        File.WriteAllBytes(Path.Combine(directory, ManifestFileName),
            JsonSerializer.SerializeToUtf8Bytes(new GameManifest(FormatVersion,
                SamusPoseNumbers.RecordedPoses.ToDictionary(pose => pose, pose =>
                {
                    SamusPoseAnimation animation = SamusAnimationDelays.AnimationForPose(pose);
                    return new PoseFrames(installed.ArtOrigin(pose),
                        installed.FramesOf(pose).ToDictionary(pair => animation.NameOf(pair.Key), pair => pair.Value, StringComparer.Ordinal),
                        installed.ShownFrames.PictureFrames[pose].OrderBy(pair => pair.Key, animation.FrameOrder).ToDictionary(
                            pair => animation.NameOf(pair.Key), pair => animation.NameOf(pair.Value), StringComparer.Ordinal));
                })), global::SuperMetroid.AssetExtraction.AssetExtractionJson.Info<global::SuperMetroid.AssetExtraction.Samus.SamusBodyArtworkFiles.GameManifest>(JsonOptions)));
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
        SamusArtworkFile manifestFile = SamusArtworkFile.Read(Path.Combine(directory, ManifestFileName));
        GameManifest manifest = manifestFile.Json<GameManifest>(JsonOptions);
        SuperMetroid.Core.Samus.Death.SamusDeathSteps deathSteps = SamusDeathPaletteArtworkFiles.LoadSteps(directory);
        SamusArmCannonLayout armCannon = SamusArmCannonArtworkFiles.Load(directory);
        return manifestFile.WithContext(() =>
        {
            if (manifest.Version != FormatVersion || manifest.Poses is null || !SamusPoseNumbers.CoversRecordedPoses(manifest.Poses) ||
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
}

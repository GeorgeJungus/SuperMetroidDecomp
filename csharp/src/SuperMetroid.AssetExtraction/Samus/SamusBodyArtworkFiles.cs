using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using System.Text.Json;
using System.Text.Json.Serialization;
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
    internal const int FormatVersion = 18;

    /// <summary>Serializes strict camel-case manifests and rejects unknown JSON members.</summary>
    internal static readonly JsonSerializerOptions JsonOptions = new()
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
}

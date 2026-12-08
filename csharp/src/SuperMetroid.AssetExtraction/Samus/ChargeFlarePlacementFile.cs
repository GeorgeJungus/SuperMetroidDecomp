using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed beam-charge and Grapple flare placement documents (#1502).</summary>
public static partial class ChargeFlarePlacementFile
{
    /// <summary>
    /// Required revision of the beam and Grapple placement schemas. Revision three keys each placement by the name of
    /// its direction or turn (#1595); revision two keyed the ten directions of each movement mode and the beam flare's
    /// three turning placements by the cartridge's row numbers; revision one also held the selections past them, which
    /// no pose produces (#1500).
    /// </summary>
    public const int Version = 3;

    /// <summary>Formats the exact JSON identity for one placement; which placements a flare holds belongs to catalog loading, not this formatter.</summary>
    /// <param name="placement">The movement mode, and the direction whose muzzle or the turn whose placement the flare takes.</param>
    /// <returns>A key such as <c>standing-UpFacingRight</c>, <c>running-UpFacingLeft</c> or <c>standing-turning-Down</c>.</returns>
    /// <exception cref="ArgumentException">The placement names neither a muzzle nor a turn.</exception>
    internal static string Key(ChargeFlarePlacement placement)
    {
        string mode = placement.Running ? "running" : "standing";
        return placement.Aim switch
        {
            SamusFlareAim.AtMuzzle muzzle => $"{mode}-{SamusProjectileDirectionKeys.Installed.Of(muzzle.Direction)}",
            SamusFlareAim.WhileTurning turning => $"{mode}-turning-{SamusTurningAimKeys.Installed.Of(turning.HeldAim)}",
            _ => throw new ArgumentException("A flare is placed at a muzzle or while turning.", nameof(placement)),
        };
    }

    /// <summary>Rejects unknown JSON properties while writing a stable camel-case authoring document.</summary>
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };

    /// <summary>Compiles the beam-charge flare placements <paramref name="document"/> holds.</summary>
    internal static BeamFlarePlacements Compile(ChargeFlarePlacementDocument document) => new(Compile(document, ChargeFlareSource.Beam));

    /// <summary>Compiles the Grapple flare placements <paramref name="document"/> holds.</summary>
    internal static ChargeFlarePlacements CompileGrapple(ChargeFlarePlacementDocument document) =>
        ChargeFlarePlacements.Grapple(Compile(document, ChargeFlareSource.Grapple));

    /// <summary>Validates every standing and running direction key of the source and reads each placement's offset.</summary>
    internal static Dictionary<ChargeFlarePlacement, Offset16<RoomPixels>> Compile(ChargeFlarePlacementDocument document, ChargeFlareSource source)
    {
        ChargeFlarePlacement[] placements = [.. ChargeFlarePlacements.Placements(source)];
        if (document.Version != ChargeFlarePlacementFile.Version || document.Offsets is null || document.Offsets.Count != placements.Length)
            throw new InvalidDataException($"Charge-flare placement requires version {ChargeFlarePlacementFile.Version} and all standing/running directions.");
        var offsets = new Dictionary<ChargeFlarePlacement, Offset16<RoomPixels>>();
        foreach (ChargeFlarePlacement placement in placements)
        {
            string key = ChargeFlarePlacementFile.Key(placement);
            if (!document.Offsets.TryGetValue(key, out var value) || value is null)
                throw new InvalidDataException($"Missing charge-flare placement {key}.");
            offsets.Add(placement, value.Offset);
        }
        return offsets;
    }
}

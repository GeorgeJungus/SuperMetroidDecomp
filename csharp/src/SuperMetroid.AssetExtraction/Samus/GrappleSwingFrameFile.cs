using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Grapple;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed Grapple swing-frame document (#1502).</summary>
public static partial class GrappleSwingFrameFile
{
    /// <summary>Supported revision of the displayed-frame JSON schema: one frame for each swing direction.</summary>
    public const int Version = 2;

    /// <summary>Strict camel-case JSON settings for the editable swing-direction document.</summary>
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };

    /// <summary>Validates the displayed picture of every swing direction <paramref name="document"/> holds.</summary>
    /// <exception cref="InvalidDataException">The version or a frame is invalid.</exception>
    internal static InstalledGrappleSwingFrames Compile(GrappleSwingFrameDocument document)
    {
        if (document.Version != GrappleSwingFrameFile.Version || document.Frames is null || document.Frames.Length != GrappleSwingDirection.Count ||
            document.Frames.Any(frame => frame is < 0 or >= GrappleSwingDirection.Count))
            throw new InvalidDataException(
                $"Grapple swing frames require version {GrappleSwingFrameFile.Version} and {GrappleSwingDirection.Count} frame indices in 0..{GrappleSwingDirection.Count - 1}.");
        // The document lists each direction's picture in direction order, naming the picture by the direction it was drawn for.
        return new(GrappleSwingDirection.All.ToDictionary(direction => direction,
            direction => new GrappleSwingPicture(GrappleSwingDirection.FromNumber(document.Frames[direction.Number]))));
    }
}

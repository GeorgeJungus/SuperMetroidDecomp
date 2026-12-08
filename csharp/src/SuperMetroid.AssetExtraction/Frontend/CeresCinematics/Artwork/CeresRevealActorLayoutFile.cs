using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

/// <summary>Reads and writes the installed layout of the Zebes reveal's actors.</summary>
public static partial class CeresRevealActorLayoutFile
{

    /// <summary>Checks <paramref name="document"/> and compiles the placements it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static CeresRevealActorPlacements Compile(CeresRevealActorLayoutDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != CeresRevealActorLayoutFormat.Version || document.Actors is null)
            throw new InvalidDataException("Ceres reveal requires a placement for each of its seven actors.");
        foreach (CeresRevealActorPlacement placement in document.Actors)
        {
            if (placement is not null &&
                (!CeresActorScreenCoordinate.IsSigned(placement.X) || !CeresActorScreenCoordinate.IsSigned(placement.Y)))
                throw new InvalidDataException(
                    $"The Zebes reveal's {placement.Role} actor must start at signed screen-pixel coordinates.");
        }
        // Each role must be placed exactly once; the placements reject a missing, repeated or unknown role.
        return new CeresRevealActorPlacements(document.Actors);
    }
}

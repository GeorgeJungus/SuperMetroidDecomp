using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

/// <summary>Reads and writes the installed rear-view Ceres approach actor layout.</summary>
public static partial class CeresFlightActorLayoutFile
{

    /// <summary>Checks <paramref name="document"/> and compiles the placements it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static CeresFlightActorPlacements Compile(CeresFlightActorLayoutDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != CeresFlightActorLayoutFormat.Version || document.Actors is null)
            throw new InvalidDataException("Ceres flight requires a placement for each of its five rear-view actors.");
        foreach (CeresFlightActorPlacement placement in document.Actors)
        {
            if (placement is not null &&
                (!CeresActorScreenCoordinate.IsSigned(placement.X) || !CeresActorScreenCoordinate.IsSigned(placement.Y)))
                throw new InvalidDataException(
                    $"The Ceres flight's {placement.Role} actor must start at signed screen-pixel coordinates.");
        }
        // Each role must be placed exactly once; the placements reject a missing, repeated or unknown role.
        return new CeresFlightActorPlacements(document.Actors);
    }
}

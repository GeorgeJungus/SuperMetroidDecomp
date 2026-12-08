using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

/// <summary>Reads and writes the installed layout of the persistent actors behind Ceres's explosion.</summary>
public static partial class CeresDestructionActorLayoutFile
{

    /// <summary>Checks <paramref name="document"/> and compiles the placements it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static CeresDestructionActorPlacements Compile(CeresDestructionActorLayoutDocument document)
    {
        Ensure.NotNull(document);
        if (document.Version != CeresDestructionActorLayoutFormat.Version || document.Actors is null)
            throw new InvalidDataException("Ceres destruction requires a placement for each of its three actors.");
        foreach (CeresDestructionActorPlacement placement in document.Actors)
        {
            if (placement is not null &&
                (!CeresActorScreenCoordinate.IsSigned(placement.X) || !CeresActorScreenCoordinate.IsSigned(placement.Y)))
                throw new InvalidDataException(
                    $"The Ceres destruction's {placement.Role} actor must start at signed screen-pixel coordinates.");
        }
        // Each role must be placed exactly once; the placements reject a missing, repeated or unknown role.
        return new CeresDestructionActorPlacements(document.Actors);
    }
}

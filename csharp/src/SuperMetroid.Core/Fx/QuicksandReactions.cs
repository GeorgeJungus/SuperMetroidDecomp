namespace SuperMetroid.Core.Fx;

/// <summary>
/// Maridia quicksand's reactions (<see cref="QuicksandDefinitions"/>): which special-air reactions place a sand reaction
/// object, and the surface physics Gravity equipment selects.
/// </summary>
public static partial class QuicksandReactions
{
    /// <summary>Whether <paramref name="reaction"/> is one of the collision sand reactions, each of which places a sand reaction object.</summary>
    internal static bool PlacesObject(SpecialAirCollisionReaction reaction) => Ensure.NotNull(reaction).PlacesSandReaction;
}

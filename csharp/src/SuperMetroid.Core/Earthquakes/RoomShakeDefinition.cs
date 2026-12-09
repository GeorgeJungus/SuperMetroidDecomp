namespace SuperMetroid.Core.Earthquakes;

/// <summary>One earthquake shake's foreground, background and enemy-projectile displacement (<c>EarthquakeShake.Displacement</c>).</summary>
/// <param name="Foreground">The foreground scroll displacement.</param>
/// <param name="Background">The background scroll displacement.</param>
/// <param name="Projectile">Enemy-projectile draw displacement.</param>
internal readonly partial record struct RoomShakeDefinition(
    Offset16<RoomPixels> Foreground, Offset16<BackgroundPixels> Background, Offset16<RoomPixels> Projectile);

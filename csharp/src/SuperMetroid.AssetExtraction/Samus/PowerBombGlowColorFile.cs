using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed Power Bomb glow colour document.</summary>
public static partial class PowerBombGlowColorFile
{
    /// <summary>
    /// Supported schema revision, fixing the sixteen- and thirty-two-entry sequence dimensions; 2 names the file for the
    /// explosion's glow (#1631), and 3 writes each colour as <c>#rrggbb</c> (#2564).
    /// </summary>
    public const int Version = 3;

    /// <summary>JSON resource filename containing the pre-explosion and explosion colour sequences.</summary>
    public const string FileName = "power-bomb-glow-colors.json";

    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static InstalledPowerBombGlowColors Compile(PowerBombGlowColorDocument document)
    {
        if (document.Version != Version)
            throw new InvalidDataException("Power Bomb glow colours require the supported version.");
        return new(
            Compile(document.PreExplosion, SamusShadeDefinitions.PowerBomb.PreExplosionColorCount, "pre-explosion"),
            Compile(document.Explosion, SamusShadeDefinitions.PowerBomb.ExplosionColorCount, "explosion"));
    }

    /// <summary>Checks a sequence's length and reads each colour, which lies on the game's fade scale.</summary>
    private static RgbColor[] Compile(string[]? source, int count, string name)
    {
        if (source is null || source.Length != count)
            throw new InvalidDataException($"Power Bomb {name} requires {count} colours.");
        var colors = new RgbColor[source.Length];
        for (int index = 0; index < source.Length; index++)
            colors[index] = InstalledColourText.ParseOnFadeScale(source[index], $"Power Bomb {name} colour {index}");
        return colors;
    }
}

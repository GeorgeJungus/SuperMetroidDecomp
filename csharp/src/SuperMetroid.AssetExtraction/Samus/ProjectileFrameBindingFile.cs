using SuperMetroid.Core.Samus.Projectiles;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads and writes the installed timed-projectile frame-binding document (#1502).</summary>
public static partial class ProjectileFrameBindingFile
{

    /// <summary>Validates every timed record's visual assignment <paramref name="document"/> holds and binds each record to its composition.</summary>
    /// <exception cref="InvalidDataException">The version, a record or a composition is invalid.</exception>
    internal static InstalledProjectileFrameBindings Compile(ProjectileFrameBindingDocument document)
    {
        if (document.Version != ProjectileFrameBindingFormat.Version || document.Frames is null || document.Unpictured is null ||
            document.Frames.Count + document.Unpictured.Count != ProjectileFrameBindingFormat.FrameCount)
            throw new InvalidDataException($"Projectile frame bindings require version {ProjectileFrameBindingFormat.Version} and all {ProjectileFrameBindingFormat.FrameCount} timed records.");
        Dictionary<string, ProjectileSpriteId> named = ProjectileSpriteDefinitions.All.ToDictionary(sprite => sprite.Name, StringComparer.Ordinal);
        var unpicturedNames = new HashSet<string>(document.Unpictured, StringComparer.Ordinal);
        var compiled = new Dictionary<SamusProjectileFrameId, ProjectileSpriteId>();
        var unpictured = new HashSet<SamusProjectileFrameId>();
        foreach (SamusProjectileFrameId record in SamusProjectileFrameOrder.Frames)
        {
            string key = ProjectileFrameBindingFormat.FrameName(record);
            if (unpicturedNames.Contains(key))
            {
                if (document.Frames.ContainsKey(key))
                    throw new InvalidDataException($"Projectile frame {key} is both pictured and unpictured.");
                unpictured.Add(record);
                continue;
            }
            if (!document.Frames.TryGetValue(key, out string? spriteName) || spriteName is null ||
                !named.TryGetValue(spriteName, out ProjectileSpriteId sprite))
                throw new InvalidDataException($"Projectile frame {key} has no legal sprite identity.");
            compiled.Add(record, sprite);
        }
        return new(compiled, unpictured);
    }

    /// <summary>Strict camel-case schema options used consistently by load and write.</summary>
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true,
    };
}

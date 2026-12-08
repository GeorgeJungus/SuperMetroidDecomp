using SuperMetroid.Core.Samus.Projectiles;
using System.Text.Json;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="ProjectileFrameBindingFile"/> only the classic game's installation uses.</summary>
public static partial class ProjectileFrameBindingFileClassicExtensions
{
    extension(ProjectileFrameBindingFile)
    {
        /// <summary>Loads the frame bindings installed in projectile directory <paramref name="directory"/>, as the player may have edited them.</summary>
        /// <exception cref="InvalidDataException">The document is invalid.</exception>
        public static InstalledProjectileFrameBindings LoadInstalled(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            using FileStream json = File.OpenRead(Path.Combine(directory, ProjectileFrameBindingFormat.FileName));
            return ProjectileFrameBindingFile.Load(json);
        }

        /// <summary>Validates every timed record's visual assignment and binds each record to the composition its document names.</summary>
        /// <param name="json">UTF-8 JSON source consumed from its current position and left open.</param>
        /// <returns>The composition of every timed record, detached from the document dictionary; durations, radii, trails and damage are gameplay and not installed here.</returns>
        /// <exception cref="InvalidDataException">The JSON contains duplicate or unknown properties, an unsupported version, an incomplete record set, or a composition outside the required set.</exception>
        public static InstalledProjectileFrameBindings Load(Stream json)
        {
            ProjectileFrameBindingDocument document;
            document = JsonAssetDocument.Read(json, ClassicJson.Info<ProjectileFrameBindingDocument>(ProjectileFrameBindingFile.Options), "projectile frame-binding");
            return ProjectileFrameBindingFile.Compile(document);
        }

        /// <summary>Serializes the editable record-to-sprite bindings to indented camel-case UTF-8 JSON.</summary>
        /// <param name="document">Complete timed-record assignments to serialize; the dictionary is not retained.</param>
        /// <returns>JSON bytes for <see cref="ProjectileFrameBindingFormat.FileName"/>.</returns>
        public static byte[] Write(ProjectileFrameBindingDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.ProjectileFrameBindingDocument>(ProjectileFrameBindingFile.Options));
    }
}

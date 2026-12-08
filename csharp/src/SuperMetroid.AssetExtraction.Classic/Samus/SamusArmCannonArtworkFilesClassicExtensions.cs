using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusArmCannonArtworkFiles"/> only the classic game's installation uses.</summary>
public static partial class SamusArmCannonArtworkFilesClassicExtensions
{
    extension(SamusArmCannonArtworkFiles)
    {
        /// <summary>
        /// Installs what the game binds of the arm cannon (#1638): each pose's typed placement, decoded by the import from the
        /// extracted descriptors for the animation frames the pose shows. The descriptors, appearances and tile selections stay
        /// with the import.
        /// </summary>
        /// <param name="directory">Artwork directory receiving <c>samus-arm-cannon.json</c>, which is overwritten.</param>
        /// <param name="layout">The placements to install.</param>
        /// <exception cref="IOException">Filesystem output fails.</exception>
        internal static void Install(string directory, SamusArmCannonLayout layout)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            Ensure.NotNull(layout);
            File.WriteAllBytes(Path.Combine(directory, SamusArmCannonArtworkFormat.JsonFileName), layout.Write());
        }

        /// <summary>
        /// Loads what the game binds of the installed arm cannon, as the player may have edited it: each pose's drawing order,
        /// directions and displacements (#1638). No descriptor, appearance, character page or manifest (#1693) is read.
        /// </summary>
        /// <param name="directory">Artwork directory containing the required layout JSON.</param>
        /// <exception cref="InvalidDataException">Strict JSON or the tables are invalid; admission errors identify the offending filename.</exception>
        /// <exception cref="IOException">A required installed file cannot be read.</exception>
        public static SamusArmCannonLayout Load(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            return SamusArtworkFile.Read(Path.Combine(directory, SamusArmCannonArtworkFormat.JsonFileName)).Compile(SamusArmCannonLayout.Read);
        }
    }
}

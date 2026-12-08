using System.Security.Cryptography;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="ProjectilePresentationFiles"/> only the classic game's installation uses.</summary>
public static partial class ProjectilePresentationFilesClassicExtensions
{
    /// <summary>Retains a file's identity through codec admission without hiding the original failure.</summary>
    private sealed partial record ProjectileFile(string Path, byte[] Bytes)
    {
        /// <summary>Decodes the installed bytes while adding their file path to malformed-asset diagnostics.</summary>
        internal T Compile<T>(Func<Stream, T> compile)
        {
            using var stream = new MemoryStream(Bytes, writable: false);
            try { return compile(stream); }
            catch (InvalidDataException error)
            {
                throw new InvalidDataException($"Invalid projectile asset {Path}: {error.Message}", error);
            }
        }

    }

    /// <summary>The installed projectile presentation documents whose contents form the presentation identity (#633, #1636).</summary>
    private sealed partial record ProjectilePresentationSourceFiles
    {
        /// <summary>Charge-flare placement data relative to Samus's pose.</summary>
        public required ProjectileFile FlarePlacement { get; init; }

        /// <summary>Grapple flare placement independent of charge-flare placement.</summary>
        public required ProjectileFile GrappleFlare { get; init; }

        /// <summary>Grapple swinging frame selection and placement.</summary>
        public required ProjectileFile GrappleSwing { get; init; }

        /// <summary>Native projectile frame identities mapped to editable displayed frames.</summary>
        public required ProjectileFile FrameBindings { get; init; }
    }

    extension(ProjectilePresentationFiles)
    {
        /// <summary>Writes the documents into the installer's unpublished staging directory after ROM validation.</summary>
        public static void Extract(ISnesAddressSpace validatedBus, string directory)
        {
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(Path.Combine(directory, ProjectileFrameBindingFormat.FileName), ProjectileFrameBindingFile.Write(ProjectileFrameBindingExtractor.Document(validatedBus)));
            File.WriteAllBytes(Path.Combine(directory, GrappleSwingFrameExtractor.FileName), GrappleSwingFrameFile.Write(GrappleSwingFrameExtractor.Document(validatedBus)));
            File.WriteAllBytes(Path.Combine(directory, GrappleFlarePlacementDefinitions.FileName), ChargeFlarePlacementFile.Write(GrappleFlarePlacementExtractor.Document(validatedBus)));
            File.WriteAllBytes(Path.Combine(directory, ChargeFlarePlacementExtractor.FileName), ChargeFlarePlacementFile.Write(ChargeFlarePlacementExtractor.Document(validatedBus)));
        }

        /// <summary>
        /// Loads the installed projectile documents, as the player may have edited them. No character page (#1636), beam colour
        /// (#1637), Hyper Beam colour (#1693), composition (#1638) or manifest (#1693) is read. An invalid file fails loudly with
        /// its path.
        /// </summary>
        public static InstalledProjectilePresentation Load(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            ProjectileFile frameBindings = Read(ProjectileFrameBindingFormat.FileName);
            ProjectileFile flarePlacement = Read(ChargeFlarePlacementExtractor.FileName);
            ProjectileFile grappleFlare = Read(GrappleFlarePlacementDefinitions.FileName);
            ProjectileFile grappleSwing = Read(GrappleSwingFrameExtractor.FileName);
            return new(
                ProjectilePresentationFiles.Identity(new ProjectilePresentationSourceFiles { FlarePlacement = flarePlacement, GrappleFlare = grappleFlare, GrappleSwing = grappleSwing, FrameBindings = frameBindings }),
                flarePlacement.Compile(ChargeFlarePlacementFile.Load),
                new InstalledGrapplePresentation(grappleFlare.Compile(ChargeFlarePlacementFile.LoadGrapple), grappleSwing.Compile(GrappleSwingFrameFile.Load)),
                frameBindings.Compile(ProjectileFrameBindingFile.Load));

            ProjectileFile Read(string name)
            {
                string path = Path.Combine(directory, name);
                return new(path, File.ReadAllBytes(path));
            }
        }

        /// <summary>Encodes a projectile asset's SHA-256 digest as uppercase hexadecimal.</summary>
        private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));

        /// <summary>
        /// Hashes fixed-size component digests in a fixed order for the installed documents: the installation holds no
        /// character page (#1636), so the identity covers every installed file.
        /// </summary>
        private static string Identity(ProjectilePresentationSourceFiles files)
        {
            // Fixed-size component hashes in a fixed order prevent ambiguous concatenation.
            return ProjectilePresentationFiles.Hash(System.Text.Encoding.ASCII.GetBytes(ProjectilePresentationFiles.Hash(files.FlarePlacement.Bytes) + ProjectilePresentationFiles.Hash(files.GrappleFlare.Bytes) + ProjectilePresentationFiles.Hash(files.GrappleSwing.Bytes) + ProjectilePresentationFiles.Hash(files.FrameBindings.Bytes)));
        }
    }
}

using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;
using SuperMetroid.Core.Enemies;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The members of <see cref="EnemyOverreadFiles"/> only the classic game's installation uses.</summary>
public static partial class EnemyOverreadFilesClassicExtensions
{
    extension(EnemyOverreadFiles)
    {
        /// <summary>
        /// Decodes every enemy over-read and writes the results as JSON. No manifest is written (#1693): the document names its
        /// own format, and the cartridge it was decoded from is the installation receipt's.
        /// </summary>
        /// <param name="bus">Cartridge source for the reads.</param>
        /// <param name="directory">Destination directory, created if absent; an existing file is replaced.</param>
        public static void Extract(ISnesAddressSpace bus, string directory)
        {
            Ensure.NotNull(bus);
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            IImportCartridgeSource cartridge = bus;
            Directory.CreateDirectory(directory);
            EnemyOverreadDocument document = EnemyOverreadDecoding.Decode(cartridge);
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Enemies.EnemyOverreadDocument>(EnemyOverreadFormat.JsonOptions));
            File.WriteAllBytes(Path.Combine(directory, EnemyOverreadFormat.FileName), bytes);
        }

        /// <summary>Loads the installed file, as the player may have edited it.</summary>
        /// <param name="directory">Installed overread directory holding the file.</param>
        /// <exception cref="InvalidDataException">The file's format or shape is invalid.</exception>
        public static EnemyOverreadServices Load(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            byte[] bytes = File.ReadAllBytes(Path.Combine(directory, EnemyOverreadFormat.FileName));
            return EnemyOverreadFiles.Read(new MemoryStream(bytes, writable: false));
        }

        /// <summary>Reads and validates an overread document and builds its services.</summary>
        private static EnemyOverreadServices Read(Stream json) =>
            EnemyOverreadFiles.Build(JsonAssetDocument.Read(json, ClassicJson.Info<EnemyOverreadDocument>(EnemyOverreadFormat.JsonOptions), "Enemy overread"));
    }
}

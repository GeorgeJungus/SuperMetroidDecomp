using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Rooms.Xray;
using SuperMetroid.Core.Samus.Abilities.Artwork;
using SuperMetroid.Core;
using System.Text.Json;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="XrayRevealVisualFiles"/> only the classic game's installation uses.</summary>
public static partial class XrayRevealVisualFilesClassicExtensions
{
    extension(XrayRevealVisualFiles)
    {
        /// <summary>Writes the X-ray reveal rules, the tanks' reveals and the special rooms' overlays (<see cref="Document"/>).</summary>
        /// <param name="document">The reveals, decoded from the cartridge.</param>
        /// <param name="directory">Family directory, created before native validation; receives a new <see cref="VisualFileName"/> file and no manifest (#1693), the document naming its own format and the installation receipt the cartridge.</param>
        /// <remarks>Drawable rules are grouped by collision kind and definition. Item and room-overlay level words are decoded to appearances by <see cref="RoomLevelWordCodec"/>; room coordinates are unsigned 16-pixel block positions. The create-new write refuses an existing output.</remarks>
        /// <exception cref="ArgumentException">The directory is null, empty, or whitespace.</exception>
        /// <exception cref="IOException">An output exists or filesystem access fails.</exception>
        internal static void Write(XrayRevealVisualFiles.XrayRevealVisualDocument document, string directory)
        {
            Ensure.NotNull(document);
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            Directory.CreateDirectory(directory);
            byte[] json = JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.XrayRevealVisualFiles.XrayRevealVisualDocument>(XrayRevealVisualFiles.JsonOptions));
            using var file = new FileStream(Path.Combine(directory, XrayRevealVisualFiles.VisualFileName), FileMode.CreateNew, FileAccess.Write);
            file.Write(json);
        }

        /// <summary>Validates the installed version-nine X-ray presentation as the player left it, retaining native rule selection, copy geometry, extensions, and area gating.</summary>
        /// <param name="directory">Family directory containing the installed reveal JSON.</param>
        /// <returns>A ROM-independent catalog with copied rule operands, each tank kind's reveal, and ordered special-room tile lists.</returns>
        /// <remarks>Loading does not repeat cartridge reads. Strict JSON rejects unknown/missing constructor properties. Every entry must name a compiled drawable rule with its shape, every drawable rule must be covered once, and the special rooms keep their identities; blocks, appearances, tile lists and byte-range room coordinates may change.</remarks>
        /// <exception cref="ArgumentException"><paramref name="directory"/> is null, empty, or whitespace.</exception>
        /// <exception cref="InvalidDataException">The format, strict JSON schema, rule coverage/shape, a rule's block count, or overlay identities are invalid.</exception>
        /// <exception cref="IOException">The installed reveal JSON cannot be read.</exception>
        public static InstalledXrayReveals Load(string directory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directory);
            string path = Path.Combine(directory, XrayRevealVisualFiles.VisualFileName);
            return XrayRevealVisualFiles.Compile(XrayRevealVisualFiles.ReadJson<XrayRevealVisualFiles.XrayRevealVisualDocument>(path), path);
        }

        /// <summary>Reads an installed file before applying strict X-ray JSON deserialization.</summary>
        private static T ReadJson<T>(string path) where T : class =>
            XrayRevealVisualFiles.ReadJson<T>(File.ReadAllBytes(path), path);

        /// <summary>Deserializes known JSON bytes with strict property and constructor rules and path-aware errors.</summary>
        private static T ReadJson<T>(byte[] bytes, string path) where T : class
        {
            using var stream = new MemoryStream(bytes, writable: false);
            return JsonAssetDocument.Read(stream, ClassicJson.Info<T>(XrayRevealVisualFiles.JsonOptions), $"X-ray {path}");
        }
    }
}

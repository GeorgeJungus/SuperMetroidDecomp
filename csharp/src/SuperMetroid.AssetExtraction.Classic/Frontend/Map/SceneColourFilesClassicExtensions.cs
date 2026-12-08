using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Fx;
using SuperMetroid.Core.Fx.Artwork;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Compatibility;
using System.Text.Json;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>The members of <see cref="SceneColourFiles"/> only the classic game's installation uses.</summary>
public static partial class SceneColourFilesClassicExtensions
{
    extension(SceneColourFiles)
    {
        /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
        internal static byte[] Write(SceneColourDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Map.SceneColourDocument>(ArtworkJson.Options));

        /// <summary>Reads the installed scene colours.</summary>
        /// <param name="json">The installed document, read from its current position.</param>
        /// <exception cref="InvalidDataException">
        /// The document is invalid or names another version, a Zebes area's world-map backdrop is missing or another area is
        /// named, or a colour is missing, is not written as <c>#rrggbb</c> or lies off the game's fade scale.
        /// </exception>
        public static SceneColours Read(Stream json)
        {
            SceneColourDocument document = JsonAssetDocument.Read(json, ClassicJson.Info<SceneColourDocument>(ArtworkJson.Options), "scene colours");
            return SceneColourFiles.Compile(document);
        }
    }
}

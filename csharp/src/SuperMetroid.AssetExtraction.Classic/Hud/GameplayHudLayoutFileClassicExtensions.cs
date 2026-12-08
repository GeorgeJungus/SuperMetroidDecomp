using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Hud.Artwork;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>The members of <see cref="GameplayHudLayoutFile"/> only the classic game's installation uses.</summary>
public static partial class GameplayHudLayoutFileClassicExtensions
{
    extension(GameplayHudLayoutFile)
    {
        /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
        internal static byte[] Write(GameplayHudLayoutDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Hud.GameplayHudLayoutDocument>(ArtworkJson.Options));

        /// <summary>Reads and validates an installed gameplay-HUD layout.</summary>
        /// <param name="json">The UTF-8 JSON document stream.</param>
        /// <returns>The layout the game places the HUD's images by.</returns>
        /// <exception cref="InvalidDataException">The document is malformed, incomplete, or places an element outside the HUD's band.</exception>
        public static GameplayHudPresentation Read(Stream json)
        {
            Ensure.NotNull(json);
            byte[] source;
            using (var buffer = new MemoryStream())
            {
                json.CopyTo(buffer);
                source = buffer.ToArray();
            }
            GameplayHudLayoutDocument document;
            try
            {
                document = JsonAssetDocument.Read<GameplayHudLayoutDocument>(source, ArtworkJson.Options);
            }
            catch (JsonException error)
            {
                throw new InvalidDataException("Invalid gameplay HUD layout JSON.", error);
            }
            return GameplayHudLayoutFile.Compile(document);
        }
    }
}

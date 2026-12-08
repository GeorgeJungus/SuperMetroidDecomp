using SuperMetroid.Core;
using System.Text.Json;
using SuperMetroid.Core.Frontend.GameOver.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;

/// <summary>The members of <see cref="GameOverLayoutFile"/> only the classic game's installation uses.</summary>
public static partial class GameOverLayoutFileClassicExtensions
{
    extension(GameOverLayoutFile)
    {
        /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
        internal static byte[] Write(GameOverPlacementDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork.GameOverPlacementDocument>(ArtworkJson.Options));

        /// <summary>Reads and validates the installed layout the game binds.</summary>
        /// <exception cref="InvalidDataException">The JSON, version, coordinates or duration are invalid.</exception>
        public static GameOverPresentation Read(Stream json)
        {
            GameOverPlacementDocument document;
            try { document = JsonAssetDocument.Read<GameOverPlacementDocument>(json, ArtworkJson.Options); }
            catch (JsonException error) { throw new InvalidDataException("Invalid game-over layout JSON.", error); }
            return GameOverLayoutFile.Compile(document);
        }
    }
}

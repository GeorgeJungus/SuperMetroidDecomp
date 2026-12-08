using SuperMetroid.Core.Frontend.Options;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Spatial;
using System.Text.Json;
using SuperMetroid.Core.Frontend.Options.Artwork;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Frontend.Options.Artwork;

/// <summary>The members of <see cref="GameOptionsLayoutFile"/> only the classic game's installation uses.</summary>
public static partial class GameOptionsLayoutFileClassicExtensions
{
    extension(GameOptionsLayoutFile)
    {
        /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
        internal static byte[] Write(GameOptionsPlacementDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Frontend.Options.Artwork.GameOptionsPlacementDocument>(ArtworkJson.Options));

        /// <summary>Reads and validates the installed layout the game binds.</summary>
        /// <exception cref="InvalidDataException">The JSON, version, anchors or duration are invalid.</exception>
        public static GameOptionsPresentation Read(Stream json)
        {
            GameOptionsPlacementDocument document;
            try { document = JsonAssetDocument.Read<GameOptionsPlacementDocument>(json, ArtworkJson.Options); }
            catch (JsonException error) { throw new InvalidDataException("Invalid options layout JSON.", error); }
            return GameOptionsLayoutFile.Compile(document);
        }
    }
}

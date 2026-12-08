using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Samus.Colours;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="PowerBombGlowColorFile"/> only the classic game's installation uses.</summary>
public static partial class PowerBombGlowColorFileClassicExtensions
{
    extension(PowerBombGlowColorFile)
    {
        /// <summary>Validates the installed glow colour JSON and keeps both complete colour sequences as installed, without changing phase or radius mechanics.</summary>
        /// <param name="json">UTF-8 JSON source consumed from its current position and left open.</param>
        /// <returns>Every colour of both sequences, detached from the document arrays.</returns>
        /// <exception cref="ArgumentNullException">The source stream is null.</exception>
        /// <exception cref="InvalidDataException">The JSON contains duplicate or unknown properties, an unsupported version, incorrect sequence lengths, or a colour not written as <c>#rrggbb</c> or off the game's fade scale.</exception>
        public static InstalledPowerBombGlowColors Read(Stream json)
        {
            Ensure.NotNull(json);
            PowerBombGlowColorDocument document;
            document = JsonAssetDocument.Read(json, ClassicJson.Info<PowerBombGlowColorDocument>(ArtworkJson.Options), "Power Bomb glow colour");
            return PowerBombGlowColorFile.Compile(document);
        }

        /// <summary>Serializes the editable sequences to indented camel-case UTF-8 JSON.</summary>
        /// <param name="document">The two complete colour sequences to serialize; the writer does not retain their collections.</param>
        /// <returns>JSON bytes for <see cref="FileName"/>.</returns>
        public static byte[] Write(PowerBombGlowColorDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(document, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.PowerBombGlowColorDocument>(ArtworkJson.Options));
    }
}

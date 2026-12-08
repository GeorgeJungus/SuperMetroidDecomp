using SuperMetroid.Core.Assets;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>The members of <see cref="MotherBrainBeamColourFile"/> only the classic game's installation uses.</summary>
public static partial class MotherBrainBeamColourFileClassicExtensions
{
    extension(MotherBrainBeamColourFile)
    {
        /// <summary>Serialises the document as the installed UTF-8 JSON.</summary>
        internal static byte[] Write(MotherBrainBeamColourDocument document) =>
            JsonSerializer.SerializeToUtf8Bytes(Ensure.NotNull(document), global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Bosses.MotherBrain.MotherBrainBeamColourDocument>(ArtworkJson.Options));

        /// <summary>Reads the beam backdrop's colours a document holds, as installed.</summary>
        /// <param name="json">UTF-8 JSON consumed from its current position and left open.</param>
        /// <returns>The beam backdrop's first colour and its cycle.</returns>
        /// <exception cref="InvalidDataException">
        /// The JSON is malformed, names another version, holds no cycle colour, or a colour is not written as <c>#rrggbb</c> or
        /// is off the game's fade scale.
        /// </exception>
        public static MotherBrainRainbowBeamColours Read(Stream json)
        {
            Ensure.NotNull(json);
            MotherBrainBeamColourDocument document = JsonAssetDocument.Read(
                json, ClassicJson.Info<MotherBrainBeamColourDocument>(ArtworkJson.Options), "Mother Brain beam colours");
            return MotherBrainBeamColourFile.Compile(document);
        }
    }
}

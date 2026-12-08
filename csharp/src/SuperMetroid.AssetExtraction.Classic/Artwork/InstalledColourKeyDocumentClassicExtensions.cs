using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The members of <see cref="InstalledColourKeyDocument"/> only the classic game's installation uses.</summary>
internal static partial class InstalledColourKeyDocumentClassicExtensions
{
    extension(InstalledColourKeyDocument installedColourKeyDocument)
    {
        /// <summary>The key the entry names.</summary>
        /// <param name="context">Names the manifest entry in a failure.</param>
        /// <exception cref="InvalidDataException">The colour is not written as <c>#rrggbb</c> or the region is negative.</exception>
        internal ColourKey ToKey(string context) => installedColourKeyDocument.Region >= 0
            ? new ColourKey(InstalledColourText.Parse(installedColourKeyDocument.Colour, context), installedColourKeyDocument.Region)
            : throw new InvalidDataException($"{context} names recolour region {installedColourKeyDocument.Region}, below zero.");
    }
}

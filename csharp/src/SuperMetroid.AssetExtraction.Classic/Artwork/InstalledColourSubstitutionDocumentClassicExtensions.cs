using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The members of <see cref="InstalledColourSubstitutionDocument"/> only the classic game's installation uses.</summary>
internal static partial class InstalledColourSubstitutionDocumentClassicExtensions
{
    extension(InstalledColourSubstitutionDocument installedColourSubstitutionDocument)
    {
        /// <summary>The substitution the entry names.</summary>
        /// <param name="context">Names the manifest entry in a failure.</param>
        /// <exception cref="InvalidDataException">A colour is not written as <c>#rrggbb</c> or the region is negative.</exception>
        internal KeyedSubstitution ToSubstitution(string context) => installedColourSubstitutionDocument.Region >= 0
            ? new KeyedSubstitution(new ColourKey(InstalledColourText.Parse(installedColourSubstitutionDocument.Colour, context), installedColourSubstitutionDocument.Region), InstalledColourText.Parse(installedColourSubstitutionDocument.Shows, context))
            : throw new InvalidDataException($"{context} names recolour region {installedColourSubstitutionDocument.Region}, below zero.");
    }
}

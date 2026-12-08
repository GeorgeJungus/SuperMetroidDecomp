using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Botwoon.Artwork;
using SuperMetroid.Core.Bosses.Botwoon;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Reads and writes the installed Botwoon colour document.</summary>
public static partial class BotwoonColorFile
{
    /// <summary>Checks <paramref name="document"/> and compiles it to the catalog it describes.</summary>
    /// <exception cref="InvalidDataException">The document is invalid.</exception>
    internal static BotwoonColorCatalog Compile(BotwoonColorDocument document)
    {
        if (document.Version != BotwoonColorFormat.Version)
            throw new InvalidDataException("Botwoon colors require the supported version.");
        return new(Rgb5Rows.CompileKeyed(document.Health, BotwoonHealthBandDefinitions.InOrderShown, band => band.Key,
            BotwoonColorFormat.ColorsPerPalette, "Botwoon health band"));
    }
}

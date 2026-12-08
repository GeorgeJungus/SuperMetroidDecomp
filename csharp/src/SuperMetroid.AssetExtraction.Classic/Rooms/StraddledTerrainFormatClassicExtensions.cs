using System.Text.Json;
using System.Text.Json.Serialization;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="StraddledTerrainFormat"/> only the classic game's installation uses: the installed straddled-terrain file's name and options.</summary>
internal static partial class StraddledTerrainFormatClassicExtensions
{
    /// <summary>Shared camel-case, case-insensitive JSON options that reject unknown fields; the file is written compactly.</summary>
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        TypeInfoResolver = InstalledDocumentElements.Resolver,
    };

    extension(StraddledTerrainFormat)
    {
        /// <summary>JSON filename holding the decoded results.</summary>
        internal static string FileName => "straddled-terrain.json";

        /// <summary>Shared camel-case, case-insensitive JSON options that reject unknown fields; the file is written compactly.</summary>
        internal static JsonSerializerOptions JsonOptions => Options;
    }
}

using System.Text.Json;
using System.Text.Json.Serialization;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The members of <see cref="EnemyOverreadFormat"/> only the classic game's installation uses: the installed enemy overread file's name and options.</summary>
internal static partial class EnemyOverreadFormatClassicExtensions
{
    /// <summary>Shared camel-case, case-insensitive JSON options that reject unknown fields; the file is written compactly.</summary>
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        TypeInfoResolver = InstalledDocumentElements.Resolver,
        RespectRequiredConstructorParameters = true,
    };

    extension(EnemyOverreadFormat)
    {
        /// <summary>JSON filename holding the decoded results.</summary>
        internal static string FileName => "enemy-overreads.json";

        /// <summary>Shared camel-case, case-insensitive JSON options that reject unknown fields; the file is written compactly.</summary>
        internal static JsonSerializerOptions JsonOptions => Options;
    }
}

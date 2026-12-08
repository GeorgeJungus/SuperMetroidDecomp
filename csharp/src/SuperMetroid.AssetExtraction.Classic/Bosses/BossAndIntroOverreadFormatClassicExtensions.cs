using System.Text.Json;
using System.Text.Json.Serialization;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>The members of <see cref="BossAndIntroOverreadFormat"/> only the classic game's installation uses: the installed boss and intro overread file's name and options.</summary>
internal static partial class BossAndIntroOverreadFormatClassicExtensions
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

    extension(BossAndIntroOverreadFormat)
    {
        /// <summary>JSON filename holding the decoded results.</summary>
        internal static string FileName => "boss-intro-overreads.json";

        /// <summary>Shared camel-case, case-insensitive JSON options that reject unknown fields; the file is written compactly.</summary>
        internal static JsonSerializerOptions JsonOptions => Options;
    }
}

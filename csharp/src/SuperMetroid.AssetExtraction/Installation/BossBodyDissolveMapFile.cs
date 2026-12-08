using SuperMetroid.Core;
using System.Text.Json;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Enemies.BossBodies;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Installation;

/// <summary>
/// The installed dissolve maps of the boss body pictures a dissolve erases (#2478), one <c>.dissolve</c> file in
/// <c>game/dissolve-maps/</c> apart from the pictures: each map once, by its tag, giving each pixel of a picture the band of
/// the dissolve that shows it and the steps after which the dissolve erases it, as Crocomire's melt images dissolve
/// (<see cref="PictureDissolve"/>). A boss body frame whose picture dissolves names its map's tag. It is JSON:
/// <c>{ "version": 2, "maps": { "Crocomire MeltingFirst": { "size": { "x": W, "y": H }, "rows": [ [ [count], [band, steps, count], ... ], ... ] } } }</c>,
/// each map's rows from the top a run-length list from the left whose counts cover exactly the picture's width: a run of
/// pixels the dissolve keeps holds only its count, and a run it erases its band, its steps and its count.
/// </summary>
internal static partial class BossBodyDissolveMapFile
{
    /// <summary>
    /// The map format's revision: 1 held each dissolving boss body picture's map once, by its tag (#2478); 2 spells a kept
    /// run by its count alone (#2558).
    /// </summary>
    internal const int Version = 2;

    /// <summary>The map file's extension.</summary>
    internal const string Extension = ".dissolve";

    /// <summary>The map file's name, in the dissolve map directory.</summary>
    internal const string FileName = "boss-bodies" + Extension;

    /// <summary>Camel-case fields; unknown fields are rejected.</summary>
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = false,
        RespectNullableAnnotations = true,
        TypeInfoResolver = InstalledDocumentElements.Resolver,
    };

    /// <summary>The map file.</summary>
    /// <param name="Version">The format revision.</param>
    /// <param name="Maps">Every map, by tag.</param>
    internal sealed partial record Document(int Version, Dictionary<string, MapDocument> Maps);

    /// <summary>One map.</summary>
    /// <param name="Size">The width and height of the picture it is for.</param>
    /// <param name="Rows">Each row's runs: a kept run's count, or an erased run's band, steps, then count.</param>
    internal sealed partial record MapDocument(Extent16<ImagePixels> Size, int[][][] Rows);
}

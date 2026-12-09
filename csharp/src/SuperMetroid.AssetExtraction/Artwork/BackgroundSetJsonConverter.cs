using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>Reads and writes a <see cref="BackgroundSet"/> in an installed document by its installed key (#2520).</summary>
internal sealed partial class BackgroundSetJsonConverter() : WrittenKeyJsonConverter<BackgroundSet>(BackgroundSetKeys.Written);

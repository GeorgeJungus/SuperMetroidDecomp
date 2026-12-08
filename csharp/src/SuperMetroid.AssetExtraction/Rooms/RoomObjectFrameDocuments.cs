using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Installation;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The documents of every room object's pictured frames, decoded from the cartridge once, each under the installation
/// directory its family is kept in: the classic installation writes each one there, the room objects' catalogs compile
/// from them, and the Rebirth game's assets read their cells.
/// </summary>
internal sealed partial class RoomObjectFrameDocuments
{
    /// <summary>Each room object's family: its directory, what the installer says as it writes it, its file and its document.</summary>
    internal static IReadOnlyList<RoomObjectFrameDocumentFamily> Families { get; } =
    [
        Of(GameInstallationLayout.RoomObjectShotBlockVisualDirectoryName, "Extracting shot-block PLM visuals...", RoomObjectShotBlockVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectGrappleBlockVisualDirectoryName, "Extracting Grapple-block PLM visuals...", RoomObjectGrappleBlockVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectStationVisualDirectoryName, "Extracting station PLM visuals...", RoomObjectStationVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectBlueDoorVisualDirectoryName, "Extracting blue-door PLM visuals...", RoomObjectBlueDoorVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectColoredDoorVisualDirectoryName, "Extracting colored-door PLM visuals...", RoomObjectColoredDoorVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectGreyDoorVisualDirectoryName, "Extracting grey-door PLM visuals...", RoomObjectGreyDoorVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectEyeDoorVisualDirectoryName, "Extracting eye-door PLM visuals...", RoomObjectEyeDoorVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectMotherBrainGlassVisualDirectoryName, "Extracting Mother Brain glass PLM visuals...", RoomObjectMotherBrainGlassVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectNoobTubeVisualDirectoryName, "Extracting n00b-tube PLM visuals...", RoomObjectNoobTubeVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectDownwardGateVisualDirectoryName, "Extracting downward-gate PLM visuals...", RoomObjectDownwardGateVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectElevatorPlatformVisualDirectoryName, "Extracting elevator-platform PLM visuals...", RoomObjectElevatorPlatformVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectEscapeGateVisualDirectoryName, "Extracting Mother Brain escape-gate visuals...", RoomObjectEscapeGateVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectBombTorizoHandVisualDirectoryName, "Extracting Bomb Torizo hand visuals...", RoomObjectBombTorizoHandVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectDraygonCannonVisualDirectoryName, "Extracting Draygon cannon visuals...", RoomObjectDraygonCannonVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectPhantoonDoorVisualDirectoryName, "Extracting Phantoon door visuals...", RoomObjectPhantoonDoorVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectChozoStatueVisualDirectoryName, "Extracting Chozo statue terrain visuals...", RoomObjectChozoStatueVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectLinkedRestoreVisualDirectoryName, "Extracting linked-block restoration visuals...", RoomObjectLinkedRestoreVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectTourianAccessVisualDirectoryName, "Extracting Tourian access-floor visuals...", RoomObjectTourianAccessVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectSpeedBoosterVisualDirectoryName, "Extracting Speed Booster bomb-reveal visuals...", RoomObjectSpeedBoosterVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectMaridiaElevatubeVisualDirectoryName, "Extracting Maridia elevatube visuals...", RoomObjectMaridiaElevatubeVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectSporeSpawnCeilingVisualDirectoryName, "Extracting Spore Spawn ceiling visuals...", RoomObjectSporeSpawnCeilingVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectSamusEaterVisualDirectoryName, "Extracting Samus Eater plant visuals...", RoomObjectSamusEaterVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectBotwoonWallVisualDirectoryName, "Extracting Botwoon wall visuals...", RoomObjectBotwoonWallVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectKraidVisualDirectoryName, "Extracting Kraid room-object visuals...", RoomObjectKraidVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectCrocomireVisualDirectoryName, "Extracting Crocomire room-object visuals...", RoomObjectCrocomireVisualFiles.Family),
        Of(GameInstallationLayout.RoomObjectMotherBrainFakeDeathVisualDirectoryName, "Extracting Mother Brain fake-death room visuals...", RoomObjectMotherBrainFakeDeathVisualFiles.Family),
        Checked(GameInstallationLayout.RoomObjectCollectibleVisualDirectoryName, "Extracting collectible PLM visuals...", RoomObjectCollectibleVisualFiles.Family, RoomObjectCollectibleVisualFiles.VerifyBlockPairs),
        Of(GameInstallationLayout.RoomObjectRevealAndWallVisualDirectoryName, "Extracting reveal and wall PLM visuals...", RoomObjectRevealAndWallVisualFiles.Family),
    ];

    private readonly IReadOnlyDictionary<string, RoomObjectFrameImageFiles.FrameDocument> _documents;

    /// <summary>The cells of each frame, by directory and then by the frame's name, read once from the documents.</summary>
    private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, RoomObjectFrameImageFiles.FrameCell[]>> _cells;

    private RoomObjectFrameDocuments(IReadOnlyDictionary<string, RoomObjectFrameImageFiles.FrameDocument> documents)
    {
        _documents = documents;
        _cells = documents.ToDictionary(family => family.Key,
            family => (IReadOnlyDictionary<string, RoomObjectFrameImageFiles.FrameCell[]>)family.Value.Frames.ToDictionary(
                frame => frame.Id, frame => frame.Cells, StringComparer.Ordinal), StringComparer.Ordinal);
    }

    /// <summary>Pictures every family's frames from the cartridge.</summary>
    /// <exception cref="InvalidDataException">A frame's draw list differs from what the game draws.</exception>
    internal static RoomObjectFrameDocuments Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new(Families.ToDictionary(family => family.Directory, family => family.Document(bus), StringComparer.Ordinal));
    }

    /// <summary>The document of the family kept under <paramref name="directory"/>.</summary>
    /// <exception cref="ArgumentException">No room object's family is kept there.</exception>
    internal RoomObjectFrameImageFiles.FrameDocument Of(string directory) => _documents.TryGetValue(directory, out RoomObjectFrameImageFiles.FrameDocument? document)
        ? document
        : throw new ArgumentException($"No room object's frames are kept under {directory}.", nameof(directory));

    /// <summary>The cells of the frame named <paramref name="frame"/> of the family kept under <paramref name="directory"/>.</summary>
    /// <exception cref="InvalidDataException">The family has no such frame.</exception>
    internal IReadOnlyList<RoomObjectFrameImageFiles.FrameCell> Cells(string directory, string frame) =>
        _cells.TryGetValue(directory, out IReadOnlyDictionary<string, RoomObjectFrameImageFiles.FrameCell[]>? frames) && frames.TryGetValue(frame, out RoomObjectFrameImageFiles.FrameCell[]? cells)
            ? cells
            : throw new InvalidDataException($"The installation keeps no room object frame {frame} under {directory}.");

    /// <summary>A family whose document is its frames pictured from the cartridge.</summary>
    private static RoomObjectFrameDocumentFamily Of<TFrame>(string directory, string progress, RoomObjectFrameFamily<TFrame> family)
        where TFrame : notnull => new(directory, progress, family.FileName, bus => RoomObjectFrameImageFiles.Document(bus, family));

    /// <summary>A family whose cartridge is checked by <paramref name="check"/> before its frames are pictured.</summary>
    private static RoomObjectFrameDocumentFamily Checked<TFrame>(string directory, string progress, RoomObjectFrameFamily<TFrame> family,
        Action<ISnesAddressSpace> check) where TFrame : notnull =>
        new(directory, progress, family.FileName, bus =>
        {
            check(bus);
            return RoomObjectFrameImageFiles.Document(bus, family);
        });
}

/// <summary>One room object's family of frames, as the installation keeps it.</summary>
/// <param name="Directory">The installation directory the family is kept in.</param>
/// <param name="Progress">What the installer says as it writes the family.</param>
/// <param name="FileName">The family's file in its directory.</param>
/// <param name="Document">Pictures the family's frames from the cartridge.</param>
internal sealed partial record RoomObjectFrameDocumentFamily(string Directory, string Progress, string FileName,
    Func<ISnesAddressSpace, RoomObjectFrameImageFiles.FrameDocument> Document);

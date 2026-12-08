using SuperMetroid.Core.Rooms.Backgrounds;
using SuperMetroid.Tooling;
using static SuperMetroid.Verification.Harness.SuiteTimingVerification;
using SuperMetroid.Core.Rooms.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Rendering;
using SuperMetroid.TestSupport.VerificationImporters;
using SuperMetroid.AssetExtraction.Video;
namespace SuperMetroid.Verification.Rooms.Backgrounds;
using SuperMetroid.Verification.Harness;

/// <summary>Checks the decoded compressed room backgrounds and the Ceres tilemap they show.</summary>
internal static class RoomBackgroundTilemapsVerification
{
    /// <summary>Compares all retail sources and checks Ceres VRAM parity.</summary>
    internal static void VerifyRoomBackgroundTilemapExtraction()
    {
        string romPath = Path.GetFullPath("Super Metroid.smc");
        ISnesAddressSpace bus = CartridgeImportAddressSpaceTooling.LoadRetailRom(romPath);
        RoomBackgroundTilemaps catalog = RoomArtworkDecoder.Backgrounds(bus);
        int[] sources = LibraryBackgroundSourceInventory.Scan(bus)
            .Where(source => source.Command == LibraryBackgroundCommand.Decompress)
            .Select(source => source.SourceAddress).Distinct().Order().ToArray();
        AssertTrue(sources.SequenceEqual(RoomBackgroundSourceDefinitions.Tilemaps.Values.Order()),
            "every retail compressed background source is a named background tilemap");
        // Each named tilemap (#1414) holds the words its cartridge source decompresses to.
        foreach ((RoomBackgroundTilemap tilemap, int source) in RoomBackgroundSourceDefinitions.Tilemaps)
        {
            AssertTrue(catalog.Get(tilemap).Bytes.Span.SequenceEqual(RomDataReader.Decompress(bus, source)),
                $"background tilemap {tilemap} preserves all native tile words");
        }
        const ushort ceresList = 0xe4a5;
        var nativeVram = new SnesVram();
        var selectedVram = new SnesVram();
        SuperMetroid.TestSupport.VerificationImporters.LibraryBackgroundProgramImporter.ExecuteReference(bus, nativeVram, ceresList, activeDoorPointer: 0);
        LibraryBackgroundReplay.Execute(selectedVram, LibraryBackgroundProgramDefinitions.Get(ceresList), picture: LibraryBackgroundPicture.Ordinary, artwork: SuperMetroid.TestSupport.RepositoryInstallation.Verification.BossBodySheetFixtures.LibraryArtwork with { TilemapArt = catalog });
        AssertTrue(nativeVram.ImageEquals(selectedVram),
            "Ceres library BG executes the decoded tilemap with exact VRAM parity and no source reread");
        Console.WriteLine($"  Room background tilemaps: {sources.Length} compressed retail sources decode byte-exactly.");
    }

    /// <summary>Runs the room background extraction check.</summary>
    [VerificationCommand("--room-background-tilemaps")]
    internal static int RoomBackgroundTilemapsCommand()
    {
        Suite(nameof(VerifyRoomBackgroundTilemapExtraction), () => VerifyRoomBackgroundTilemapExtraction());
        return 0;
    }
}

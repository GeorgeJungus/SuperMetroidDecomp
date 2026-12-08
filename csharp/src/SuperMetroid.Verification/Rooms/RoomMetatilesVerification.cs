using SuperMetroid.Core.Assets;
using SuperMetroid.Tooling;
using static SuperMetroid.Verification.Harness.SuiteTimingVerification;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Progression;
using SuperMetroid.TestSupport.RepositoryInstallation.Verification;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Rooms;
namespace SuperMetroid.Verification.Rooms;
using SuperMetroid.Verification.Harness;
using SuperMetroid.Core.World.RoomStates;

/// <summary>
/// Checks the decoded block compositions the block sheets are composed from (#1431) against the compressed cartridge
/// sources.
/// </summary>
internal static class RoomMetatilesVerification
{
    /// <summary>
    /// Checks every distinct CRE and area block table decodes to the cartridge's tile words, and that a Zebes and a Ceres
    /// room's blocks are composed from them.
    /// </summary>
    internal static void VerifyRoomMetatileExtraction()
    {
        string romPath = Path.GetFullPath("Super Metroid.smc");
        if (!File.Exists(romPath))
        {
            Console.WriteLine("  Room metatiles: private ROM absent; retail audit skipped.");
            return;
        }

        CartridgeImportAddressSpace bus = CartridgeImportAddressSpaceTooling.LoadRetailRom(romPath);
        RoomMetatileCatalog catalog = RoomArtworkDecoder.Blocks(bus);
        AssertTrue(BackgroundTileWordBytes.Of(catalog.Cre.BlockTiles.Span).AsSpan().SequenceEqual(
                RomDataReader.Decompress(bus, (int)RoomTilesetSourceDefinitions.CreBlocks)),
            "the CRE blocks keep every tile reference, palette, priority and flip");
        var sources = new HashSet<int>();
        for (byte graphicsSet = 0; graphicsSet < RoomGraphicsSetCodec.Count; graphicsSet++)
            sources.Add(RoomTilesets.Get(RoomGraphicsSetCodec.Decode(graphicsSet)).BlockDefinitionsAddress);
        foreach (int source in sources)
        {
            RoomMetatileAtlas atlas = catalog.Get(SuperMetroid.Core.Rooms.RoomTilesetNative.BlockSetAt(source));
            AssertTrue(BackgroundTileWordBytes.Of(atlas.BlockTiles.Span).AsSpan().SequenceEqual(RomDataReader.Decompress(bus, source)),
                $"metatile source ${source:X6} keeps every tile reference, palette, priority and flip");
        }
        // The tiles of every block a room loads, which extraction pictures, are the cartridge's: the compositions a Zebes
        // and a Ceres room's block sheets were composed from (#1638) equal those freshly decoded.
        foreach (ushort roomPointer in new ushort[] { 0x91f8, 0xdf8d })
        {
            SelectedRoom header = SuperMetroid.TestSupport.RoomHeaderImport.CartridgeRoomHeaderImporter.Load(bus, roomPointer);
            TilesetDefinition tileset = RoomTilesets.Get(header.State.GraphicsSet);
            bool ceres = header.Area == AreaId.Ceres;
            AssertTrue(RoomBlockComposition.StockTiles(catalog, tileset.Blocks, ceres).AsSpan().SequenceEqual(
                    InstalledFixtures.StockBlockTiles(tileset, ceres)),
                $"room $8F:{roomPointer:X4}'s blocks are composed from the cartridge's exact visual blocks");
        }
        Console.WriteLine($"  Room metatiles: CRE and {sources.Count} distinct area block tables decode byte-exactly and are " +
            "the compositions the block sheets are composed from.");
    }

    /// <summary>Runs the focused metatile extraction and room-loader comparison.</summary>
    [VerificationCommand("--room-metatiles")]
    internal static int RoomMetatilesCommand()
    {
        Suite(nameof(VerifyRoomMetatileExtraction), () => VerifyRoomMetatileExtraction());
        return 0;
    }
}

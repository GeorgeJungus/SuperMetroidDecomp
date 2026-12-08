using SuperMetroid.AssetExtraction.Areas.Ceres;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Cinematics;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.CeresCinematics.Artwork;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Spatial;
using System.Buffers.Binary;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>
/// Decodes the opening cinematic's and the Ceres scenes' pages, layouts, maps, sprite families, colours and actor placements
/// from the cartridge. The sheets are composed from them in memory; only the actor layouts and the backdrops are installed.
/// </summary>
internal static partial class IntroArtworkDecoder
{
    /// <summary>Everything of the opening and the Ceres scenes the sheets are composed from.</summary>
    internal static ImportIntroCinematicArtwork Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        IntroCinematicPalette palette = Palette(bus);
        CeresFlightPalette flightPalette = FlightPalette(bus);
        CeresFlightSourceArtwork flight = CeresFlightSourceArtwork.Of(flightPalette.Backdrop,
            CeresFlightActorLayoutFile.Compile(FlightActorsDocument(bus)));
        var parts = new IntroCinematicSceneParts
        {
            Backdrop = palette.Backdrop,
            CeresFlight = flight,
            CeresDestruction = new CeresDestructionArtwork(CeresRevealActorLayoutFile.Compile(RevealActorsDocument(bus)),
                CeresDestructionActorLayoutFile.Compile(DestructionActorsDocument(bus))),
        };
        return new ImportIntroCinematicArtwork(parts, Sprites(bus), Layouts(bus), Characters(bus, flight), palette, flightPalette);
    }

    /// <summary>The opening's 256 colours.</summary>
    internal static IntroCinematicPalette Palette(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var native = new byte[CgramPalettes.ByteCount];
        for (int index = 0; index < native.Length; index++)
            native[index] = bus.ReadCartridgeByte(IntroCinematicSourceDefinitions.Palette + index);
        return new IntroCinematicPalette(Colours(native, "Opening palette"));
    }

    /// <summary>The Ceres approach's 256 colours.</summary>
    internal static CeresFlightPalette FlightPalette(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new CeresFlightPalette(Colours(RomDataReader.ReadFixedBank(bus, CeresCinematicSourceDefinitions.FlightPalette,
            CgramPalettes.ByteCount), "Ceres flight palette"));
    }

    /// <summary>The rear-view actors' starts, read from the operands of their five initializers.</summary>
    internal static CeresFlightActorLayoutDocument FlightActorsDocument(ISnesAddressSpace bus) => new()
    {
        Version = CeresFlightActorLayoutFormat.Version,
        Actors = [.. CeresCinematicSourceDefinitions.RearViewPlacements.Select(source => new CeresFlightActorPlacement
        {
            Role = source.Role, X = Operand(bus, source.FirstOperand), Y = Operand(bus, source.SecondOperand),
        })],
    };

    /// <summary>The Zebes reveal's seven actors' starts; the game keeps no copy of them (#1615).</summary>
    internal static CeresRevealActorLayoutDocument RevealActorsDocument(ISnesAddressSpace bus) => new()
    {
        Version = CeresRevealActorLayoutFormat.Version,
        Actors = [.. CeresCinematicSourceDefinitions.ZebesPlacements.Select(source => new CeresRevealActorPlacement
        {
            Role = source.Role, X = Operand(bus, source.FirstOperand), Y = Operand(bus, source.SecondOperand),
        })],
    };

    /// <summary>The destruction's three initial actors' starts; their movement and callbacks stay in code.</summary>
    internal static CeresDestructionActorLayoutDocument DestructionActorsDocument(ISnesAddressSpace bus) => new()
    {
        Version = CeresDestructionActorLayoutFormat.Version,
        Actors = [.. CeresCinematicSourceDefinitions.DestructionPlacements.Select(source => new CeresDestructionActorPlacement
        {
            Role = source.Role, X = Operand(bus, source.FirstOperand), Y = Operand(bus, source.SecondOperand),
        })],
    };

    /// <summary>The opening's nine sprite families and the destruction's.</summary>
    private static IntroCinematicSprites Sprites(ISnesAddressSpace bus) => new(
        IntroCaretSpritePresentation.Compile(IntroCaretSpriteDocument(bus)),
        IntroNextPageArrowSpritePresentation.Compile(IntroNextPageArrowSpriteDocument(bus)),
        IntroMotherBrainSpritePresentation.Compile(IntroMotherBrainSpriteDocument(bus)),
        IntroMotherBrainExplosionSpritePresentation.Compile(IntroMotherBrainExplosionSpriteDocument(bus)),
        IntroRinkaSpritePresentation.Compile(IntroRinkaSpriteDocument(bus)),
        IntroEggEffectSpritePresentation.Compile(IntroEggEffectSpriteDocument(bus)),
        IntroDiscoveryActorSpritePresentation.Compile(IntroDiscoveryActorSpriteDocument(bus)),
        IntroScientistSpritePresentation.Compile(IntroScientistSpriteDocument(bus)),
        CeresDestructionSpritePresentation.Compile(CeresDestructionSpriteDocument(bus)));

    /// <summary>The opening's frames of the caret.</summary>
    internal static IntroCaretSpriteDocument IntroCaretSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = IntroCaretSpriteVersion.Current.Revision, Frames = Frames(bus, IntroCaretSpriteDefinitions.Frames),
    };

    /// <summary>The opening's frames of the next-page arrow.</summary>
    internal static IntroNextPageArrowSpriteDocument IntroNextPageArrowSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = IntroNextPageArrowSpriteFormat.Version, Frames = Frames(bus, IntroNextPageArrowSpriteDefinitions.Frames),
    };

    /// <summary>The opening's frames of Mother Brain.</summary>
    internal static IntroMotherBrainSpriteDocument IntroMotherBrainSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = IntroMotherBrainSpriteFormat.Version, Frames = Frames(bus, IntroMotherBrainSpriteDefinitions.Frames),
    };

    /// <summary>The opening's frames of Mother Brain's explosion.</summary>
    internal static IntroMotherBrainExplosionSpriteDocument IntroMotherBrainExplosionSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = IntroMotherBrainExplosionSpriteFormat.Version, Frames = Frames(bus, IntroMotherBrainExplosionSpriteDefinitions.Frames),
    };

    /// <summary>The opening's frames of the Rinkas.</summary>
    internal static IntroRinkaSpriteDocument IntroRinkaSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = IntroRinkaSpriteFormat.Version, Frames = Frames(bus, IntroRinkaSpriteDefinitions.Frames),
    };

    /// <summary>The opening's frames of the egg's effects.</summary>
    internal static IntroEggEffectSpriteDocument IntroEggEffectSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = IntroEggEffectSpriteFormat.Version, Frames = Frames(bus, IntroEggEffectSpriteDefinitions.Frames),
    };

    /// <summary>The opening's frames of the discovery's actors.</summary>
    internal static IntroDiscoveryActorSpriteDocument IntroDiscoveryActorSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = IntroDiscoveryActorSpriteFormat.Version, Frames = Frames(bus, IntroDiscoveryActorSpriteDefinitions.Frames),
    };

    /// <summary>The opening's frames of the scientists.</summary>
    internal static IntroScientistSpriteDocument IntroScientistSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = IntroScientistSpriteFormat.Version, Frames = Frames(bus, IntroScientistSpriteDefinitions.Frames),
    };

    /// <summary>The Ceres destruction's frames.</summary>
    internal static CeresDestructionSpriteDocument CeresDestructionSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = CeresDestructionSpriteFormat.Version,
        Frames = Frames(bus, CeresDestructionSpriteFrameDefinitions.Frames.Select(definition =>
            (definition.Name, CinematicSpritemapSources.Of(definition.Pose), definition.StockPartCount))),
    };

    /// <summary>The Ceres approach's frames.</summary>
    internal static CeresFlightSpriteDocument CeresFlightSpriteDocument(ISnesAddressSpace bus) => new()
    {
        Version = CeresFlightSpriteFormat.Version, Frames = Frames(bus, CeresFlightSpriteDefinitions.Frames),
    };

    /// <summary>The opening's BG pages, portrait and narration pages, final line, eyes, the Zebes map and the destruction's maps.</summary>
    private static IntroCinematicLayouts Layouts(ISnesAddressSpace bus)
    {
        byte[] backgroundPages = RomDataReader.Decompress(bus, IntroCinematicSourceDefinitions.BackgroundPageTilemaps,
            maximumOutputBytes: IntroCinematicArtworkFormat.BackgroundPageCount * IntroCinematicArtworkFormat.BackgroundPageByteCount);
        if (backgroundPages.Length != IntroCinematicArtworkFormat.BackgroundPageCount * IntroCinematicArtworkFormat.BackgroundPageByteCount)
            throw new InvalidDataException("Opening cinematic BG tilemap has the wrong number of pages.");
        byte[] zebesMap = RomDataReader.Decompress(bus, CeresCinematicSourceDefinitions.ZebesTilemap,
            maximumOutputBytes: CeresCinematicSourceDefinitions.CompressedTilemapLimit);
        if (zebesMap.Length < ZebesRevealArtworkFormat.MapByteCount)
            throw new InvalidDataException("Zebes reveal tilemap is shorter than its native transfer.");
        return new IntroCinematicLayouts(
            [.. Enumerable.Range(0, IntroCinematicArtworkFormat.BackgroundPageCount).Select(page => Page(backgroundPages.AsSpan(
                page * IntroCinematicArtworkFormat.BackgroundPageByteCount, IntroCinematicArtworkFormat.BackgroundPageByteCount)))],
            Page(RomDataReader.Decompress(bus, IntroCinematicSourceDefinitions.SamusHeadTilemap,
                maximumOutputBytes: IntroCinematicArtworkFormat.BackgroundPageByteCount)),
            Page(RomDataReader.Decompress(bus, IntroCinematicSourceDefinitions.FirstNarrationTilemap,
                maximumOutputBytes: IntroCinematicArtworkFormat.BackgroundPageByteCount)),
            IntroFinalLineTilemap.Compile(FinalLineDocument(bus)),
            IntroEyeTilemapPresentation.Compile(EyeDocument(bus)),
            RoomBackgroundTilemapExtractor.Decode(zebesMap.AsSpan(0, ZebesRevealArtworkFormat.MapByteCount)),
            CeresDestructionMaps.Of(CeresMaps(bus).AsSpan(2 * CeresFlightArtworkFileFormat.MapCellsPerView,
                CeresDestructionMapFormat.MapByteCount).ToArray()));

        static RoomBackgroundTilemapAtlas Page(ReadOnlySpan<byte> native)
        {
            if (native.Length != IntroCinematicArtworkFormat.BackgroundPageByteCount)
                throw new InvalidDataException("Intro tilemaps must contain one $0800-byte page.");
            return RoomBackgroundTilemapExtractor.Decode(native);
        }
    }

    /// <summary>The final narration line's cells.</summary>
    internal static IntroFinalLineTilemapDocument FinalLineDocument(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var cells = new RoomBackgroundTilemapCell[IntroFinalLineTilemapFormat.CellCount];
        for (int index = 0; index < cells.Length; index++)
            cells[index] = RoomBackgroundTilemapCell.Of(
                bus.ReadCartridgeWord(IntroCinematicSourceDefinitions.FinalTextLine + index * sizeof(ushort)));
        return new IntroFinalLineTilemapDocument { Version = IntroFinalLineTilemapFormat.Version, Cells = cells };
    }

    /// <summary>The portrait's four eye drawings, each checked against its native draw shape.</summary>
    internal static IntroEyeTilemapDocument EyeDocument(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        var frames = new IntroEyeTilemapFrame[IntroEyeTilemapFormat.FrameCount];
        for (int place = 0; place < frames.Length; place++)
        {
            IntroEyeFrame frame = IntroEyeTilemapFormat.Eyes[place];
            int pointer = FrontendSourceDefinitions.IntroEyeFrameRecords +
                Ensure.Listed(FrontendSourceDefinitions.IntroEyeFrameRecordOf, frame) * FrontendSourceDefinitions.IntroEyeFrameRecordStride;
            int source = (int)SnesAddress.InBank(IntroCinematicSourceDefinitions.SpritemapBank, pointer);
            if (bus.ReadCartridgeWord(source) != IntroCinematicSourceDefinitions.PortraitTilemapDrawFunction ||
                bus.ReadCartridgeByte(source + 2) != IntroEyeTilemapFormat.Columns ||
                bus.ReadCartridgeByte(source + 3) != IntroEyeTilemapFormat.Rows)
                throw new InvalidDataException($"Opening eye frame {frame} changed its native draw shape.");
            var cells = new RoomBackgroundTilemapCell[IntroEyeTilemapFormat.CellsPerFrame];
            for (int cellIndex = 0; cellIndex < cells.Length; cellIndex++)
                cells[cellIndex] = RoomBackgroundTilemapCell.Of(bus.ReadCartridgeWord(source + 4 + cellIndex * sizeof(ushort)));
            frames[place] = new IntroEyeTilemapFrame { Id = IntroEyeTilemapFormat.FrameId(frame), Cells = cells };
        }
        return new IntroEyeTilemapDocument { Version = IntroEyeTilemapFormat.Version, Frames = frames };
    }

    /// <summary>The opening's three character pages, the Zebes reveal's and the Ceres approach's floor and objects.</summary>
    private static IntroCinematicCharacters Characters(ISnesAddressSpace bus, CeresFlightSourceArtwork flight)
    {
        byte[] ceresMaps = CeresMaps(bus);
        if (ceresMaps.Length < CeresFlightArtworkFileFormat.MapCellCount)
            throw new InvalidDataException("Ceres flight lacks its front and rear Mode-7 map slices.");
        return new IntroCinematicCharacters(
            Sheet(RomDataReader.Decompress(bus, IntroCinematicSourceDefinitions.BackgroundCharacters,
                maximumOutputBytes: IntroCinematicArtworkFormat.BackgroundByteCount), IntroCinematicArtworkFormat.BackgroundByteCount, "background"),
            Sheet(RomDataReader.ReadFixedBank(bus, IntroCinematicSourceDefinitions.IntroObjectCharacters,
                IntroCinematicArtworkFormat.IntroObjectByteCount), IntroCinematicArtworkFormat.IntroObjectByteCount, "intro object"),
            Sheet(RomDataReader.Decompress(bus, IntroCinematicSourceDefinitions.ObjectCharacters,
                maximumOutputBytes: IntroCinematicArtworkFormat.CinematicObjectByteCount), IntroCinematicArtworkFormat.CinematicObjectByteCount,
                "cinematic object"),
            Sheet(RomDataReader.Decompress(bus, CeresCinematicSourceDefinitions.ZebesCharacters,
                maximumOutputBytes: ZebesRevealArtworkFormat.CharacterByteCount), ZebesRevealArtworkFormat.CharacterByteCount, "Zebes reveal"),
            CeresFlightCharacters.Of(
                Exactly(CeresCinematicSourceDefinitions.FlightFloorCharacters, CeresFlightArtworkFileFormat.FloorByteCount, "Mode-7 characters"),
                Exactly(CeresCinematicSourceDefinitions.FlightObjectCharacters, CeresFlightArtworkFileFormat.ObjectByteCount, "OBJ characters"),
                ceresMaps.AsSpan(0, CeresFlightArtworkFileFormat.MapCellCount).ToArray(),
                CeresFlightSpritePresentation.Compile(CeresFlightSpriteDocument(bus)), flight));

        static RoomCharacterAtlas Sheet(byte[] native, int expected, string name)
        {
            if (native.Length != expected)
                throw new InvalidDataException($"Intro {name} page has {native.Length} tile bytes, expected {expected}.");
            _ = RoomCharacterAtlasFormat.ValidateTileCount(native.Length);
            return new RoomCharacterAtlas(native);
        }

        byte[] Exactly(int address, int expected, string name)
        {
            byte[] decompressed = RomDataReader.Decompress(bus, address, maximumOutputBytes: expected);
            if (decompressed.Length != expected)
                throw new InvalidDataException($"Ceres flight {name} has {decompressed.Length} bytes, expected {expected}.");
            return decompressed;
        }
    }

    /// <summary>The Ceres scenes' Mode-7 maps: the approach's front and rear views, then the destruction's three.</summary>
    private static byte[] CeresMaps(ISnesAddressSpace bus)
    {
        byte[] maps = RomDataReader.Decompress(bus, CeresCinematicSourceDefinitions.CeresTilemaps,
            maximumOutputBytes: CeresCinematicSourceDefinitions.CompressedTilemapLimit);
        if (maps.Length < 2 * CeresFlightArtworkFileFormat.MapCellsPerView + CeresDestructionMapFormat.MapByteCount)
            throw new InvalidDataException("Ceres destruction lacks its three native map slices.");
        return maps;
    }

    /// <summary>A signed presentation operand of an actor's initializer.</summary>
    private static int Operand(ISnesAddressSpace bus, int operand) =>
        CoordinateAxis.AsSigned(RomDataReader.ReadWordFixedBank(bus, CeresCinematicSourceDefinitions.PlacementBank | operand));

    /// <summary>A palette's colours, each word checked to have no unrepresentable high bit.</summary>
    private static RgbColor[] Colours(ReadOnlySpan<byte> native, string name)
    {
        var colours = new RgbColor[CgramPalettes.ColorCount];
        for (int index = 0; index < colours.Length; index++)
        {
            int word = BinaryPrimitives.ReadUInt16LittleEndian(native[(index * sizeof(ushort))..]);
            if (!RgbColor.IsColorWord(checked((ushort)word)))
                throw new InvalidDataException($"{name} color {index} has an unrepresentable high bit.");
            colours[index] = PaletteRgb5.From(RgbColor.FromWordIgnoringTopBit(word)).ToRgbColor();
        }
        return colours;
    }

    /// <summary>Each of a sprite family's definitions' frames, each read with the stock part count it names.</summary>
    private static Dictionary<string, SpriteVisualPart[]> Frames(ISnesAddressSpace bus, IEnumerable<CinematicSpriteFrameDefinition> definitions) =>
        Frames(bus, definitions.Select(definition => (definition.Name, CinematicSpritemapSources.Of(definition.Pose), definition.StockPartCount)));

    private static Dictionary<string, SpriteVisualPart[]> Frames(ISnesAddressSpace bus,
        IEnumerable<(string Name, ushort Source, int StockPartCount)> frames)
    {
        var compiled = new Dictionary<string, SpriteVisualPart[]>(StringComparer.Ordinal);
        foreach ((string name, ushort source, int stockPartCount) in frames)
            compiled.Add(name, IntroCinematicSpriteFrameExtractor.Extract(bus, source, stockPartCount, name));
        return compiled;
    }
}

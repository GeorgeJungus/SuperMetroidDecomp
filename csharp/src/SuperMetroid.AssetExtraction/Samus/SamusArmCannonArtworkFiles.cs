using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Rooms;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Decodes the native cannon-cover pose/OAM selectors and twelve character tiles: the installation holds each pose's typed
/// placement, which the game binds, and the decoded tables and the cover characters are the import's alone (#1636, #1638).
/// </summary>
public static partial class SamusArmCannonArtworkFiles
{
    /// <summary>Decodes each pose's selector, the bounded bank-$90 drawing descriptors and the ten direction styles and tile lists.</summary>
    internal static SamusArmCannonSourceArtwork Decode(ISnesAddressSpace bus) =>
        SamusArmCannonSourceArtwork.FromPlacement(SamusArmCannonSourceArtwork.CompilePlacement(Document(bus)));

    /// <summary>Reads each pose's selector, the bounded bank-$90 drawing descriptors and the ten direction styles and tile lists.</summary>
    internal static SamusArmCannonArtworkDocument Document(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        // The pose table is read by the cartridge's pose numbers and installed by pose name (#1595).
        Dictionary<SamusPoseId, int> descriptors = SamusPoseNumbers.RecordedPoses.ToDictionary(pose => pose,
            pose => RomDataReader.ReadWordFixedBank(bus,
                SamusSourceDefinitions.PoseDrawingDataPointers.Value + SamusPoseNumbers.Number(pose) * 2) - SamusSourceDefinitions.ArmCannonDrawingData);
        int[] drawingData = Enumerable.Range(0, SamusArmCannonArtworkFormat.DrawingDataByteCount)
            .Select(index => (int)bus.ReadCartridgeByte(SamusSourceDefinitions.MovementBank.Value |
                (SamusSourceDefinitions.ArmCannonDrawingData + index))).ToArray();
        Dictionary<SamusProjectileDirection, SpriteVisualPiece> appearances = SamusProjectileDirectionCodec.InAimOrder.ToDictionary(
            direction => direction,
            direction => SpriteVisualPiece.FromSpritePart(new SnesObjAttributeWord(RomDataReader.ReadWordFixedBank(
                bus, SamusSourceDefinitions.ArmCannonSpriteAttributes.Value + direction.ToAimIndex() * 2)).ToSinglePart(),
                SpriteArtwork.CharactersPerRow));
        Dictionary<SamusProjectileDirection, SamusArmCannonCoverOrientation> orientations = SamusProjectileDirectionCodec.InAimOrder
            .ToDictionary(direction => direction, direction => CoverOrientation(bus, direction));
        return new SamusArmCannonArtworkDocument
        {
            Version = SamusArmCannonArtworkFormat.Version,
            PoseDescriptors = descriptors,
            DrawingData = drawingData,
            CoverAppearances = appearances,
            CoverOrientations = orientations,
        };
    }

    /// <summary>The cover characters of <paramref name="cannon"/>, read from the cartridge in the order it keeps the cover pictures (#1636).</summary>
    internal static SamusArmCannonCoverCharacters DecodeCoverCharacters(SamusArmCannonSourceArtwork cannon, ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        byte[] planar = [.. ArmCannonTileSources.InSourceOrder.SelectMany(tile => Enumerable.Range(0, SamusArmCannonArtworkFormat.CoverTileByteCount)
            .Select(offset => bus.ReadCartridgeByte(SamusSourceDefinitions.CharacterDataBank.Value | (ArmCannonTileSources.Source(tile) + offset))))];
        return new SamusArmCannonCoverCharacters(cannon, new SuperMetroid.AssetExtraction.Rooms.Artwork.RoomCharacterAtlas(planar));
    }

    /// <summary>
    /// The orientation whose opening <paramref name="direction"/>'s cartridge tile list uploads (#2556): its closed frame
    /// uploads nothing and each opening frame the orientation's picture for that frame.
    /// </summary>
    /// <exception cref="InvalidDataException">The list uploads a closed-cover picture, names a source that is no cover picture, or does not open one orientation's pictures in order.</exception>
    private static SamusArmCannonCoverOrientation CoverOrientation(ISnesAddressSpace bus, SamusProjectileDirection direction)
    {
        int list = RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.TileListPointers.Value + direction.ToAimIndex() * 2);
        int Source(int frame) => RomDataReader.ReadWordFixedBank(bus,
            SamusSourceDefinitions.MovementBank.Value | (list + frame * 2));
        if (Source(SamusArmCannonCoverFrameCodec.ClosedFrame) != 0)
            throw new InvalidDataException($"Arm-cannon direction {direction} uploads a closed-cover tile.");
        // The first opening frame names the orientation, and every later frame must open the same one.
        SamusArmCannonCoverOrientation[] opened = [.. SamusArmCannonCoverFrameCodec.InOpeningOrder.Select(frame =>
        {
            int source = Source(SamusArmCannonCoverFrameCodec.CartridgeFrame(frame));
            if (!ArmCannonTileSources.TryDecode(source, out SamusArmCannonCoverTile tile))
                throw new InvalidDataException($"Arm-cannon direction {direction} names cover source ${source:X4}, which is no installed tile.");
            return tile.Frame == frame ? tile.Orientation
                : throw new InvalidDataException($"Arm-cannon direction {direction} does not open one orientation's cover pictures in order.");
        })];
        if (opened.Length == 0)
            throw new InvalidDataException($"Arm-cannon direction {direction} opens no cover picture.");
        if (opened.Any(orientation => orientation != opened[0]))
            throw new InvalidDataException($"Arm-cannon direction {direction} does not open one orientation's cover pictures in order.");
        return opened[0];
    }

    /// <summary>
    /// Installs what the game binds of the arm cannon (#1638): each pose's typed placement, decoded by the import from the
    /// extracted descriptors for the animation frames the pose shows. The descriptors, appearances and tile selections stay
    /// with the import.
    /// </summary>
    /// <param name="directory">Artwork directory receiving <c>samus-arm-cannon.json</c>, which is overwritten.</param>
    /// <param name="layout">The placements to install.</param>
    /// <exception cref="IOException">Filesystem output fails.</exception>
    internal static void Install(string directory, SamusArmCannonLayout layout)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        Ensure.NotNull(layout);
        File.WriteAllBytes(Path.Combine(directory, SamusArmCannonArtworkFormat.JsonFileName), layout.Write());
    }

    /// <summary>
    /// Loads what the game binds of the installed arm cannon, as the player may have edited it: each pose's drawing order,
    /// directions and displacements (#1638). No descriptor, appearance, character page or manifest (#1693) is read.
    /// </summary>
    /// <param name="directory">Artwork directory containing the required layout JSON.</param>
    /// <exception cref="InvalidDataException">Strict JSON or the tables are invalid; admission errors identify the offending filename.</exception>
    /// <exception cref="IOException">A required installed file cannot be read.</exception>
    public static SamusArmCannonLayout Load(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        return SamusArtworkFile.Read(Path.Combine(directory, SamusArmCannonArtworkFormat.JsonFileName)).Compile(SamusArmCannonLayout.Read);
    }
}

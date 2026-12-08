using SuperMetroid.Core;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Bosses.Draygon.Artwork;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Bosses.Phantoon.Artwork;
using SuperMetroid.Core.Areas.Tourian.Artwork;
using SuperMetroid.AssetExtraction.Installation;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>Every room PLM visual catalog whose contents form the PLM presentation identity (#633).</summary>
public sealed partial record RoomObjectVisualCatalogSet
{
    /// <summary>Shot block.</summary>
    public required InstalledRoomObjectPictures ShotBlock { get; init; }

    /// <summary>Grapple block.</summary>
    public required InstalledRoomObjectPictures GrappleBlock { get; init; }

    /// <summary>Station.</summary>
    public required InstalledRoomObjectPictures Station { get; init; }

    /// <summary>Blue door.</summary>
    public required InstalledRoomObjectPictures BlueDoor { get; init; }

    /// <summary>Colored door.</summary>
    public required InstalledRoomObjectPictures ColoredDoor { get; init; }

    /// <summary>Grey door.</summary>
    public required InstalledRoomObjectPictures GreyDoor { get; init; }

    /// <summary>Eye door.</summary>
    public required InstalledRoomObjectPictures EyeDoor { get; init; }

    /// <summary>Mother brain glass.</summary>
    public required InstalledMotherBrainGlassFrames MotherBrainGlass { get; init; }

    /// <summary>Noob tube.</summary>
    public required InstalledRoomObjectPictures NoobTube { get; init; }

    /// <summary>Downward gate.</summary>
    public required InstalledRoomObjectPictures DownwardGate { get; init; }

    /// <summary>Elevator platform.</summary>
    public required InstalledRoomObjectPictures ElevatorPlatform { get; init; }

    /// <summary>Escape gate.</summary>
    public required InstalledRoomObjectPictures EscapeGate { get; init; }

    /// <summary>Bomb torizo hand.</summary>
    public required InstalledRoomObjectPictures BombTorizoHand { get; init; }

    /// <summary>Draygon cannon.</summary>
    public required InstalledDraygonCannonFrames DraygonCannon { get; init; }

    /// <summary>Phantoon door.</summary>
    public required InstalledPhantoonDoorFrames PhantoonDoor { get; init; }

    /// <summary>Chozo statue.</summary>
    public required InstalledRoomObjectPictures ChozoStatue { get; init; }

    /// <summary>Linked restore.</summary>
    public required InstalledRoomObjectPictures LinkedRestore { get; init; }

    /// <summary>Tourian access.</summary>
    public required RoomObjectTourianAccessVisuals TourianAccess { get; init; }

    /// <summary>Speed booster.</summary>
    public required InstalledRoomObjectPictures SpeedBooster { get; init; }

    /// <summary>Maridia elevatube.</summary>
    public required InstalledRoomObjectPictures MaridiaElevatube { get; init; }

    /// <summary>Spore spawn ceiling.</summary>
    public required InstalledRoomObjectPictures SporeSpawnCeiling { get; init; }

    /// <summary>Samus eater.</summary>
    public required InstalledRoomObjectPictures SamusEater { get; init; }

    /// <summary>Botwoon wall.</summary>
    public required InstalledRoomObjectPictures BotwoonWall { get; init; }

    /// <summary>Kraid.</summary>
    public required InstalledRoomObjectPictures Kraid { get; init; }

    /// <summary>Crocomire.</summary>
    public required InstalledRoomObjectPictures Crocomire { get; init; }

    /// <summary>Mother brain fake death.</summary>
    public required InstalledMotherBrainFakeDeathFrames MotherBrainFakeDeath { get; init; }

    /// <summary>Collectible.</summary>
    public required InstalledRoomObjectPictures Collectible { get; init; }

    /// <summary>Bombed reveals, escape passage, escape shaft wall and rescue wall.</summary>
    public required InstalledRoomObjectPictures RevealAndWall { get; init; }

    /// <summary>The blocks room-object setups and block reactions write of their own accord.</summary>
    public required InstalledRoomObjectSetupBlocks SetupBlocks { get; init; }

    /// <summary>
    /// Every catalog, decoded from the cartridge as the installation holds it, from which the import learns the blocks the
    /// room objects write (#1636).
    /// </summary>
    /// <exception cref="InvalidDataException">A draw list or a setup's level word differs from what the game draws.</exception>
    internal static RoomObjectVisualCatalogSet Decode(SuperMetroid.AssetExtraction.Cartridge.ISnesAddressSpace bus, RoomObjectFrameDocuments frames)
    {
        Ensure.NotNull(bus);
        Ensure.NotNull(frames);
        return new RoomObjectVisualCatalogSet
        {
            ShotBlock = RoomObjectShotBlockVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectShotBlockVisualDirectoryName)),
            GrappleBlock = RoomObjectGrappleBlockVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectGrappleBlockVisualDirectoryName)),
            Station = RoomObjectStationVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectStationVisualDirectoryName)),
            BlueDoor = RoomObjectBlueDoorVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectBlueDoorVisualDirectoryName)),
            ColoredDoor = RoomObjectColoredDoorVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectColoredDoorVisualDirectoryName)),
            GreyDoor = RoomObjectGreyDoorVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectGreyDoorVisualDirectoryName)),
            EyeDoor = RoomObjectEyeDoorVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectEyeDoorVisualDirectoryName)),
            MotherBrainGlass = RoomObjectMotherBrainGlassVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectMotherBrainGlassVisualDirectoryName)),
            NoobTube = RoomObjectNoobTubeVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectNoobTubeVisualDirectoryName)),
            DownwardGate = RoomObjectDownwardGateVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectDownwardGateVisualDirectoryName)),
            ElevatorPlatform = RoomObjectElevatorPlatformVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectElevatorPlatformVisualDirectoryName)),
            EscapeGate = RoomObjectEscapeGateVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectEscapeGateVisualDirectoryName)),
            BombTorizoHand = RoomObjectBombTorizoHandVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectBombTorizoHandVisualDirectoryName)),
            DraygonCannon = RoomObjectDraygonCannonVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectDraygonCannonVisualDirectoryName)),
            PhantoonDoor = RoomObjectPhantoonDoorVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectPhantoonDoorVisualDirectoryName)),
            ChozoStatue = RoomObjectChozoStatueVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectChozoStatueVisualDirectoryName)),
            LinkedRestore = RoomObjectLinkedRestoreVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectLinkedRestoreVisualDirectoryName)),
            TourianAccess = RoomObjectTourianAccessVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectTourianAccessVisualDirectoryName)),
            SpeedBooster = RoomObjectSpeedBoosterVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectSpeedBoosterVisualDirectoryName)),
            MaridiaElevatube = RoomObjectMaridiaElevatubeVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectMaridiaElevatubeVisualDirectoryName)),
            SporeSpawnCeiling = RoomObjectSporeSpawnCeilingVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectSporeSpawnCeilingVisualDirectoryName)),
            SamusEater = RoomObjectSamusEaterVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectSamusEaterVisualDirectoryName)),
            BotwoonWall = RoomObjectBotwoonWallVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectBotwoonWallVisualDirectoryName)),
            Kraid = RoomObjectKraidVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectKraidVisualDirectoryName)),
            Crocomire = RoomObjectCrocomireVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectCrocomireVisualDirectoryName)),
            MotherBrainFakeDeath = RoomObjectMotherBrainFakeDeathVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectMotherBrainFakeDeathVisualDirectoryName)),
            Collectible = RoomObjectCollectibleVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectCollectibleVisualDirectoryName)),
            RevealAndWall = RoomObjectRevealAndWallVisualFiles.Compile(frames.Of(GameInstallationLayout.RoomObjectRevealAndWallVisualDirectoryName)),
            SetupBlocks = RoomObjectSetupBlockFiles.Decode(bus),
        };
    }
}

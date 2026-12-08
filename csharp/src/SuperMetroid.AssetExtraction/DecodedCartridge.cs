using SuperMetroid.AssetExtraction.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// What the cartridge holds, decoded: each part when first asked for, once, on whichever thread asks first, and kept. The
/// classic game's installation and the Rebirth game's assets are each made from these parts, and what composes their
/// sheets reads the parts themselves: nothing decoded is written out to be read back.
/// </summary>
internal sealed partial class DecodedCartridge
{
    /// <summary>The starting gameplay colours and the common sprite colours.</summary>
    private readonly Lazy<GameplayBasePalette> _gameplayBasePalettes;

    /// <summary>The enemies', bosses' and areas' artwork.</summary>
    private readonly Lazy<Enemies.ImportEnemyArtwork> _enemyArtwork;

    /// <summary>The standard OBJ page.</summary>
    private readonly Lazy<Rooms.Artwork.RoomCharacterAtlas> _standardObjects;

    /// <summary>The rooms' characters.</summary>
    private readonly Lazy<Rooms.RoomCharacterAtlases> _roomCharacters;

    /// <summary>The rooms' block compositions.</summary>
    private readonly Lazy<Rooms.RoomMetatileCatalog> _roomBlocks;

    /// <summary>The rooms' base palettes.</summary>
    private readonly Lazy<Rooms.RoomStaticPalettes> _roomPalettes;

    /// <summary>The rooms' background tilemaps.</summary>
    private readonly Lazy<Rooms.RoomBackgroundTilemaps> _roomBackgrounds;

    /// <summary>The scrolling-sky pages.</summary>
    private readonly Lazy<Rooms.RoomSkyTilemaps> _roomSkies;

    private readonly Lazy<Frontend.Intro.Artwork.ImportIntroCinematicArtwork> _intro;

    private readonly Lazy<Frontend.Ending.Artwork.ImportEndingObjectArtwork> _endingObjects;

    private readonly Lazy<Frontend.Ending.EndingFloorCharacters> _endingFloors;

    private readonly Lazy<Frontend.Map.MapPresentationDocuments> _mapDocuments;

    private readonly Lazy<Frontend.Map.ImportAreaMapPresentation> _maps;

    /// <summary>Decodes the parts of <paramref name="cartridge"/>, each as it is first asked for.</summary>
    internal DecodedCartridge(CartridgeImportAddressSpace cartridge)
    {
        Cartridge = Ensure.NotNull(cartridge);
        _gameplayBasePalettes = new(() => GameplayBasePaletteDecoder.Decode(Cartridge));
        _enemyArtwork = new(() => Enemies.EnemyTileArtworkDecoder.Decode(Cartridge));
        _standardObjects = new(() => StandardObjectArtworkDecoder.Decode(Cartridge));
        _roomCharacters = new(() => Rooms.RoomArtworkDecoder.Characters(Cartridge));
        _roomBlocks = new(() => Rooms.RoomArtworkDecoder.Blocks(Cartridge));
        _roomPalettes = new(() => Rooms.RoomArtworkDecoder.Palettes(Cartridge));
        _roomBackgrounds = new(() => Rooms.RoomArtworkDecoder.Backgrounds(Cartridge));
        _roomSkies = new(() => Rooms.RoomArtworkDecoder.Skies(Cartridge));
        _intro = new(() => Frontend.Intro.IntroArtworkDecoder.Decode(Cartridge));
        _endingObjects = new(() => Frontend.Ending.EndingArtworkDecoder.Objects(Cartridge));
        _endingFloors = new(() => Frontend.Ending.EndingArtworkDecoder.Floors(Cartridge));
        _mapDocuments = new(() => Frontend.Map.MapPresentationDocuments.Decode(Cartridge));
        _maps = new(() => Frontend.Map.MapPresentationDecoder.Decode(MapDocuments, Cartridge));
    }

    /// <summary>The cartridge the parts are decoded from; it is read, never written.</summary>
    internal CartridgeImportAddressSpace Cartridge { get; }

    /// <summary>The starting gameplay colours and the common sprite colours, which pre-colour the sheets that show them.</summary>
    internal GameplayBasePalette GameplayBasePalettes => _gameplayBasePalettes.Value;

    /// <summary>The enemies', bosses' and areas' artwork, which composes their sheets.</summary>
    internal Enemies.ImportEnemyArtwork EnemyArtwork => _enemyArtwork.Value;

    /// <summary>The standard OBJ page, which the enemies' and Samus's sheets draw shared objects from.</summary>
    internal Rooms.Artwork.RoomCharacterAtlas StandardObjects => _standardObjects.Value;

    /// <summary>The rooms' characters, which the block sheets and backgrounds are composed from.</summary>
    internal Rooms.RoomCharacterAtlases RoomCharacters => _roomCharacters.Value;

    /// <summary>The rooms' block compositions, which the block sheets are composed from.</summary>
    internal Rooms.RoomMetatileCatalog RoomBlocks => _roomBlocks.Value;

    /// <summary>The rooms' base palettes, which colour the block sheets.</summary>
    internal Rooms.RoomStaticPalettes RoomPalettes => _roomPalettes.Value;

    /// <summary>The rooms' background tilemaps, which the backgrounds' pictures are composed from.</summary>
    internal Rooms.RoomBackgroundTilemaps RoomBackgrounds => _roomBackgrounds.Value;

    /// <summary>The scrolling-sky pages, which the sky's pictures are composed from.</summary>
    internal Rooms.RoomSkyTilemaps RoomSkies => _roomSkies.Value;

    internal Frontend.Intro.Artwork.ImportIntroCinematicArtwork Intro => _intro.Value;

    internal Frontend.Ending.Artwork.ImportEndingObjectArtwork EndingObjects => _endingObjects.Value;

    internal Frontend.Ending.EndingFloorCharacters EndingFloors => _endingFloors.Value;

    /// <summary>The map and menu presentation's documents, which the installation's are written from.</summary>
    internal Frontend.Map.MapPresentationDocuments MapDocuments => _mapDocuments.Value;

    /// <summary>The map and menu presentation, which the screens', menus' and HUD's sheets are composed from.</summary>
    internal Frontend.Map.ImportAreaMapPresentation Maps => _maps.Value;
}

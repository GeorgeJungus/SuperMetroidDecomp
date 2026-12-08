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

    private readonly Lazy<Samus.ImportProjectileArtwork> _projectiles;

    private readonly Lazy<Samus.SamusBodyDecode> _samusBody;

    private readonly Lazy<SuperMetroid.Core.Rooms.RoomLevelArtworks> _roomLayouts;

    private readonly Lazy<SuperMetroid.Core.Rooms.LevelData.InstalledRoomLevelStreams> _roomTerrain;

    private readonly Lazy<Rooms.RoomObjectFrameDocuments> _roomObjectFrames;

    private readonly Lazy<Rooms.RoomObjectVisualCatalogSet> _roomObjectPictures;

    private readonly Lazy<Samus.XrayRevealVisualFiles.XrayRevealVisualDocument> _xrayRevealDocument;

    private readonly Lazy<SuperMetroid.Core.Samus.Abilities.Artwork.InstalledXrayReveals> _xrayReveals;

    private readonly Lazy<Rooms.RoomBlockInventory> _roomBlockInventory;

    private readonly Lazy<Artwork.NamedInstalledSheet[]> _spriteSheets;

    private readonly Lazy<Installation.RoomBlockSheetFiles.ComposedFamily> _roomBlockSheets;

    private readonly Lazy<Installation.BossBodySheetFiles.ComposedFamily> _bossBodySheets;

    private readonly Lazy<Enemies.EnemySheetComposition> _enemySheets;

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
        _projectiles = new(() => Samus.ProjectilePresentationFiles.Decode(Cartridge));
        _samusBody = new(() => Samus.SamusBodyArtworkFiles.Decode(Cartridge));
        _roomLayouts = new(() => Rooms.RoomVisualLayoutFiles.Decode(Cartridge));
        _roomTerrain = new(() => Rooms.RoomLevelStreamFiles.Decode(Cartridge));
        _roomObjectFrames = new(() => Rooms.RoomObjectFrameDocuments.Decode(Cartridge));
        _roomObjectPictures = new(() => Rooms.RoomObjectVisualCatalogSet.Decode(Cartridge, RoomObjectFrames));
        _xrayRevealDocument = new(() => Samus.XrayRevealVisualFiles.Document(Cartridge));
        _xrayReveals = new(() => Samus.XrayRevealVisualFiles.Decode(XrayRevealDocument));
        _roomBlockInventory = new(() => Rooms.RoomBlockInventory.Decode(this));
        _spriteSheets = new(() => Installation.SpriteSheetFiles.Compose(this));
        _roomBlockSheets = new(() => Installation.RoomBlockSheetFiles.Compose(this));
        _bossBodySheets = new(() => Installation.BossBodySheetFiles.Compose(this));
        _enemySheets = new(() => Installation.EnemySheetFiles.Compose(this));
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

    /// <summary>
    /// The projectile presentation, with the beam, trail and grapple characters, the beam colours and the compositions,
    /// which the projectile, grapple, Samus and frozen-enemy sheets are composed and pre-coloured from.
    /// </summary>
    internal Samus.ImportProjectileArtwork Projectiles => _projectiles.Value;

    /// <summary>
    /// Samus's body with everything linked to it, which her sheets are composed and pre-coloured from and of which the game
    /// binds her frames, placements, death steps and arm cannon.
    /// </summary>
    internal Samus.SamusBodyDecode SamusBody => _samusBody.Value;

    /// <summary>What each retail level's blocks initially show, which the block inventory reads.</summary>
    internal SuperMetroid.Core.Rooms.RoomLevelArtworks RoomLayouts => _roomLayouts.Value;

    /// <summary>Each retail level's typed terrain and where its rooms' door blocks lead.</summary>
    internal SuperMetroid.Core.Rooms.LevelData.InstalledRoomLevelStreams RoomTerrain => _roomTerrain.Value;

    /// <summary>The documents of the room objects' pictured frames, each under the directory the installation keeps it in.</summary>
    internal Rooms.RoomObjectFrameDocuments RoomObjectFrames => _roomObjectFrames.Value;

    /// <summary>The room objects' pictured frames, from which the import learns the blocks they write (#1636).</summary>
    internal Rooms.RoomObjectVisualCatalogSet RoomObjectPictures => _roomObjectPictures.Value;

    /// <summary>The document of what the X-ray scope reveals and the special rooms' overlays.</summary>
    internal Samus.XrayRevealVisualFiles.XrayRevealVisualDocument XrayRevealDocument => _xrayRevealDocument.Value;

    /// <summary>The X-ray presentation: what it reveals and the special rooms' overlays.</summary>
    internal SuperMetroid.Core.Samus.Abilities.Artwork.InstalledXrayReveals XrayReveals => _xrayReveals.Value;

    /// <summary>Every block each tileset's rooms show, which the block sheets are composed for.</summary>
    internal Rooms.RoomBlockInventory RoomBlockInventory => _roomBlockInventory.Value;

    /// <summary>The sprite sheets, as the installation holds them.</summary>
    internal Artwork.NamedInstalledSheet[] SpriteSheets => _spriteSheets.Value;

    /// <summary>The room block sheets and background images, with what each pictures.</summary>
    internal Installation.RoomBlockSheetFiles.ComposedFamily RoomBlockSheets => _roomBlockSheets.Value;

    /// <summary>The bosses' body sheets, with the manifest of their frames.</summary>
    internal Installation.BossBodySheetFiles.ComposedFamily BossBodySheets => _bossBodySheets.Value;

    /// <summary>The enemy sheets, with the manifest of which rooms draw which.</summary>
    internal Enemies.EnemySheetComposition EnemySheets => _enemySheets.Value;
}

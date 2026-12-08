using System.Text.Json.Serialization;

namespace SuperMetroid.AssetExtraction;

/// <summary>
/// The installed documents' serialization contract, generated at build time for every document the installed documents'
/// option sets read or write (#2554): each document's members, how it is built and its collections' element types, with
/// no reflection at run time. The option sets resolve their documents here, through <see cref="InstalledDocumentElements"/>.
/// </summary>
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Areas.Escape.EscapeTimerPresentationDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Areas.Escape.EscapeTypewriterDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Artwork.BackgroundTile))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Artwork.SpriteVisualPart[]))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Audio.AudioClipManifest))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Bosses.BossAndIntroOverreadDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Bosses.MotherBrain.MotherBrainBeamColourDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Bosses.Ridley.CeresRidleyGetawayBoostDelayDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Enemies.EnemyOverreadDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork.CeresDestructionActorLayoutDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork.CeresFlightActorLayoutDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork.CeresRevealActorLayoutDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Ending.Artwork.EndingTypewriterDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Ending.EndingBackdropDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork.FileSelectLayoutDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork.GameOverPlacementDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Intro.Artwork.IntroNarrationDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Intro.IntroBackdropDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.MapArrowDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.MapLandmarkDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.MapSaveMarkerDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.MapStationLayoutDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Map.Artwork.WorldMapLabelDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Map.MapHighlightTimingDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Map.MapPresentationDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Map.SceneColourDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Options.Artwork.GameOptionsPlacementDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Pause.Artwork.PauseReserveTankLayoutDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Pause.Artwork.PauseSelectorLayoutDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Frontend.Title.Artwork.TitleGradientDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Hud.GameplayHudLayoutDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Installation.BossBodyDissolveMapFile.Document))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Installation.BossBodySheetFiles.Manifest))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Installation.RoomBlockSheetFiles.BackgroundManifest))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Installation.RoomBlockSheetFiles.FloorManifest))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Installation.RoomBlockSheetFiles.WrittenManifest))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Rooms.RoomBlockAppearanceFiles.BlockAppearancesDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Rooms.RoomDoorBlockFiles.RoomDoorBlocksDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Rooms.StraddledTerrainDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Samus.PowerBombGlowColorDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Samus.SamusDeathPaletteArtworkFiles.ArtworkDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Samus.SamusDeathPaletteArtworkFiles.StepDocument))]
[JsonSerializable(typeof(global::SuperMetroid.AssetExtraction.Samus.SamusOverreadDocument))]
[JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, int[]>))]
internal sealed partial class InstalledDocumentJsonContext : JsonSerializerContext;

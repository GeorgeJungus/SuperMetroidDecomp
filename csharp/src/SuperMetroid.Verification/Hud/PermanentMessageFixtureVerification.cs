using SuperMetroid.Tooling;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms;
using SuperMetroid.AssetExtraction;

namespace SuperMetroid.Verification.Hud;

/// <summary>Builds message artwork with altered title, panel, and notice documents.</summary>
internal static class PermanentMessageFixtureVerification
{
    /// <summary>
    /// Decodes the cartridge's message documents, import data (#1638), changes their border and sample content, and compiles
    /// all three presentations.
    /// </summary>
    internal static GameplayMessageArtwork CreatePermanentMessageFixture()
    {
        var bus = SuperMetroid.TestSupport.RepositoryInstallation.Verification.CartridgeImportContent.Decoded.Cartridge;
        // Documents store tiles; each cell here is the tile the cartridge word it names places.
        static BackgroundTile Cell(int word) => BackgroundTileWordBytes.Tile(word);
        static BackgroundTile[] Border() => Enumerable.Repeat(Cell(0x3801), 32).ToArray();

        var titles = SuperMetroid.AssetExtraction.Hud.GameplayMessageTitleExtractor.Document(bus);
        string energyId = GameplayMessageId.EnergyTank.ToString();
        titles = titles with
        {
            Border = Border(),
            Titles = new(titles.Titles) { [energyId] = titles.Titles[energyId] with { Text = "TEST", Palette = 6 } },
        };

        var panels = SuperMetroid.AssetExtraction.Hud.GameplayMessagePanelExtractor.Document(bus);
        BackgroundTile[] template = Enumerable.Range(0, 128).Select(cell =>
        {
            bool transparent = cell is < 32 and (< GameplayMessagePanelDefinitions.OuterLeftColumns or
                >= (32 - GameplayMessagePanelDefinitions.OuterRightColumns));
            return Cell(transparent ? GameplayMessageTitleDefinitions.TransparentTile.PackedWord : 0x3801);
        }).ToArray();
        string missileId = GameplayMessageId.MissileTank.ToString();
        panels = panels with
        {
            Border = Border(),
            Panels = new(panels.Panels) { [missileId] = panels.Panels[missileId] with { Template = template } },
        };

        var notices = SuperMetroid.AssetExtraction.Hud.GameplayMessageNoticeExtractor.Document(bus);
        BackgroundTile[] noticeTemplate = Enumerable.Range(0, 96).Select(cell => Cell(0x3820 + cell / 32)).ToArray();
        string mapId = GameplayMessageId.MapDataAccessCompleted.ToString();
        notices = notices with
        {
            Border = Border(),
            Notices = new(notices.Notices) { [mapId] = notices.Notices[mapId] with { Template = noticeTemplate } },
        };

        return new GameplayMessageArtwork(GameplayMessageTitlePresentation.Compile(titles),
            GameplayMessagePanelPresentation.Compile(panels),
            GameplayMessageNoticePresentation.Compile(notices));
    }
}

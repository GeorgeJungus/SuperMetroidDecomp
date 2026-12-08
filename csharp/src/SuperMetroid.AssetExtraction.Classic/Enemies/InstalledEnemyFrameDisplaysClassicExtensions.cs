using SuperMetroid.AssetExtraction.World.Artwork;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Enemies.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Drawing;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The members of <see cref="InstalledEnemyFrameDisplays"/> only the classic game's installation uses.</summary>
internal static partial class InstalledEnemyFrameDisplaysClassicExtensions
{
    extension(InstalledEnemyFrameDisplays installedEnemyFrameDisplays)
    {
        /// <summary>
        /// The names of the frames <paramref name="enemy"/>'s sheets hold, in composition order: each frame it shows that is
        /// displayed through an ordinary frame, or through an extended frame with a sprite piece.
        /// </summary>
        internal IEnumerable<string> FrameNames(EnemyDefinitionId enemy) =>
            EnemyDefinitionFrameDefinitions.Frames.TryGetValue(enemy, out IReadOnlyList<EnemyFrameId>? shown)
                ? shown.Where(installedEnemyFrameDisplays.Composed).Select(EnemySheetDefinitions.FrameName) : [];

        /// <summary>
        /// Whether the frame an enemy shows is composed on its sheet: its ordinary binding selects an ordinary frame, or the
        /// extended frame displayed for it, the one its binding selects or else itself, has a sprite piece. The empty frame
        /// draws nothing to compose.
        /// </summary>
        internal bool Composed(EnemyFrameId frame)
        {
            if (installedEnemyFrameDisplays.ordinary.TryGetValue(frame, out EnemyFrameId selected) && InstalledEnemyFrameDisplays.OrdinaryFrames.Value.Contains(selected))
                return true;
            EnemyFrameId? displayed = installedEnemyFrameDisplays.extended.TryGetValue(frame, out selected) && InstalledEnemyFrameDisplays.ExtendedFrames.Value.ContainsKey(selected) ? selected
                : !CommonEnemyEmptyFrames.IsEmpty(frame) && InstalledEnemyFrameDisplays.ExtendedFrames.Value.ContainsKey(frame) ? frame : null;
            return displayed is { } stored && !EnemyExtendedFrameBounds.IsBg2Only(InstalledEnemyFrameDisplays.ExtendedFrames.Value[stored]);
        }
    }
}

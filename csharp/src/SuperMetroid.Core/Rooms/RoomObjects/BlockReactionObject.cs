using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.RoomObjects;

/// <summary>
/// A block reacting to Samus or her weapons (#1554): a crumble, a shot, Super Missile, Power Bomb, bomb or Grapple block
/// breaking up and perhaps growing back, a Speed Booster block crumbling, or a bombed block's reveal. It waits its
/// reaction's first delay, then shows each image in turn for that image's updates, requesting the image's sound as it
/// shows and restoring the terrain its setup saved where an image asks for it, and leaves the room on the update after its
/// last image. Each image it shows tells the room's block reactions whether its block now stands broken open. The
/// reaction plays on the shared animation player (#2480).
/// </summary>
internal partial class BlockReactionObject : RoomObjectBehaviour
{
    /// <summary>
    /// A reaction of <paramref name="change"/>'s timing whose setup saved <paramref name="savedTerrain"/>, which its images
    /// restore where they ask for it (#2484). A reaction whose setup saves none is a <c>LastingBlockReactionObject</c>.
    /// </summary>
    internal BlockReactionObject(BlockReactionChange change, RoomTerrainBlock savedTerrain)
    {
        Change = Ensure.NotNull(change);
        SavedTerrain = savedTerrain;
        _images = Playing(change);
    }

    /// <summary>The reaction's authored timing.</summary>
    internal BlockReactionChange Change { get; }

    /// <summary>
    /// The terrain the reaction's setup saved at its block, which it restores as the block grows back. Grapple setup saves
    /// the earlier block; collision-bomb setup saves the bomb block's parent instead.
    /// </summary>
    internal RoomTerrainBlock SavedTerrain { get; }

    /// <summary>
    /// The reaction's images playing, each for its own updates: its first shows on the update its first delay runs out
    /// on, and it ends on the update after its last image's updates run out.
    /// </summary>
    private readonly AnimationPlayer<RoomObjectFrameRun, BlockReactionFrame, NoAnimationCue> _images;

    /// <summary><paramref name="change"/>'s images, played from its first delay.</summary>
    private static AnimationPlayer<RoomObjectFrameRun, BlockReactionFrame, NoAnimationCue> Playing(BlockReactionChange change)
    {
        AnimationSegments<RoomObjectFrameRun, BlockReactionFrame, NoAnimationCue> images =
            RoomObjectFrameRuns.Of(Ensure.NotNull(change).Frames, image => image.Updates);
        return AnimationPlayer<RoomObjectFrameRun, BlockReactionFrame, NoAnimationCue>.StartingAfter(
            images, RoomObjectFrameRuns.Once(images), change.FirstFrameDelay);
    }
}

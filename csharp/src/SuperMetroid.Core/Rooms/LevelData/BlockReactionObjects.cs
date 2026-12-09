using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>Block reactions spawned by Samus and her weapons: grapple, bomb, crumble, Speed Booster, shot and bombed special blocks.</summary>
internal sealed partial class BlockReactionObjects
{
    /// <summary>The room's places, where a reaction's room object takes the first free one in update order.</summary>
    private readonly RoomObjectPlaceList _places;
    /// <summary>
    /// The blocks broken open: each is the block a breakup started at, whose breakup has shown its last stage and has not
    /// grown back since.
    /// </summary>
    private readonly HashSet<Position16<RoomBlocks>> _brokenOpenBlocks = [];

    /// <summary>What the parent blocks the setups write show: their installed pictures (#1580).</summary>
    private readonly IRoomObjectDrawing _drawing;

    /// <summary>Starts a timed collision bomb block and substitutes its parent appearance before the first room-object pass.</summary>
    /// <param name="level">The room's level data.</param>
    /// <param name="position">The bomb block Samus's contact breaks.</param>
    /// <param name="change">The collision bomb block its break sets off (<see cref="BlockReactionChanges.TryCollisionBomb"/>).</param>
    /// <returns>Whether the reaction took a place; a full room loses it.</returns>
    internal bool TrySpawnCollisionBombBlock(
        RoomLevelData level,
        Position16<RoomBlocks> position,
        BlockReactionChange change)
    {
        Ensure.NotNull(level);
        Ensure.NotNull(change);

        // The reaction takes the first free place in update order, as every room object spawned in play does, and a full
        // room loses the spawn. One movement can set off several neighbouring blocks, each timed on its own.
        if (_places.Spawn() is not { } place)
            return false;

        RoomCollisionBlock block = level.GetCollisionBlock(position);
        place.Block = position;

        // This is not the block's earlier appearance: the setup shows the bomb-block parent in place of the block and
        // its mirroring, and multi-block restorations then add extension blocks around this parent.
        RoomBlockAppearance parent = _drawing.SetupBlock(RoomObjectSetupBlock.BombBlockParent);
        place.Become(new BlockReactionObject(change, new RoomTerrainBlock(parent, block.CollisionType)));
        level.SetTerrain(position, new RoomTerrainBlock(parent, RoomCollisionType.Air));
        return true;
    }

    /// <summary>
    /// Spawns the room object that breaks up <paramref name="crumble"/> when Samus's downward collision reaches the special
    /// block that selects it.
    /// </summary>
    /// <remarks>
    /// Only downward collision activates it: the setup keeps the block's collision kind and mirroring with the crumble
    /// parent's block as the restore block, makes the live block solid, and delays the change for its delay's room-object
    /// passes. Crumble blocks that grow back reverse their animation and restore the parent; the others end on air. The
    /// collision check returns solid for the triggering frame on its own, whether or not the crumble took a place.
    /// </remarks>
    public bool TrySpawnSamusContactCrumbleBlock(
        RoomLevelData level,
        Position16<RoomBlocks> position,
        ContactCrumbleBlock crumble)
    {
        Ensure.NotNull(level);
        BlockReactionChange change = BlockReactionChanges.ContactCrumble(crumble);

        if (_places.Spawn() is not { } place)
            return false;

        RoomCollisionBlock block = level.GetCollisionBlock(position);
        place.Block = position;
        // The struck block keeps only its collision; the parent shows unmirrored, whatever the block's mirroring (#1581).
        // The setup writes the whole block, its picture becoming the parent's, so it shows the parent (#2502).
        RoomTerrainBlock restore = block.Terrain.WithAppearance(_drawing.SetupBlock(RoomObjectSetupBlock.CrumbleBlockParent));
        place.Become(new BlockReactionObject(change, restore));
        level.SetTerrain(position, restore.WithCollision(RoomCollisionType.SolidBlock));
        return true;
    }

    /// <summary>
    /// Runs the Speed Booster block setup for a special block selected by either the Speed Booster blocks every area has or
    /// Brinstar's own.
    /// </summary>
    /// <remarks>
    /// The setup accepts boost-counter stage four and all six directional shinespark poses. On acceptance it preserves
    /// the collision kind in the eventual restore block, substitutes the Speed Booster parent's block, and makes the
    /// live block air before the
    /// room objects' step draws the first crumble frame. Rejected contact takes no place and leaves the block solid to
    /// the bomb.
    /// </remarks>
    /// <returns>True when contact passes: accepted setup, or an exhausted room-object pool.</returns>
    public bool TrySpawnSamusSpeedBoosterBlock(
        RoomLevelData level,
        Position16<RoomBlocks> position,
        RoomBlockBehavior behavior,
        IRoomSamus samus)
    {
        Ensure.NotNull(level);
        Ensure.NotNull(samus);
        if (!SpeedBoosterBlocks.TryResolve(behavior, out BlockReactionChange? crumble))
        {
            return false;
        }

        // A Speed Booster block lets Samus through unless its reaction refuses her. When every place is held no reaction
        // takes a place, so nothing can refuse her: she passes and the block stays as it is, unbroken.
        bool activeSpeedBooster = samus.IsActivelySpeedBoosting;
        bool activeShinespark = samus.IsShinesparking;
        if (!activeSpeedBooster && !activeShinespark)
            return _places.IsFull;

        if (_places.Spawn() is not { } place)
            return true;

        RoomCollisionBlock block = level.GetCollisionBlock(position);
        place.Block = position;
        // The struck block keeps only its collision; the parent shows unmirrored, whatever the block's mirroring (#1581).
        // The setup writes the whole block, its picture becoming the parent's, so it shows the parent (#2502).
        RoomTerrainBlock restore = block.Terrain.WithAppearance(_drawing.SetupBlock(RoomObjectSetupBlock.SpeedBoosterBlockParent));
        place.Become(new BlockReactionObject(crumble, restore));
        level.SetTerrain(position, restore.WithCollision(RoomCollisionType.Air));
        return true;
    }

    /// <summary>
    /// Whether a breakup that started at <paramref name="block"/> has shown its last stage, breaking the block open,
    /// and the block has not grown back since.
    /// </summary>
    internal bool IsBrokenOpen(Position16<RoomBlocks> block) => _brokenOpenBlocks.Contains(block);
}

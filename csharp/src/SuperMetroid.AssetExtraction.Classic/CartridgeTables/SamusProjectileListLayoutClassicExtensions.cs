using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Samus;

namespace SuperMetroid.AssetExtraction.CartridgeTables;

/// <summary>The members of <see cref="SamusProjectileListLayout"/> only the classic game's installation uses.</summary>
internal static partial class SamusProjectileListLayoutClassicExtensions
{
    extension(SamusProjectileListLayout samusProjectileListLayout)
    {
        /// <summary>
        /// The instruction pointer <paramref name="place"/> stands for: its beat's record, or the list's end once the segment's
        /// beats are played.
        /// </summary>
        internal ushort Position(SamusProjectileSegmentBeat place) =>
            samusProjectileListLayout.recordPositions[place.Segment][place.Beat == SamusProjectileAnimations.Segments.Beats(place.Segment).Count
                ? samusProjectileListLayout.positions[place.Segment].RecordCount
                : place.Beat];

        /// <summary>The animation place a nonzero instruction pointer <paramref name="pointer"/> stands for, when it is a list position.</summary>
        internal bool TryPlaceAt(int pointer, out SamusProjectileSegmentBeat place) =>
            samusProjectileListLayout._places.TryGetValue(checked((ushort)pointer), out place);
    }
}

using SuperMetroid.Core.Fx.ColourEffects;
using SuperMetroid.AssetExtraction.Fx.PaletteFx;
using SuperMetroid.Core;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending;

/// <summary>The members of <see cref="EndingSpaceBackdropColours"/> only the classic game's installation uses.</summary>
internal static partial class EndingSpaceBackdropColoursClassicExtensions
{
    extension(EndingSpaceBackdropColours)
    {
        /// <summary>The frames of the space's colour effect, each showing one backdrop.</summary>
        internal static int FrameCount => ZebesExplosionWhiteoutPaletteFxColorDefinitions.ColorFrames.FrameCount;

        /// <summary>The backdrops of <paramref name="backdrops"/>, first frame first.</summary>
        /// <param name="backdrops">The space's backdrops, each frame's.</param>
        internal static RgbColor[] InFrameOrder(EndingSpaceBackdrops backdrops)
        {
            Ensure.NotNull(backdrops);
            PaletteFxColorFrames frames = ZebesExplosionWhiteoutPaletteFxColorDefinitions.ColorFrames;
            var ordered = new RgbColor[frames.FrameCount];
            for (int frame = 0; frame < ordered.Length; frame++)
                ordered[frame] = backdrops.Of(frames.Frame(frame).Frame);
            return ordered;
        }
    }
}

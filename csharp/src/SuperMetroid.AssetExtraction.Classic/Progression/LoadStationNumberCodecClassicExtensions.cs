using SuperMetroid.Core;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Progression;

/// <summary>The members of <see cref="LoadStationNumberCodec"/> only the classic game's installation uses.</summary>
public static partial class LoadStationNumberCodecClassicExtensions
{
    extension(LoadStationNumberCodec)
    {
        /// <summary>The number <paramref name="station"/>'s area's station list gives it.</summary>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="station"/> is not a load station.</exception>
        public static int Number(LoadStation station) =>
            LoadStationNumberCodec.Numbers.TryGetValue(Ensure.NotNull(station), out int number)
                ? number
                : throw new ArgumentOutOfRangeException(nameof(station), station, "Not a load station.");
    }
}

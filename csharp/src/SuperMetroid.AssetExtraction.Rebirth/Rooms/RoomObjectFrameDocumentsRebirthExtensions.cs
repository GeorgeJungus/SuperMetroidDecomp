
namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The members of <see cref="RoomObjectFrameDocuments"/> only the Godot game's assets use.</summary>
internal static partial class RoomObjectFrameDocumentsRebirthExtensions
{
    extension(RoomObjectFrameDocuments roomObjectFrameDocuments)
    {
        /// <summary>The cells of the frame named <paramref name="frame"/> of the family kept under <paramref name="directory"/>.</summary>
        /// <exception cref="InvalidDataException">The family has no such frame.</exception>
        internal IReadOnlyList<RoomObjectFrameImageFiles.FrameCell> Cells(string directory, string frame) =>
            roomObjectFrameDocuments._cells.TryGetValue(directory, out IReadOnlyDictionary<string, RoomObjectFrameImageFiles.FrameCell[]>? frames) && frames.TryGetValue(frame, out RoomObjectFrameImageFiles.FrameCell[]? cells)
                ? cells
                : throw new InvalidDataException($"The installation keeps no room object frame {frame} under {directory}.");
    }
}

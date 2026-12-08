using SuperMetroid.Core.Samus.Death;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core;
using System.Runtime.CompilerServices;
using SuperMetroid.Core.Samus.Poses;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="InstalledSamusBody"/> only the classic game's installation uses.</summary>
internal static partial class InstalledSamusBodyClassicExtensions
{
    /// <summary>Each body's content identity, worked out once.</summary>
    private static readonly ConditionalWeakTable<InstalledSamusBody, string> ContentIdentities = new();

    /// <summary>
    /// SHA-256 of each pose's art origin, pictured frames and shown frames with their pictures, the death steps and the arm
    /// cannon's layout.
    /// </summary>
    private static string IdentityOf(InstalledSamusBody body) => SelectedPresentationHash.Create("samus-body-game-v2", content =>
    {
        foreach (SamusPoseId pose in SamusPoseNumbers.RecordedPoses)
        {
            SamusPoseAnimation animation = SamusAnimationDelays.AnimationForPose(pose);
            content.Append("art origin", body.artOrigins[pose]);
            content.Append("frame count", body.frames[pose].Count);
            foreach ((SamusAnimationFrame frame, int rise) in body.frames[pose])
            {
                content.AppendName("frame", animation.NameOf(frame));
                content.Append("origin rise", rise);
            }
            IReadOnlyDictionary<SamusAnimationFrame, SamusAnimationFrame> shown = body.ShownFrames.PictureFrames[pose];
            content.Append("shown frame count", shown.Count);
            foreach ((SamusAnimationFrame frame, SamusAnimationFrame picture) in shown.OrderBy(pair => pair.Key, animation.FrameOrder))
            {
                content.AppendName("shown frame", animation.NameOf(frame));
                content.AppendName("picture frame", animation.NameOf(picture));
            }
        }
        content.Append("death steps", Convert.FromHexString(body.DeathSteps.ContentIdentity));
        content.Append("arm cannon", Convert.FromHexString(body.ArmCannon.ContentIdentity));
    });

    extension(InstalledSamusBody installedSamusBody)
    {
        /// <summary>
        /// SHA-256 of each pose's art origin, pictured frames and shown frames with their pictures, the death steps and the arm
        /// cannon's layout.
        /// </summary>
        public string ContentIdentity => ContentIdentities.GetValue(installedSamusBody, IdentityOf);

        /// <summary>The art origin of <paramref name="pose"/>.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The pose has no record.</exception>
        internal int ArtOrigin(SamusPoseId pose) => installedSamusBody.artOrigins.TryGetValue(pose, out int offset)
            ? offset
            : throw new ArgumentOutOfRangeException(nameof(pose), pose, "The pose has no record in the pose tables.");

        /// <summary>The pictured body frames of <paramref name="pose"/>, by frame of its animation: where each places the body.</summary>
        /// <exception cref="ArgumentOutOfRangeException">The pose has no record.</exception>
        internal IReadOnlyDictionary<SamusAnimationFrame, int> FramesOf(SamusPoseId pose) =>
            installedSamusBody.frames.TryGetValue(pose, out SortedDictionary<SamusAnimationFrame, int>? shown)
                ? shown
                : throw new ArgumentOutOfRangeException(nameof(pose), pose, "The pose has no record in the pose tables.");
    }
}

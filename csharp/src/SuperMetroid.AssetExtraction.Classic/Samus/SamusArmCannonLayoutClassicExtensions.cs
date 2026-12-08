using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Samus.Projectiles;
using System.Text.Json.Serialization;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Samus.Poses;
using System.Text.Json;
using SuperMetroid.Core;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The members of <see cref="SamusArmCannonLayout"/> only the classic game's installation uses.</summary>
internal static partial class SamusArmCannonLayoutClassicExtensions
{
    /// <summary>Strict camel-case options for loading and writing the layout document, with names for every enumeration.</summary>
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true,
        WriteIndented = true,
        Converters =
        {
            new SamusArmCannonDrawOrderJsonConverter(),
            new SamusProjectileDirectionJsonConverter(),
            new SamusPoseIdJsonConverter(),
        },
    };

    /// <summary>The placement <paramref name="document"/> describes for <paramref name="pose"/>.</summary>
    /// <exception cref="InvalidDataException">A displacement names no frame of the pose's animation.</exception>
    private static SamusArmCannonPlacement Placement(SamusPoseId pose, SamusArmCannonPoseDocument document)
    {
        SamusPoseAnimation animation = SamusAnimationDelays.AnimationForPose(pose);
        return new SamusArmCannonPlacement(document.DrawOrder, document.Direction, document.LaterDirection,
            document.Displacements.ToDictionary(pair => animation.FrameNamed(pair.Key), pair => pair.Value));
    }

    extension(SamusArmCannonLayout)
    {
        /// <summary>Parses the installed layout document, as the player may have edited it, and validates its placements.</summary>
        /// <exception cref="InvalidDataException">
        /// The document is malformed or has another version, the placements do not cover exactly the poses with records, or a
        /// displacement names no frame of its pose's animation.
        /// </exception>
        internal static SamusArmCannonLayout Read(Stream json)
        {
            SamusArmCannonLayoutDocument document = JsonAssetDocument.Read(json, ClassicJson.Info<SamusArmCannonLayoutDocument>(Options), "arm-cannon layout");
            if (document.Version != SamusArmCannonArtworkFormat.Version || document.Poses is null ||
                document.Poses.Values.Any(pose => pose is null || pose.Displacements is null))
                throw new InvalidDataException("Arm-cannon layout has an invalid version or table geometry.");
            return new SamusArmCannonLayout(document.Poses.ToDictionary(pose => pose.Key, pose => Placement(pose.Key, pose.Value)));
        }
    }

    extension(SamusArmCannonLayout samusArmCannonLayout)
    {
        /// <summary>SHA-256 of each pose's drawing order, directions and displacements.</summary>
        public string ContentIdentity => SelectedPresentationHash.Create("samus-arm-cannon-layout-v2", content =>
        {
            foreach (SamusPoseId pose in SamusPoseNumbers.RecordedPoses)
            {
                SamusArmCannonPlacement placement = samusArmCannonLayout.placements[pose];
                content.AppendName("draw order", SamusArmCannonDrawOrderKeys.Installed.Of(placement.DrawOrder));
                content.AppendName("first direction", SamusProjectileDirectionKeys.Installed.Of(placement.FirstDirection));
                content.AppendName("later direction", placement.LaterDirection is { } later ? SamusProjectileDirectionKeys.Installed.Of(later) : string.Empty);
                content.Append("displacement count", placement.Offsets.Count);
                SamusPoseAnimation animation = SamusAnimationDelays.AnimationForPose(pose);
                foreach ((SamusAnimationFrame frame, Offset16<RoomPixels> offset) in placement.Offsets.OrderBy(pair => pair.Key, animation.FrameOrder))
                {
                    content.AppendName("animation frame", animation.NameOf(frame));
                    content.Append("x", offset.X);
                    content.Append("y", offset.Y);
                }
            }
        });

        /// <summary>Serializes the layout as indented camel-case UTF-8 JSON for <c>samus-arm-cannon.json</c>.</summary>
        internal byte[] Write() => JsonSerializer.SerializeToUtf8Bytes(new SamusArmCannonLayoutDocument
        {
            Version = SamusArmCannonArtworkFormat.Version,
            Poses = SamusPoseNumbers.RecordedPoses.ToDictionary(pose => pose, pose =>
            {
                SamusArmCannonPlacement placement = samusArmCannonLayout.placements[pose];
                return new SamusArmCannonPoseDocument
                {
                    DrawOrder = placement.DrawOrder,
                    Direction = placement.FirstDirection,
                    LaterDirection = placement.LaterDirection,
                    Displacements = placement.Offsets.OrderBy(pair => pair.Key, SamusAnimationDelays.AnimationForPose(pose).FrameOrder).ToDictionary(
                        pair => SamusAnimationDelays.AnimationForPose(pose).NameOf(pair.Key), pair => pair.Value, StringComparer.Ordinal),
                };
            }),
        }, global::SuperMetroid.AssetExtraction.ClassicJson.Info<global::SuperMetroid.AssetExtraction.Samus.SamusArmCannonLayoutDocument>(Options));
    }
}

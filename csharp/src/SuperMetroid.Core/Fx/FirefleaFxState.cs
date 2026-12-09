using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms;
namespace SuperMetroid.Core.Fx;

/// <summary>
/// The Fireflea room effect's state: where its flash stands (<c>FirefleaFlashAnimations</c>), which its per-frame
/// behaviour plays on, the darkness the dying Firefleas bring, and the shade it publishes (<c>Tint</c>). A Fireflea
/// room's effect creates it as the room loads, showing its flash's first look in an undarkened room, and it lives as long
/// as that room (#2053, #2367).
/// </summary>
public sealed partial class FirefleaFxState
{
}

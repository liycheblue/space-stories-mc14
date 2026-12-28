using System.Numerics;
using Robust.Shared.GameStates;

namespace Content.Shared._Stories.Xenonids.Hud;

// Индивидуальные оффсеты HUD-индикаторов для ксеноморфов из _Stories.
// Позволяет задавать разное положение иконок для разных каст (личинка, лицехват, дрон и т.д.),
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class XenoStoriesHudOffsetComponent : Component
{
    // Смещение для индикатора горения.

    [DataField, AutoNetworkedField]
    public Vector2 BurningOffset = Vector2.Zero;

    // Смещение для другого индикатора. А именно для щита.
    [DataField, AutoNetworkedField]
    public Vector2 ShieldOffset = Vector2.Zero;
}

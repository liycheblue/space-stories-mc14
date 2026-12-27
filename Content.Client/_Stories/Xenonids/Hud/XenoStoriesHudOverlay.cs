// XenoStoriesHudOverlay.cs — отдельный HUD-оверлей для индикаторов ксеноморфов

using Robust.Client.Graphics;
using Robust.Shared.Enums;

namespace Content.Client._Stories.Xenonids.Hud;

// Оверлей для рисования горения и другого.
public sealed class XenoStoriesHudOverlay : Overlay
{
    // OverlaySpace определяет слой отрисовки.
    // WorldSpaceBelowFOV — под туманом войны, как и XenoHudOverlay.
    public override OverlaySpace Space => OverlaySpace.WorldSpaceBelowFOV;

    // Вызов конструктора при создании оверлея
    public XenoStoriesHudOverlay()
    {
        IoCManager.InjectDependencies(this);
    }

    // Отрисовка
    protected override void Draw(in OverlayDrawArgs args)
    {
    }
}

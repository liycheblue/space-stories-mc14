using Robust.Client.Graphics;

namespace Content.Client._Stories.Xenonids.Hud;

public sealed partial class XenoStoriesHudOverlaySystem : EntitySystem
{
    [Dependency] private IOverlayManager _overlay = default!;

    public override void Initialize()
    {
        if (!_overlay.HasOverlay<XenoStoriesHudOverlay>())
            _overlay.AddOverlay(new XenoStoriesHudOverlay());
    }

    public override void Shutdown()
    {
        _overlay.RemoveOverlay<XenoStoriesHudOverlay>();
    }
}

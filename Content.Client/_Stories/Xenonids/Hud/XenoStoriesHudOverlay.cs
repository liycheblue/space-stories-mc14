using Content.Shared._RMC14.Atmos;
using Content.Shared._RMC14.Xenonids;
using Content.Shared.Atmos.Components;
using Content.Shared.Mobs.Components;
using Content.Shared.Mobs.Systems;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Shared.Enums;
using Robust.Shared.Timing;
using Robust.Shared.Utility;
using System.Numerics;

namespace Content.Client._Stories.Xenonids.Hud;

public sealed class XenoStoriesHudOverlay : Overlay
{
    [Dependency] private readonly IEntityManager _entity = default!;
    [Dependency] private readonly IPlayerManager _players = default!;
    [Dependency] private readonly IGameTiming _timing = default!;

    private readonly ContainerSystem _container;
    private readonly MobStateSystem _mobState;
    private readonly SpriteSystem _sprite;
    private readonly TransformSystem _transform;

    private readonly EntityQuery<OnFireComponent> _onFireQuery;
    private readonly EntityQuery<FlammableComponent> _flammableQuery;
    private readonly EntityQuery<XenoComponent> _xenoQuery;
    private readonly EntityQuery<MobStateComponent> _mobStateQuery;
    private readonly EntityQuery<SpriteComponent> _spriteQuery;
    private readonly EntityQuery<TransformComponent> _xformQuery;

    private readonly ResPath _rsiPathBurning = new("/Textures/_Stories/Interface/xeno_burning.rsi");

    public override OverlaySpace Space => OverlaySpace.WorldSpaceBelowFOV;

    public XenoStoriesHudOverlay()
    {
        IoCManager.InjectDependencies(this);

        // Ссылки
        _container = _entity.System<ContainerSystem>();
        _mobState = _entity.System<MobStateSystem>();
        _sprite = _entity.System<SpriteSystem>();
        _transform = _entity.System<TransformSystem>();

        // Кэш запросов
        _onFireQuery = _entity.GetEntityQuery<OnFireComponent>();
        _flammableQuery = _entity.GetEntityQuery<FlammableComponent>();
        _xenoQuery = _entity.GetEntityQuery<XenoComponent>();
        _mobStateQuery = _entity.GetEntityQuery<MobStateComponent>();
        _spriteQuery = _entity.GetEntityQuery<SpriteComponent>();
        _xformQuery = _entity.GetEntityQuery<TransformComponent>();
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        // Рисуем только если локальный игрок — ксеноморф.
        if (!_entity.HasComponent<XenoComponent>(_players.LocalEntity))
            return;

        DrawBurning(in args);
    }

    // Заглушка — логика будет добавлена в следующем коммите.
    private void DrawBurning(in OverlayDrawArgs args)
    {
    }
}

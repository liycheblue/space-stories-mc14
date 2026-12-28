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
using Content.Shared._RMC14.Stealth;
using Content.Shared._Stories.Xenonids.Hud;
using static Robust.Shared.Utility.SpriteSpecifier;
using Robust.Shared.Configuration;
using Robust.Shared.Log;                                                               // <===== Временно

namespace Content.Client._Stories.Xenonids.Hud;

public sealed partial class XenoStoriesHudOverlay : Overlay
{
    [Dependency] private IEntityManager _entity = default!;
    [Dependency] private IPlayerManager _players = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IConfigurationManager _cfg = default!;
    [Dependency] private ILogManager _logManager = default!;                            // <========= временно

    private readonly ContainerSystem _container;
    private readonly MobStateSystem _mobState;
    private readonly SpriteSystem _sprite;
    private readonly TransformSystem _transform;
    private readonly ISawmill _sawmill;

    private readonly EntityQuery<OnFireComponent> _onFireQuery;
    private readonly EntityQuery<FlammableComponent> _flammableQuery;
    private readonly EntityQuery<XenoComponent> _xenoQuery;
    private readonly EntityQuery<MobStateComponent> _mobStateQuery;
    private readonly EntityQuery<SpriteComponent> _spriteQuery;
    private readonly EntityQuery<TransformComponent> _xformQuery;
    private readonly EntityQuery<EntityActiveInvisibleComponent> _invisQuery;
    private readonly EntityQuery<XenoStoriesHudOffsetComponent> _storiesOffsetQuery;
    private readonly ResPath _rsiPathBurning = new("/Textures/_Stories/Interface/xeno_burning.rsi");
    public override OverlaySpace Space => OverlaySpace.WorldSpace; // На рмс так делали

    public XenoStoriesHudOverlay()
    {
        IoCManager.InjectDependencies(this);

        // Ссылки
        _container = _entity.System<ContainerSystem>();
        _mobState = _entity.System<MobStateSystem>();
        _sprite = _entity.System<SpriteSystem>();
        _transform = _entity.System<TransformSystem>();

        // Кэш запросов
        //_onFireQuery = _entity.GetEntityQuery<OnFireComponent>();
        _flammableQuery = _entity.GetEntityQuery<FlammableComponent>();
        _xenoQuery = _entity.GetEntityQuery<XenoComponent>();
        _mobStateQuery = _entity.GetEntityQuery<MobStateComponent>();
        //_spriteQuery = _entity.GetEntityQuery<SpriteComponent>();
        _xformQuery = _entity.GetEntityQuery<TransformComponent>();
        _invisQuery = _entity.GetEntityQuery<EntityActiveInvisibleComponent>();
        _storiesOffsetQuery = _entity.GetEntityQuery<XenoStoriesHudOffsetComponent>();

        _sawmill = _logManager.GetSawmill("xeno.burning");                            // <========= временно
    }

    protected override void Draw(in OverlayDrawArgs args)
    {
        // Рисуем если игрок — ксено
        if (!_entity.HasComponent<XenoComponent>(_players.LocalEntity))
            return;

        DrawBurning(in args);
    }

    private void DrawBurning(in OverlayDrawArgs args)
    {
        var handle = args.WorldHandle;
        var eyeRot = args.Viewport.Eye?.Rotation ?? default;

        var scaleMatrix = Matrix3x2.CreateScale(new Vector2(1, 1));
        var rotationMatrix = Matrix3Helpers.CreateRotation(-eyeRot);
        // Стиль огня из настроек
        var style = _cfg.GetCVar(StoriesXenoHudCVars.BurningIndicatorStyle);

        // Перебираем все сущности с OnFireComponent, SpriteComponent, TransformComponent.
        var burning = _entity.AllEntityQueryEnumerator<OnFireComponent, SpriteComponent, TransformComponent>();
        while (burning.MoveNext(out var uid, out var onFire, out var sprite, out var xform))
        {
            if (xform.MapID != args.MapId)
                continue;

            if (_container.IsEntityOrParentInContainer(uid, xform: xform))
                continue;

            if (_invisQuery.HasComp(uid))
                continue;

            if (!_xenoQuery.HasComp(uid))
                continue;

            if (_mobStateQuery.TryComp(uid, out var mobState) &&
                _mobState.IsDead(uid, mobState))
                continue;
            // Границы спрайта для вычисления оффсетов
            var bounds = _sprite.GetLocalBounds((uid, sprite));
            var worldPos = _transform.GetWorldPosition(xform, _xformQuery);

            if (!bounds.Translated(worldPos).Intersects(args.WorldAABB))
                continue;

            var worldMatrix = Matrix3x2.CreateTranslation(worldPos);
            var scaledWorld = Matrix3x2.Multiply(scaleMatrix, worldMatrix);
            var matrix = Matrix3x2.Multiply(rotationMatrix, scaledWorld);
            handle.SetTransform(matrix);

            // Уровень стаков: 1-10, шаг 4.5 (0-45) т.к. по коду максимум 45 стаков
            var flammable = _flammableQuery.CompOrNull(uid);
            var level = 1;
            if (flammable != null)

            {
                // Делим на 4.5, деление нужно дробное и округляем вверх до целого
                level = (int)Math.Ceiling(flammable.FireStacks / 4.5f);
                level = Math.Clamp(level, 1, 10);
            }

            // Цвет огня (по умолчанию оранжевый)
            var color = Color.Orange;
            if (_entity.TryGetComponent<RMCFireColorComponent>(uid, out var fireColor))
                color = fireColor.Color;

            // Огонь для вычисления смещений
            var fireIcon = new Rsi(_rsiPathBurning, "BurningIndicator");
            var fireTexture = _sprite.GetFrame(fireIcon, _timing.CurTime);

            // Вычисляем базовые смещения (одинаковы для всех стилей)
            var yOffset = (bounds.Height + sprite.Offset.Y) / 2f - (float)fireTexture.Height / EyeManager.PixelsPerMeter * bounds.Height;
            var xOffset = (bounds.Width + sprite.Offset.X) / 2f - (float)fireTexture.Width / EyeManager.PixelsPerMeter * bounds.Width;

            if (_storiesOffsetQuery.TryComp(uid, out var storiesOffset))
            {
                xOffset += storiesOffset.BurningOffset.X;
                yOffset += storiesOffset.BurningOffset.Y;
            }

            var position = new Vector2(xOffset, yOffset);

            if (style == "fill")
            {
                // Задник (свой цвет, не окрашиваем)
                var backIcon = new Rsi(_rsiPathBurning, "BurningIndicator_back");
                var backTexture = _sprite.GetFrame(backIcon, _timing.CurTime);
                handle.DrawTexture(backTexture, position, Color.White);

                // Заполненность (окрашивается в цвет огня)
                var fillIcon = new Rsi(_rsiPathBurning, $"BurningIndicator_fill_{level}");
                var fillTexture = _sprite.GetFrame(fillIcon, _timing.CurTime);
                handle.DrawTexture(fillTexture, position, color);

                // Огонь (окрашивается)
                //var fireIcon = new Rsi(_rsiPathBurning, "BurningIndicator");
                //var fireTexture = _sprite.GetFrame(fireIcon, _timing.CurTime);
                handle.DrawTexture(fireTexture, position, color);

                // Рамка (свой цвет, поверх)
                var frameIcon = new Rsi(_rsiPathBurning, "BurningIndicator_frame");
                var frameTexture = _sprite.GetFrame(frameIcon, _timing.CurTime);
                handle.DrawTexture(frameTexture, position, Color.White);
                _sawmill.Debug($"fill: uid={uid}, FireStacks={flammable?.FireStacks}, level={level}, state=BurningIndicator_fill_{level}");

            }
            else if (style == "shrink")
            {
                // Только огонь нужного размера (окрашивается)
                var shrinkIcon = new Rsi(_rsiPathBurning, $"BurningIndicator_shrink_{level}");
                var shrinkTexture = _sprite.GetFrame(shrinkIcon, _timing.CurTime);
                handle.DrawTexture(shrinkTexture, position, color);
            }
            else
            {
                // digits (как сейчас)
                //var fireIcon = new Rsi(_rsiPathBurning, "BurningIndicator");
                //var fireTexture = _sprite.GetFrame(fireIcon, _timing.CurTime);
                handle.DrawTexture(fireTexture, position, color);

                var digitIcon = new Rsi(_rsiPathBurning, $"BurningIndicator_num_{level}");
                var digitTexture = _sprite.GetFrame(digitIcon, _timing.CurTime);
                handle.DrawTexture(digitTexture, position, color);
            }

        } // Сбиваюсь. Тут цикл
        // Нужно после цикла отображать
        handle.SetTransform(Matrix3x2.Identity);
    }
}

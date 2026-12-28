using Robust.Shared.Configuration;

namespace Content.Client._Stories.Xenonids.Hud;

/// <summary>
/// CVar-ы для HUD-а ксеноморфов из _Stories.
/// </summary>
[CVarDefs]
public sealed class StoriesXenoHudCVars
{
    // Индикатор горения
    public static readonly CVarDef<string> BurningIndicatorStyle = CVarDef.Create("stories.xeno.burning_indicator_style", "digits", CVar.CLIENTONLY | CVar.ARCHIVE);
    public static readonly CVarDef<string> BurningIndicatorColor = CVarDef.Create("stories.xeno.burning_indicator_color", "adaptive", CVar.CLIENTONLY | CVar.ARCHIVE);

    // Индикатор щита (B-гель) — добавить здесь. Пока что оставлю так
    // public static readonly CVarDef<bool> ShieldDebuffIndicator = CVarDef.Create("stories.xeno.shield_debuff_indicator", true, CVar.CLIENTONLY | CVar.ARCHIVE);
}

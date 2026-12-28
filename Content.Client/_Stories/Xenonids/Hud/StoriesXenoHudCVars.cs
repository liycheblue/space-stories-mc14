using Robust.Shared.Configuration;

namespace Content.Client._Stories.Xenonids.Hud;

/// <summary>
/// CVar-ы для HUD-а ксеноморфов из _Stories.
/// </summary>
[CVarDefs]
public sealed class StoriesXenoHudCVars
{
    // Индикатор горения
    public static readonly CVarDef<string> BurningIndicatorStyle = ...;
    public static readonly CVarDef<string> BurningIndicatorColor = ...;

    // Индикатор щита (B-гель) — добавить здесь
    // public static readonly CVarDef<bool> ShieldDebuffIndicator = ...;
}

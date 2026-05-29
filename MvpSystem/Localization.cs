using Achievements;
using LabApi.Features.Wrappers;
using PlayerRoles;

namespace MvpSystem;

internal enum MvpLanguage
{
    Chinese,
    English
}

internal static class Localization
{
    internal static MvpLanguage Resolve(Player player = null)
    {
        var configured = MvpSystem.Singleton?.Config?.Language?.Trim().ToLowerInvariant();
        return configured switch
        {
            "en" => MvpLanguage.English,
            "cn" or "zh" or "zh-cn" => MvpLanguage.Chinese,
            _ => TryResolveClientLanguage(player, out var language) ? language : MvpLanguage.Chinese
        };
    }

    internal static string Select(string english, string chinese, MvpLanguage language)
    {
        return language == MvpLanguage.English ? english : chinese;
    }

    internal static string AchievementName(AchievementName achievement, MvpLanguage language)
    {
        var cfg = MvpSystem.Singleton.Config;
        var source = language == MvpLanguage.English ? cfg.AchievementNames : cfg.CnAchievementNames;
        return source.TryGetValue(achievement, out var text)
            ? text
            : $"<color=#FF0000>ERROR ACHIEVEMENT NAME TRANSLATION MISSING FOR {achievement}</color>";
    }

    internal static string AchievementDescription(AchievementName achievement, MvpLanguage language)
    {
        var cfg = MvpSystem.Singleton.Config;
        var source = language == MvpLanguage.English ? cfg.AchievementDescriptions : cfg.CnAchievementDescriptions;
        return source.TryGetValue(achievement, out var text)
            ? text
            : $"<color=#FF0000>ERROR ACHIEVEMENT DESCRIPTION TRANSLATION MISSING FOR {achievement}</color>";
    }

    internal static string RoleName(RoleTypeId role, MvpLanguage language)
    {
        if (role == RoleTypeId.Tutorial)
            return language == MvpLanguage.English ? "<color=#FF96DE>Serpent's Hand</color>" : "<color=#FF96DE>蛇之手</color>";

        return role.ToString();
    }

    private static bool TryResolveClientLanguage(Player player, out MvpLanguage language)
    {
        language = MvpLanguage.Chinese;

        // Current LabAPI/SCP:SL server wrappers do not expose a stable per-client language property.
        // Keep this hook small so it can be filled in if Northwood exposes one later.
        _ = player;
        return false;
    }
}

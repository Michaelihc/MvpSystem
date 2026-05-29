using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Achievements;
using CustomPlayerEffects;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp106Events;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Paths;
using Mirror;
using MvpSystem.ApiFeatures;
using PlayerRoles;
using PlayerStatsSystem;
using UnityEngine;
using UserSettings.ServerSpecific;

namespace MvpSystem;

public static class EventHandler
{
    private const string MvpStatKey = "MVPs";

    private static readonly Dictionary<Stat, Stats> PreviousStats = new();
    private static readonly Dictionary<int, Stats> PlayerStats = new();
    private static readonly Dictionary<string, string> PocketDimensionAttackers = new(StringComparer.Ordinal);
    private static readonly Stopwatch Stopwatch = new();
    private static readonly Dictionary<string, string> ClipPaths = new();

    internal static void OnPlayerJoined(PlayerJoinedEventArgs ev)
    {
        PlayerStats[ev.Player.PlayerId] = new Stats(ev.Player);

        var result = PreviousStats.FirstOrDefault(p => p.Value.UserId == ev.Player.UserId);
        if (result.Value != null) result.Value.Name = ev.Player.Nickname;
    }

    internal static void OnPlayerReceivedAchievement(PlayerReceivedAchievementEventArgs ev)
    {
        if (ev.Player == null) return;
        OnPlayerAchieve(ev.Player, ev.Achievement);
    }

    internal static void OnWaitingForPlayers()
    {
        try
        {
            ApiManager.CheckForUpdates();
        }
        catch (Exception ex)
        {
            LogManager.Warn($"Version check failed: {ex.Message}");
        }

        PlayerStats.Clear();
        PreviousStats.Clear();
        PocketDimensionAttackers.Clear();
        ClipPaths.Clear();
    }

    internal static void OnRoundStart()
    {
        Stopwatch.Restart();
        PocketDimensionAttackers.Clear();
        ClipPaths.Clear();

        var cfg = MvpSystem.Singleton.Config;
        if (cfg == null) return;

        var musicDir = Path.Combine(PathManager.Configs.FullName, "MvpMusic");
        foreach (var config in cfg.MvpMusic)
        {
            var filePath = Path.Combine(musicDir, config.Value);
            if (File.Exists(filePath))
                ClipPaths[config.Key + "-" + config.Value] = filePath;
            else
                LogManager.Debug($"Configured MVP music file was not found: {filePath}");
        }
    }

    internal static void OnRoundRestarted()
    {
        Stopwatch.Reset();
        PlayerStats.Clear();
        PocketDimensionAttackers.Clear();
        ClipPaths.Clear();
    }

    internal static void OnPlayerHurt(PlayerHurtEventArgs ev)
    {
        if (!IsTrackable(ev.Attacker) || ev.Player == null || ev.Attacker.UserId == ev.Player.UserId)
            return;

        if (ev.DamageHandler is not AttackerDamageHandler damageHandler) return;
        if (!TryGetRoundStats(ev.Attacker, out var stats)) return;

        stats.TotalDamage += Math.Max(0f, damageHandler.TotalDamageDealt);
    }

    internal static void OnPlayerDying(PlayerDyingEventArgs ev)
    {
        if (!ev.IsAllowed || !IsTrackable(ev.Player)) return;

        var pocketAttacker = ev.Attacker == null ? TryGetPocketDimensionAttacker(ev.Player, ev.DamageHandler) : null;
        if (pocketAttacker != null)
        {
            if (TryGetRoundStats(pocketAttacker, out var scpStats))
            {
                scpStats.KillsAsScp++;
                if (scpStats.ScpRole == RoleTypeId.None)
                    scpStats.ScpRole = RoleTypeId.Scp106;
            }

            ClearPocketDimension(ev.Player);
            return;
        }

        if (!IsTrackable(ev.Attacker) || ev.Attacker.UserId == ev.Player.UserId) return;
        if (!TryGetRoundStats(ev.Attacker, out var playerStat)) return;

        if (ev.Player.Team == Team.SCPs && ev.Player.Role != RoleTypeId.Scp0492)
        {
            playerStat.ScpsKilled.Add(ev.Player.Role);
            if (playerStat.ScpKilledTime < 0)
                playerStat.ScpKilledTime = (float)NetworkTime.time;
        }

        if (ev.Attacker.Team != Team.SCPs && ev.Attacker.Faction != ev.Player.Faction)
            playerStat.TotalKills++;
    }

    internal static void OnPlayerDeath(PlayerDeathEventArgs ev)
    {
        var attacker = ev.Attacker ?? TryGetPocketDimensionAttacker(ev.Player, ev.DamageHandler);
        if (!IsTrackable(attacker) || attacker.UserId == ev.Player.UserId) return;
        if (attacker.Team != Team.SCPs) return;
        if (!TryGetRoundStats(attacker, out var stats)) return;

        stats.KillsAsScp++;
        if (stats.ScpRole == RoleTypeId.None)
            stats.ScpRole = attacker.Role;

        if (IsPocketDimensionDeath(ev.DamageHandler))
            ClearPocketDimension(ev.Player);
    }

    internal static void OnScp106TeleportedPlayer(Scp106TeleportedPlayerEvent ev)
    {
        if (IsTrackable(ev.Player) && IsTrackable(ev.Target))
            PocketDimensionAttackers[ev.Target.UserId] = ev.Player.UserId;
    }

    internal static void OnPlayerLeftPocketDimension(PlayerLeftPocketDimensionEventArgs ev)
    {
        if (ev.IsSuccessful)
            ClearPocketDimension(ev.Player);
    }

    internal static void OnPlayerEscaping(PlayerEscapingEventArgs ev)
    {
        if (!ev.IsAllowed || !TryGetRoundStats(ev.Player, out var stats))
            return;

        stats.EscapeTime = (float)Stopwatch.Elapsed.TotalSeconds;
        stats.EscapeRole = ev.OldRole;
    }

    internal static void OnRoundEnded(RoundEndedEventArgs ev)
    {
        LogManager.Debug($"OnRoundEnded called. PlayerStats count: {PlayerStats.Count}");
        try
        {
            Stats topKillsAsScp = null;
            Stats topScpsKilled = null;
            Stats topScpKilledTime = null;
            Stats topTotalKills = null;
            Stats topEscapeTime = null;
            Stats topAchievement = null;
            Stats topTotalDamageDealt = null;

            foreach (var s in PlayerStats.Values)
            {
                if (s.KillsAsScp != 0 && (topKillsAsScp == null || s.KillsAsScp > topKillsAsScp.KillsAsScp))
                    topKillsAsScp = s;

                if (s.ScpsKilled.Count != 0 &&
                    (topScpsKilled == null || s.ScpsKilled.Count > topScpsKilled.ScpsKilled.Count))
                    topScpsKilled = s;

                if (s.ScpKilledTime > 0 &&
                    (topScpKilledTime == null || s.ScpKilledTime < topScpKilledTime.ScpKilledTime))
                    topScpKilledTime = s;

                if (s.TotalKills != 0 && (topTotalKills == null || s.TotalKills > topTotalKills.TotalKills))
                    topTotalKills = s;

                if (s.EscapeTime > 0 && (topEscapeTime == null || s.EscapeTime < topEscapeTime.EscapeTime))
                    topEscapeTime = s;

                if (s.Achievement != null && (topAchievement == null ||
                                              MvpSystem.Singleton.Config.Achievements.IndexOf(s.Achievement.Value) <
                                              MvpSystem.Singleton.Config.Achievements.IndexOf(topAchievement.Achievement.Value)))
                    topAchievement = s;

                if (s.TotalDamage != 0 &&
                    (topTotalDamageDealt == null || s.TotalDamage > topTotalDamageDealt.TotalDamage))
                    topTotalDamageDealt = s;
            }

            var mvp = new[]
                {
                    topScpsKilled, topTotalKills, topKillsAsScp, topTotalDamageDealt, topEscapeTime, topAchievement,
                    topScpKilledTime
                }
                .Where(s => s != null)
                .GroupBy(s => s)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key;

            var hasMusic = false;
            string musicName = null;

            if (mvp != null)
            {
                LogManager.Debug($"MVP selection result: {mvp.Name} ({mvp.UserId})");

                if (MvpSystem.Singleton.Config.StatsSystemIntegration)
                {
                    if (TryIncrementMvpCount(mvp.UserId, out var result))
                        LogManager.Debug(result);
                    else
                        LogManager.Warn(result);
                }

                var clipFile = MvpSystem.Singleton.Config.MvpMusic.TryGetValue(mvp.UserId, out var value) ? value : null;
                var clipKey = mvp.UserId + "-" + clipFile;
                if (!string.IsNullOrWhiteSpace(clipFile) && ClipPaths.TryGetValue(clipKey, out var clipPath))
                {
                    var settingId = MvpSystem.Singleton.Config.MvpMusicSettingId;
                    if (TryPlayMvpAudio(clipPath, settingId, out var audioResult))
                    {
                        hasMusic = true;
                        musicName = Path.GetFileNameWithoutExtension(clipFile);
                        LogManager.Debug($"Playing MVP audio: {clipKey}");
                    }
                    else
                    {
                        LogManager.Warn(audioResult);
                    }
                }
            }
            else
            {
                LogManager.Debug("MVP selection result: <none>");
            }

            foreach (var p in Player.ReadyList)
            {
                var broadcast = BuildBroadcast(
                    p,
                    mvp,
                    topKillsAsScp,
                    topScpsKilled,
                    topScpKilledTime,
                    topTotalKills,
                    topEscapeTime,
                    topAchievement,
                    topTotalDamageDealt,
                    hasMusic,
                    musicName);

                p.SendBroadcast(broadcast, MvpSystem.Singleton.Config.Duration, shouldClearPrevious: true);
            }

            StorePreviousStats(topKillsAsScp, topScpsKilled, topScpKilledTime, topTotalKills, topEscapeTime,
                topAchievement, topTotalDamageDealt);
        }
        catch (Exception e)
        {
            LogManager.Error($"Error during round end processing: {e}");
        }
    }

    public static void OnPlayerAchieve(Player player, AchievementName achievement)
    {
        var cfg = MvpSystem.Singleton.Config;
        if (cfg != null && !cfg.Achievements.Contains(achievement)) return;
        if (!TryGetRoundStats(player, out var stats)) return;

        if (cfg != null && (stats.Achievement == null ||
                            cfg.Achievements.IndexOf(stats.Achievement.Value) >
                            cfg.Achievements.IndexOf(achievement)))
            stats.Achievement = achievement;
    }

    private static string BuildBroadcast(
        Player recipient,
        Stats mvp,
        Stats topKillsAsScp,
        Stats topScpsKilled,
        Stats topScpKilledTime,
        Stats topTotalKills,
        Stats topEscapeTime,
        Stats topAchievement,
        Stats topTotalDamageDealt,
        bool hasMusic,
        string musicName)
    {
        var cfg = MvpSystem.Singleton.Config;
        var language = Localization.Resolve(recipient);
        var bc = cfg.Start;

        if (mvp != null)
        {
            var mvpText = Text(cfg.MvpTitle, cfg.CnMvpTitle, language).Replace("{name}", mvp.Name);
            if (hasMusic && !string.IsNullOrWhiteSpace(musicName))
            {
                mvpText += "\n" + Text(cfg.MvpMusicLine, cfg.CnMvpMusicLine, language)
                    .Replace("{music}", musicName);
            }

            bc += mvpText + "\n";
        }

        if (topKillsAsScp != null && !string.IsNullOrEmpty(Text(cfg.MostKillsAsScp, cfg.CnMostKillsAsScp, language)))
        {
            bc += Text(cfg.MostKillsAsScp, cfg.CnMostKillsAsScp, language)
                      .Replace("{name}", topKillsAsScp.Name)
                      .Replace("{role}", Localization.RoleName(topKillsAsScp.ScpRole, language))
                      .Replace("{kills}", topKillsAsScp.KillsAsScp.ToString()) + "\n";
        }

        if (topScpsKilled != null && !(string.IsNullOrEmpty(Text(cfg.FirstToKillScp, cfg.CnFirstToKillScp, language)) &&
                                       string.IsNullOrEmpty(Text(cfg.MostScpsKilled, cfg.CnMostScpsKilled, language))))
        {
            if ((topScpsKilled.ScpsKilled.Count == 1 ||
                 string.IsNullOrEmpty(Text(cfg.MostScpsKilled, cfg.CnMostScpsKilled, language))) &&
                topScpKilledTime != null && !string.IsNullOrEmpty(Text(cfg.FirstToKillScp, cfg.CnFirstToKillScp, language)))
            {
                bc += Text(cfg.FirstToKillScp, cfg.CnFirstToKillScp, language)
                    .Replace("{name}", topScpKilledTime.Name) + "\n";
            }
            else if (!string.IsNullOrEmpty(Text(cfg.MostScpsKilled, cfg.CnMostScpsKilled, language)))
            {
                var roles = topScpsKilled.ScpsKilled.Select(scp =>
                        Text(cfg.MostScpsKilledListItem, cfg.CnMostScpsKilledListItem, language)
                            .Replace("{scp}", Localization.RoleName(scp, language)))
                    .ToList();

                bc += Text(cfg.MostScpsKilled, cfg.CnMostScpsKilled, language)
                    .Replace("{name}", topScpsKilled.Name)
                    .Replace("{scps}", string.Join(", ", roles)) + "\n";
            }
        }

        if (topTotalKills != null && !string.IsNullOrEmpty(Text(cfg.MostKillsAsHuman, cfg.CnMostKillsAsHuman, language)))
            bc += Text(cfg.MostKillsAsHuman, cfg.CnMostKillsAsHuman, language)
                .Replace("{name}", topTotalKills.Name)
                .Replace("{kills}", topTotalKills.TotalKills.ToString()) + "\n";

        if (topTotalDamageDealt != null && !string.IsNullOrEmpty(Text(cfg.MostDamageDealt, cfg.CnMostDamageDealt, language)))
            bc += Text(cfg.MostDamageDealt, cfg.CnMostDamageDealt, language)
                .Replace("{name}", topTotalDamageDealt.Name)
                .Replace("{damage}", Mathf.RoundToInt(topTotalDamageDealt.TotalDamage).ToString()) + "\n";

        if (topEscapeTime != null && !string.IsNullOrEmpty(Text(cfg.FirstToEscape, cfg.CnFirstToEscape, language)))
        {
            var ts = new TimeSpan(0, 0, Mathf.RoundToInt(topEscapeTime.EscapeTime));
            var roleColor = topEscapeTime.EscapeRole == RoleTypeId.ClassD ? "#ff731c" : "#fff287";
            var role = $"<color={roleColor}>{Localization.RoleName(topEscapeTime.EscapeRole, language)}</color>";
            bc += Text(cfg.FirstToEscape, cfg.CnFirstToEscape, language)
                .Replace("{name}", topEscapeTime.Name)
                .Replace("{time}", ts.Minutes + ":" + ts.Seconds.ToString("D2"))
                .Replace("{role}", role) + "\n";
        }

        if (topAchievement != null && !string.IsNullOrEmpty(Text(cfg.BestAchievement, cfg.CnBestAchievement, language)))
            bc += Text(cfg.BestAchievement, cfg.CnBestAchievement, language)
                .Replace("{name}", topAchievement.Name)
                .Replace("{achievement}", Localization.AchievementName(topAchievement.Achievement.Value, language))
                .Replace("{description}",
                    Localization.AchievementDescription(topAchievement.Achievement.Value, language));

        return bc + cfg.End;
    }

    private static string Text(string english, string chinese, MvpLanguage language)
    {
        return Localization.Select(english, chinese, language);
    }

    private static void StorePreviousStats(
        Stats topKillsAsScp,
        Stats topScpsKilled,
        Stats topScpKilledTime,
        Stats topTotalKills,
        Stats topEscapeTime,
        Stats topAchievement,
        Stats topTotalDamageDealt)
    {
        PreviousStats.Clear();
        if (topKillsAsScp != null) PreviousStats[Stat.MostKillsAsScp] = topKillsAsScp;

        if (topScpsKilled != null)
            PreviousStats[topScpsKilled.ScpsKilled.Count == 1 && topScpKilledTime != null
                ? Stat.FirstToKillScp
                : Stat.MostScpsKilled] = topScpsKilled.ScpsKilled.Count == 1 && topScpKilledTime != null
                ? topScpKilledTime
                : topScpsKilled;

        if (topTotalKills != null) PreviousStats[Stat.MostKillsAsHuman] = topTotalKills;
        if (topEscapeTime != null) PreviousStats[Stat.FirstToEscape] = topEscapeTime;
        if (topAchievement != null) PreviousStats[Stat.BestAchievement] = topAchievement;
        if (topTotalDamageDealt != null) PreviousStats[Stat.MostDamageDealt] = topTotalDamageDealt;
    }

    private static bool TryGetRoundStats(Player player, out Stats stats)
    {
        stats = null;
        if (!IsTrackable(player)) return false;

        if (PlayerStats.TryGetValue(player.PlayerId, out stats)) return true;

        stats = new Stats(player);
        PlayerStats[player.PlayerId] = stats;
        return true;
    }

    private static bool TryIncrementMvpCount(string userId, out string result)
    {
        result = "StatsSystem integration skipped.";
        if (string.IsNullOrWhiteSpace(userId))
        {
            result = "StatsSystem integration skipped: MVP user id is empty.";
            return false;
        }

        var assembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => string.Equals(a.GetName().Name, "StatsSystem", StringComparison.OrdinalIgnoreCase));
        if (assembly == null)
        {
            result = "StatsSystem plugin assembly not found. Cannot increment MVP count.";
            return false;
        }

        try
        {
            var pluginType = assembly.GetType("StatsSystem.StatsSystemPlugin");
            var provider = pluginType?.GetProperty("Stats", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            if (provider == null)
            {
                result = "StatsSystem provider is not available yet. Cannot increment MVP count.";
                return false;
            }

            var method = provider.GetType()
                .GetMethod("IncrementCounter", new[] { typeof(string), typeof(string), typeof(long), typeof(string) });
            if (method == null)
            {
                result = "StatsSystem provider does not expose IncrementCounter(string, string, long, string).";
                return false;
            }

            method.Invoke(provider, new object[] { userId, MvpStatKey, 1L, null });
            result = $"StatsSystem MVP counter incremented for {userId}.";
            return true;
        }
        catch (Exception ex)
        {
            result = $"StatsSystem MVP counter increment failed: {ex.Message}";
            return false;
        }
    }

    private static bool TryPlayMvpAudio(string clipPath, int settingId, out string result)
    {
        result = "MVP audio playback skipped.";
        var assembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => string.Equals(a.GetName().Name, "SecretLabNAudio.Core", StringComparison.OrdinalIgnoreCase));
        if (assembly == null)
        {
            result = "SecretLabNAudio.Core is not loaded. MVP music was skipped.";
            return false;
        }

        try
        {
            var settingsType = assembly.GetType("SecretLabNAudio.Core.SpeakerSettings");
            var poolType = assembly.GetType("SecretLabNAudio.Core.Pools.AudioPlayerPool");
            var extensionsType = assembly.GetType("SecretLabNAudio.Core.Extensions.AudioPlayerExtensions");
            if (settingsType == null || poolType == null || extensionsType == null)
            {
                result = "SecretLabNAudio.Core loaded, but expected audio API types were not found.";
                return false;
            }

            var settings = settingsType.GetProperty("GloballyAudible", BindingFlags.Public | BindingFlags.Static)
                ?.GetValue(null);
            if (settings == null)
            {
                result = "SecretLabNAudio.Core SpeakerSettings.GloballyAudible was not found.";
                return false;
            }

            var rent = poolType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .FirstOrDefault(method =>
                {
                    if (method.Name != "Rent") return false;
                    var parameters = method.GetParameters();
                    return parameters.Length == 4 && parameters[0].ParameterType == settingsType;
                });
            if (rent == null)
            {
                result = "SecretLabNAudio.Core AudioPlayerPool.Rent(SpeakerSettings, ...) was not found.";
                return false;
            }

            var player = rent.Invoke(null, new object[] { settings, null, default(Vector3), true });
            if (player == null)
            {
                result = "SecretLabNAudio.Core returned no audio player.";
                return false;
            }

            InvokeAudioExtension(
                extensionsType,
                "WithFilteredSendEngine",
                player,
                new Predicate<Player>(p =>
                    ServerSpecificSettingsSync.GetSettingOfUser<SSTwoButtonsSetting>(p.ReferenceHub, settingId)
                        ?.SyncIsA ?? false));
            InvokeAudioExtension(extensionsType, "UseFile", player, clipPath, false, 1f);
            InvokeAudioExtension(extensionsType, "DestroyOnEnd", player);
            InvokeAudioExtension(extensionsType, "PoolOnEnd", player);

            result = "MVP audio playback started.";
            return true;
        }
        catch (Exception ex)
        {
            result = $"MVP audio playback failed: {ex.GetBaseException().Message}";
            return false;
        }
    }

    private static void InvokeAudioExtension(Type extensionsType, string methodName, object target, params object[] args)
    {
        var allArgs = new object[args.Length + 1];
        allArgs[0] = target;
        Array.Copy(args, 0, allArgs, 1, args.Length);

        var method = extensionsType.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(candidate =>
                candidate.Name == methodName && ParametersMatch(candidate.GetParameters(), allArgs));
        if (method == null)
            throw new MissingMethodException(extensionsType.FullName, methodName);

        method.Invoke(null, allArgs);
    }

    private static bool ParametersMatch(ParameterInfo[] parameters, object[] args)
    {
        if (parameters.Length != args.Length) return false;
        for (var i = 0; i < parameters.Length; i++)
        {
            if (args[i] == null)
            {
                if (parameters[i].ParameterType.IsValueType) return false;
                continue;
            }

            if (!parameters[i].ParameterType.IsInstanceOfType(args[i])) return false;
        }

        return true;
    }

    private static Player TryGetPocketDimensionAttacker(Player victim, DamageHandlerBase damageHandler)
    {
        if (!IsTrackable(victim) || !IsPocketDimensionDeath(damageHandler) ||
            !PocketDimensionAttackers.TryGetValue(victim.UserId, out var attackerUserId))
        {
            return null;
        }

        var attacker = Player.Get(attackerUserId);
        return IsTrackable(attacker) ? attacker : null;
    }

    private static void ClearPocketDimension(Player player)
    {
        if (IsTrackable(player))
            PocketDimensionAttackers.Remove(player.UserId);
    }

    private static bool IsTrackable(Player player)
    {
        return player != null &&
               !string.IsNullOrWhiteSpace(player.UserId) &&
               (!player.IsDummy || MvpSystem.Singleton?.Config?.TreatDummiesAsRealPlayersForTesting == true);
    }

    private static bool IsPocketDimensionDeath(DamageHandlerBase damageHandler)
    {
        return damageHandler?.ServerLogsText?.IndexOf("Pocket Dimension", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private class Stats(Player player)
    {
        public readonly List<RoleTypeId> ScpsKilled = [];
        public readonly string UserId = player.UserId;
        public AchievementName? Achievement;
        public RoleTypeId EscapeRole;
        public float EscapeTime = -1;
        public int KillsAsScp;
        public string Name = player.Nickname;
        public float ScpKilledTime = -1;
        public RoleTypeId ScpRole = RoleTypeId.None;
        public float TotalDamage;
        public int TotalKills;
    }

    private enum Stat
    {
        MostKillsAsScp,
        MostDamageDealt,
        FirstToKillScp,
        MostScpsKilled,
        MostKillsAsHuman,
        FirstToEscape,
        BestAchievement
    }
}

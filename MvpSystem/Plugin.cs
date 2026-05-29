using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.Scp106Events;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Loader.Features.Paths;
using LabApi.Loader.Features.Plugins;
using MvpSystem.ApiFeatures;
using SimpleHints.Api;
using UserSettings.ServerSpecific;

namespace MvpSystem;

public class MvpSystem : Plugin<Config>
{
    public string githubRepo = "MedveMarci/MvpSystem";
    public override string Name => "MvpSystem";
    public override string Description => "A plugin to track and reward MVP players each round.";
    public override string Author => "MedveMarci";
    public override Version Version { get; } = new(1, 1, 3);
    public override Version RequiredApiVersion => new(LabApiProperties.CompiledVersion);
    public override LabApi.Loader.Features.Plugins.Enums.LoadPriority Priority => LabApi.Loader.Features.Plugins.Enums.LoadPriority.Low;
    internal static MvpSystem Singleton { get; private set; }

    public override void Enable()
    {
        Singleton = this;
        LogManager.Info($"SimpleHints dependency ready={SimpleHintsApi.IsReady}.");
        if (!Directory.Exists(Path.Combine(PathManager.Configs.FullName, "MvpMusic")))
        {
            LogManager.Info("MvpMusic directory does not exist. Creating...");
            Directory.CreateDirectory(Path.Combine(PathManager.Configs.FullName, "MvpMusic"));
        }

        RegisterServerSpecificSettings();
        PlayerEvents.Joined += EventHandler.OnPlayerJoined;
        PlayerEvents.ReceivedAchievement += EventHandler.OnPlayerReceivedAchievement;
        ServerEvents.WaitingForPlayers += EventHandler.OnWaitingForPlayers;
        ServerEvents.RoundStarted += EventHandler.OnRoundStart;
        PlayerEvents.Dying += EventHandler.OnPlayerDying;
        PlayerEvents.Death += EventHandler.OnPlayerDeath;
        PlayerEvents.LeftPocketDimension += EventHandler.OnPlayerLeftPocketDimension;
        Scp106Events.TeleportedPlayer += EventHandler.OnScp106TeleportedPlayer;
        PlayerEvents.Escaping += EventHandler.OnPlayerEscaping;
        ServerEvents.RoundEnded += EventHandler.OnRoundEnded;
        ServerEvents.RoundRestarted += EventHandler.OnRoundRestarted;
        PlayerEvents.Hurt += EventHandler.OnPlayerHurt;
    }

    public override void Disable()
    {
        UnregisterServerSpecificSettings();
        PlayerEvents.Joined -= EventHandler.OnPlayerJoined;
        PlayerEvents.ReceivedAchievement -= EventHandler.OnPlayerReceivedAchievement;
        ServerEvents.WaitingForPlayers -= EventHandler.OnWaitingForPlayers;
        ServerEvents.RoundStarted -= EventHandler.OnRoundStart;
        PlayerEvents.Dying -= EventHandler.OnPlayerDying;
        PlayerEvents.Death -= EventHandler.OnPlayerDeath;
        PlayerEvents.LeftPocketDimension -= EventHandler.OnPlayerLeftPocketDimension;
        Scp106Events.TeleportedPlayer -= EventHandler.OnScp106TeleportedPlayer;
        PlayerEvents.Escaping -= EventHandler.OnPlayerEscaping;
        ServerEvents.RoundEnded -= EventHandler.OnRoundEnded;
        ServerEvents.RoundRestarted -= EventHandler.OnRoundRestarted;
        PlayerEvents.Hurt -= EventHandler.OnPlayerHurt;
        Singleton = null;
    }

    private void RegisterServerSpecificSettings()
    {
        var language = Localization.Resolve();
        var label = Localization.Select(Config.MvpMusicSettingLabel, Config.CnMvpMusicSettingLabel, language);
        var on = Localization.Select(Config.MvpMusicSettingOn, Config.CnMvpMusicSettingOn, language);
        var off = Localization.Select(Config.MvpMusicSettingOff, Config.CnMvpMusicSettingOff, language);
        var description = Localization.Select(Config.MvpMusicSettingDescription, Config.CnMvpMusicSettingDescription, language);

        var existing = ServerSpecificSettingsSync.DefinedSettings ?? Array.Empty<ServerSpecificSettingBase>();
        var settings = new List<ServerSpecificSettingBase>(
            existing.Where(setting => setting is not SSTwoButtonsSetting button ||
                                      button.SettingId != Config.MvpMusicSettingId));
        settings.Add(new SSTwoButtonsSetting(Config.MvpMusicSettingId, label, on, off, false, description));

        ServerSpecificSettingsSync.DefinedSettings = settings.ToArray();
        ServerSpecificSettingsSync.SendToAll();
    }

    private void UnregisterServerSpecificSettings()
    {
        var existing = ServerSpecificSettingsSync.DefinedSettings;
        if (existing == null || existing.Length == 0) return;

        ServerSpecificSettingsSync.DefinedSettings = existing
            .Where(setting => setting is not SSTwoButtonsSetting button ||
                              button.SettingId != Config.MvpMusicSettingId)
            .ToArray();
        ServerSpecificSettingsSync.SendToAll();
    }
}

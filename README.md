# MvpSystem ![Downloads](https://img.shields.io/github/downloads/MedveMarci/MvpSystem/total) <a href="https://github.com/KenleyundLeon/DeltaPatch"><img src="https://image2url.com/images/1759565889245-ff2e02c2-1f19-4f72-bc06-43a3b77fb4bd.png"></a>

Language: [English](#features) | [中文](#中文)

An SCP: Secret Laboratory LabApi plugin which shows some statistics about the round and selects an MVP at the end of the round.

# Features

- Fully customizable in the config.
- You can add MVP music for specific players using [SecretLabNAudio](https://github.com/Axwabo/SecretLabNAudio). If they are the MVP the music will be played.
  - You need:
  -  Format .ogg or .mp3
  -  Channels: 1 ( MONO )
  -  Freq: 48Khz
- Option for muting the music. So you will not hear it. (Server-Specific Setting)
- Compatible with [StatsSystem](https://github.com/MedveMarci/StatsSystem/releases/latest).
  - If the StatsSystemIntegration is true in the config and the plugin is present, it will count the MVPs.
- English/Chinese round-end broadcast text. `language: ""` falls back to Chinese when client language is unavailable; use `en` or `cn` to force one language.
- SecretLabNAudio is optional at compile time. If `SecretLabNAudio.Core` is loaded, MVP music plays for users who keep the Server-Specific Setting enabled.
- `treat_dummies_as_real_players_for_testing` can be enabled on local test servers so LabAPI dummies participate in MVP scoring. Keep it disabled in production.

# Installation
- Install [SecretLabNAudio-v2.0.0-beta2](https://github.com/Axwabo/SecretLabNAudio/releases/tag/v2.0.0-beta2).
  - For installation check this [README.md](https://github.com/Axwabo/SecretLabNAudio/blob/ffmpeg/README.md).
- Download `MvpSystem.dll` and `dependencies.zip`.
- Move `MvpSystem.dll` to => /SCP Secret Laboratory/LabApi/plugins/global/
- Move `dependencies.zip` to => /SCP Secret Laboratory/LabApi/dependencies/global/

# For Support
<div align="left">
<a href='https://discord.gg/KmpA8cfaSA'><img src='https://www.allkpop.com/upload/2021/01/content/262046/1611711962-discord-button.png' height="100"></a>
</div>

# Credits

* Original plugin made by TheRiptide

# 中文

`MvpSystem` 是 LabAPI `net48` 回合 MVP 插件，会在回合结束时统计本局表现并显示 MVP。它已经移除 Harmony 成就补丁，改用 LabAPI 成就事件。

## 功能

- 回合结束显示本局 MVP、SCP 击杀、人类击杀、伤害、逃脱、成就等信息。
- 支持英文/中文广播文本；`language: ""` 在无法读取客户端语言时回退中文，`"en"`/`"cn"` 可强制语言。
- 支持按玩家配置 MVP 音乐文件，文件放在 LabAPI 配置目录的 `MvpMusic` 文件夹。
- Server-Specific Settings 提供每名玩家的 MVP 音乐开关，默认开启。
- 如果 `StatsSystemIntegration` 为 `true` 且 `StatsSystem` 已加载，会累计写入 `MVPs` 统计。
- 本地测试服务器可开启 `treat_dummies_as_real_players_for_testing`，让 LabAPI 测试假人参与 MVP 计分。生产服务器保持关闭。

## 已知冲突

本插件只注册一个 Server-Specific Setting ID：`mvp_music_setting_id`。它合并现有设置并只移除自己的设置项。MVP 音乐依赖运行时已加载的 `SecretLabNAudio.Core`，未加载时只跳过音乐，不影响 MVP 广播。

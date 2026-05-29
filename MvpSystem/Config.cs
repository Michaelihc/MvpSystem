using System.Collections.Generic;
using System.ComponentModel;
using Achievements;

namespace MvpSystem;

public class Config
{
    [Description("Enable debug logs")] public bool Debug { get; set; } = false;

    [Description("Testing only: treat LabAPI dummy players as real players for MVP scoring. Keep false on production servers.")]
    public bool TreatDummiesAsRealPlayersForTesting { get; set; } = false;

    [Description("Visible language: \"\" matches client language when the server exposes it and falls back to Chinese, \"cn\" forces Chinese, \"en\" forces English.")]
    public string Language { get; set; } = "";

    [Description("Server-Specific Settings id used by the per-player MVP music toggle.")]
    public int MvpMusicSettingId { get; set; } = 300;

    public string MvpMusicSettingLabel { get; set; } = "MVP Music";
    public string MvpMusicSettingDescription { get; set; } = "Enable or disable custom MVP music.";
    public string MvpMusicSettingOn { get; set; } = "On";
    public string MvpMusicSettingOff { get; set; } = "Off";
    public string CnMvpMusicSettingLabel { get; set; } = "MVP 音乐";
    public string CnMvpMusicSettingDescription { get; set; } = "开启或关闭自定义 MVP 音乐。";
    public string CnMvpMusicSettingOn { get; set; } = "开启";
    public string CnMvpMusicSettingOff { get; set; } = "关闭";

    [Description(
        "MVP music to be played with steamid as key and music file name as value, make sure the files are in Mvp/Music folder")]
    public Dictionary<string, string> MvpMusic { get; set; } = new()
    {
        { "steamid", "name.ogg" },
        { "steamid2", "name.ogg" }
    };

    [Description("If the StatsSystem plugin is present, it will count it if this is true")]
    public bool StatsSystemIntegration { get; set; } = true;

    [Description("Duration of broadcast, might need to be increased if round end time set in config is longer")]
    public ushort Duration { get; set; } = 30;

    [Description("Set text format shared between stats with tags and display text you want to appear at the top")]
    public string Start { get; set; } = "<size=31><line-height=0.9em>";

    [Description("Format used for MVP title")]
    public string MvpTitle { get; set; } = "<color=#78e2ff><b>{name}</b></color> is the MVP!";
    public string CnMvpTitle { get; set; } = "<color=#78e2ff><b>{name}</b></color> 是本回合 MVP！";
    public string MvpMusicLine { get; set; } = "Music: <b>{music}</b>";
    public string CnMvpMusicLine { get; set; } = "音乐：<b>{music}</b>";

    [Description("Format used for each stat, if set to no text/empty the stat will not be displayed")]
    public string MostKillsAsScp { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> had the most kills as <color=#ff0000><b>{role}</b></color> with <color=#45ff7a><b>{kills}</b></color> kills";
    public string CnMostKillsAsScp { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> 使用 <color=#ff0000><b>{role}</b></color> 击杀最多，共 <color=#45ff7a><b>{kills}</b></color> 次";

    public string FirstToKillScp { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> was the first to kill a <color=#ff0000><b>SCP</b></color>";
    public string CnFirstToKillScp { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> 是第一个击杀 <color=#ff0000><b>SCP</b></color> 的玩家";

    [Description("Replaces first_to_kill_scp if player has more than one kill")]
    public string MostScpsKilled { get; set; } = "<color=#78e2ff><b>{name}</b></color> killed {scps}";
    public string CnMostScpsKilled { get; set; } = "<color=#78e2ff><b>{name}</b></color> 击杀了 {scps}";

    public string MostScpsKilledListItem { get; set; } = "<color=#ff0000><b>{scp}</b></color>";
    public string CnMostScpsKilledListItem { get; set; } = "<color=#ff0000><b>{scp}</b></color>";

    public string MostKillsAsHuman { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> had the most kills as a human with <color=#45ff7a><b>{kills}</b></color> kills";
    public string CnMostKillsAsHuman { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> 作为人类阵营击杀最多，共 <color=#45ff7a><b>{kills}</b></color> 次";

    public string FirstToEscape { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> was the first to escape in <color=#45ff7a><b>{time}</b></color> as a <b>{role}</b>";
    public string CnFirstToEscape { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> 是第一个逃脱的玩家，用时 <color=#45ff7a><b>{time}</b></color>，身份为 <b>{role}</b>";

    public string BestAchievement { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> achieved <color=#45ff7a><b>{achievement}</b></color> - {description}";
    public string CnBestAchievement { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> 获得成就 <color=#45ff7a><b>{achievement}</b></color> - {description}";

    public string MostDamageDealt { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> dealt the most damage with <color=#45ff7a><b>{damage}</b></color> damage";
    public string CnMostDamageDealt { get; set; } =
        "<color=#78e2ff><b>{name}</b></color> 造成伤害最高，共 <color=#45ff7a><b>{damage}</b></color> 点";

    [Description("Close out tags from the Start and display text you want to appear at the bottom")]
    public string End { get; set; } = "</line-height></size>";

    [Description(
        "Achievements to be tracked during the round. Order of achievements determine priority, ones closer to the top override lower ones. contains all valid achievements by default(christmas, halloween and They Are Just Resources... are missing due to techinal reasons)")]
    public List<AchievementName> Achievements { get; set; } =
    [
        AchievementName.BePoliteBeEfficient,
        AchievementName.ChangeInCommand,
        AchievementName.Overcurrent,
        AchievementName.Escape207,
        AchievementName.TurnThemAll,
        AchievementName.AccessGranted,
        AchievementName.CrisisAverted,
        AchievementName.DidntEvenFeelThat,
        AchievementName.MicrowaveMeal,
        AchievementName.EscapeArtist,
        AchievementName.Pacified,
        AchievementName.IllPassThanks,
        AchievementName.ForScience,
        AchievementName.FireInTheHole,
        AchievementName.ItsAlwaysLeft,
        AchievementName.SecureContainProtect,
        AchievementName.IsThisThingOn,
        AchievementName.WalkItOff,
        AchievementName.Friendship,
        AchievementName.HeWillBeBack,
        AchievementName.ExecutiveAccess,
        AchievementName.AnomalouslyEfficient,
        AchievementName.MelancholyOfDecay,
        AchievementName.ThatCanBeUseful,
        AchievementName.TMinus,
        AchievementName.ProceedWithCaution,
        AchievementName.DontBlink,
        AchievementName.DeltaCommand,
        AchievementName.LightsOut
    ];

    public Dictionary<AchievementName, string> AchievementDescriptions { get; set; } = new()
    {
        { AchievementName.LightsOut, "Respawned as Nine-Tailed Fox" },
        { AchievementName.DeltaCommand, "Respawned as Chaos Insurgency" },
        { AchievementName.DontBlink, "Successfully evaded <color=#ff0000>SCP-173</color>" },
        {
            AchievementName.ProceedWithCaution,
            "Successfully passed through a Tesla gate that <color=#ff0000>SCP-079</color> was watching"
        },
        { AchievementName.TMinus, "Survived a successful Alpha Warhead Detonation" },
        { AchievementName.ThatCanBeUseful, "Find any gun as a <color=#FF8000>Class-D</color>" },
        {
            AchievementName.MelancholyOfDecay,
            "Captured a player within five seconds of emerging from the ground as <color=#ff0000>SCP-106</color>"
        },
        {
            AchievementName.AnomalouslyEfficient,
            "Killed a player in the first minute of the game as an <color=#ff0000>SCP</color>"
        },
        { AchievementName.ExecutiveAccess, "Obtained a max-level keycard" },
        { AchievementName.HeWillBeBack, "Successfully escaped from the Pocket Dimension" },
        {
            AchievementName.Friendship,
            "As a <color=#FFFF7C>Scientist</color>, successfully upgraded their keycard alongside <color=#FF8000>Class-D's</color>"
        },
        { AchievementName.WalkItOff, "Survived a fall with less than half of their health remaining" },
        { AchievementName.IsThisThingOn, "Broadcasted a 'helpful' message via the Intercom" },
        { AchievementName.SecureContainProtect, "killed the final <color=#ff0000>SCP</color> in the round as a MTF" },
        { AchievementName.ItsAlwaysLeft, "Escaped as <color=#FF8000>Class-D</color> personnel" },
        { AchievementName.FireInTheHole, "Killed an enemy using a grenade" },
        { AchievementName.ForScience, "Escaped as a <color=#FFFF7C>Scientist</color>" },
        {
            AchievementName.IllPassThanks,
            "Killed someone who was actively using the Micro H.I.D as an <color=#ff0000>SCP</color>"
        },
        { AchievementName.Pacified, "Killed <color=#ff0000>SCP-096</color> while it was entering its rage" },
        { AchievementName.EscapeArtist, "Was the first to escape the Facility" },
        { AchievementName.MicrowaveMeal, "Killed an <color=#ff0000>SCP</color> with the Micro H.I.D" },
        { AchievementName.DidntEvenFeelThat, "Used adrenaline to survive a hit that would otherwise killed them" },
        { AchievementName.CrisisAverted, "Used SCP-500 when they were about to die" },
        {
            AchievementName.AccessGranted,
            "Killed a <color=#FFFF7C>Scientist</color> holding a keycard as a <color=#FF8000>Class-D</color>"
        },
        { AchievementName.TurnThemAll, "Cured ten people as <color=#ff0000>SCP-049</color>" },
        { AchievementName.Escape207, "Escaped while under the effects of SCP-207" },
        { AchievementName.SomethingDoneRight, "Killed an SCP as a <color=#FFFF7C>Scientist</color>" },
        {
            AchievementName.PropertyOfChaos,
            "Escaped with more than two SCP objects, as a <color=#FF8000>Class-D</color>"
        },
        { AchievementName.ThatWasClose, "Canceled the Alpha Warhead detonation in the last 15 seconds" },
        { AchievementName.Overcurrent, "Tried to recharge the Micro H.I.D" },
        { AchievementName.ChangeInCommand, "Disarmed an MTF operative" },
        { AchievementName.BePoliteBeEfficient, "Killed five enemies in less than 30 seconds" }
    };

    public Dictionary<AchievementName, string> AchievementNames { get; set; } = new()
    {
        { AchievementName.LightsOut, "Lights Out" },
        { AchievementName.DeltaCommand, "We of Delta Command..." },
        { AchievementName.DontBlink, "Don’t Blink" },
        { AchievementName.ProceedWithCaution, "Proceed With Caution" },
        { AchievementName.TMinus, "T-Minus 90 seconds..." },
        { AchievementName.ThatCanBeUseful, "... You Thinking What I'm Thinking?" },
        { AchievementName.MelancholyOfDecay, "Melancholy of Decay" },
        { AchievementName.AnomalouslyEfficient, "Anomalously Efficient" },
        { AchievementName.ExecutiveAccess, "Executive Access" },
        { AchievementName.HeWillBeBack, "He’ll Be Back..." },
        { AchievementName.Friendship, "Friendship" },
        { AchievementName.WalkItOff, "Walk It Off" },
        { AchievementName.IsThisThingOn, "Is This Thing On?" },
        { AchievementName.SecureContainProtect, "Secure. Contain. Protect." },
        { AchievementName.ItsAlwaysLeft, "It's Always Left, Brothers!" },
        { AchievementName.FireInTheHole, "Fire In The Hole!" },
        { AchievementName.ForScience, "For Science!" },
        { AchievementName.IllPassThanks, "I'll Pass, Thanks" },
        { AchievementName.Pacified, "Pacified" },
        { AchievementName.EscapeArtist, "Escape Artist" },
        { AchievementName.MicrowaveMeal, "Microwave Meal" },
        { AchievementName.DidntEvenFeelThat, "Ha! I didn't even feel that!" },
        { AchievementName.CrisisAverted, "Crisis Averted" },
        { AchievementName.AccessGranted, "Access Granted" },
        { AchievementName.TurnThemAll, "My Cure Is Most Effective..." },
        { AchievementName.Escape207, "High on the Wings of Caffeine" },
        { AchievementName.SomethingDoneRight, "If you want something done right..." },
        { AchievementName.PropertyOfChaos, "Property of the Chaos Insurgency" },
        { AchievementName.ThatWasClose, "That was... close." },
        { AchievementName.Overcurrent, "Overcurrent" },
        { AchievementName.ChangeInCommand, "Change in Command" },
        { AchievementName.BePoliteBeEfficient, "Be Polite. Be Efficient." }
    };

    public Dictionary<AchievementName, string> CnAchievementDescriptions { get; set; } = new()
    {
        { AchievementName.LightsOut, "以九尾狐身份重生" },
        { AchievementName.DeltaCommand, "以混沌分裂者身份重生" },
        { AchievementName.DontBlink, "成功躲过 <color=#ff0000>SCP-173</color>" },
        { AchievementName.ProceedWithCaution, "成功通过 <color=#ff0000>SCP-079</color> 正在监控的特斯拉门" },
        { AchievementName.TMinus, "在 Alpha 核弹成功引爆后存活" },
        { AchievementName.ThatCanBeUseful, "作为 <color=#FF8000>D 级人员</color>找到任意枪械" },
        { AchievementName.MelancholyOfDecay, "作为 <color=#ff0000>SCP-106</color> 从地下出现后五秒内抓住一名玩家" },
        { AchievementName.AnomalouslyEfficient, "作为 <color=#ff0000>SCP</color> 在回合开始一分钟内击杀一名玩家" },
        { AchievementName.ExecutiveAccess, "获得最高等级钥匙卡" },
        { AchievementName.HeWillBeBack, "成功逃离口袋空间" },
        { AchievementName.Friendship, "作为 <color=#FFFF7C>科学家</color>，与 <color=#FF8000>D 级人员</color> 一起升级钥匙卡" },
        { AchievementName.WalkItOff, "从坠落中幸存且剩余生命值低于一半" },
        { AchievementName.IsThisThingOn, "通过广播室发出了一条“有用”的消息" },
        { AchievementName.SecureContainProtect, "作为 MTF 击杀本回合最后一名 <color=#ff0000>SCP</color>" },
        { AchievementName.ItsAlwaysLeft, "作为 <color=#FF8000>D 级人员</color> 成功逃脱" },
        { AchievementName.FireInTheHole, "使用手雷击杀敌人" },
        { AchievementName.ForScience, "作为 <color=#FFFF7C>科学家</color> 成功逃脱" },
        { AchievementName.IllPassThanks, "作为 <color=#ff0000>SCP</color> 击杀正在使用 Micro H.I.D 的玩家" },
        { AchievementName.Pacified, "在 <color=#ff0000>SCP-096</color> 进入狂暴时击杀它" },
        { AchievementName.EscapeArtist, "成为第一个逃离设施的人" },
        { AchievementName.MicrowaveMeal, "使用 Micro H.I.D 击杀一名 <color=#ff0000>SCP</color>" },
        { AchievementName.DidntEvenFeelThat, "使用肾上腺素扛下本会致命的一击" },
        { AchievementName.CrisisAverted, "在即将死亡时使用 SCP-500" },
        { AchievementName.AccessGranted, "作为 <color=#FF8000>D 级人员</color> 击杀一名持有钥匙卡的 <color=#FFFF7C>科学家</color>" },
        { AchievementName.TurnThemAll, "作为 <color=#ff0000>SCP-049</color> 治愈十名玩家" },
        { AchievementName.Escape207, "在 SCP-207 效果下逃脱" },
        { AchievementName.SomethingDoneRight, "作为 <color=#FFFF7C>科学家</color> 击杀一名 SCP" },
        { AchievementName.PropertyOfChaos, "作为 <color=#FF8000>D 级人员</color> 携带超过两个 SCP 物品逃脱" },
        { AchievementName.ThatWasClose, "在最后 15 秒内取消 Alpha 核弹引爆" },
        { AchievementName.Overcurrent, "尝试给 Micro H.I.D 充电" },
        { AchievementName.ChangeInCommand, "缴械一名 MTF 队员" },
        { AchievementName.BePoliteBeEfficient, "在 30 秒内击杀五名敌人" }
    };

    public Dictionary<AchievementName, string> CnAchievementNames { get; set; } = new()
    {
        { AchievementName.LightsOut, "灯火熄灭" },
        { AchievementName.DeltaCommand, "我们隶属 Delta Command..." },
        { AchievementName.DontBlink, "别眨眼" },
        { AchievementName.ProceedWithCaution, "谨慎前进" },
        { AchievementName.TMinus, "T-90 秒..." },
        { AchievementName.ThatCanBeUseful, "你也想到那个了吗？" },
        { AchievementName.MelancholyOfDecay, "腐朽的忧郁" },
        { AchievementName.AnomalouslyEfficient, "异常高效" },
        { AchievementName.ExecutiveAccess, "执行权限" },
        { AchievementName.HeWillBeBack, "它还会回来..." },
        { AchievementName.Friendship, "友谊" },
        { AchievementName.WalkItOff, "走两步就好" },
        { AchievementName.IsThisThingOn, "这东西开着吗？" },
        { AchievementName.SecureContainProtect, "控制。收容。保护。" },
        { AchievementName.ItsAlwaysLeft, "永远向左，兄弟们！" },
        { AchievementName.FireInTheHole, "手雷！" },
        { AchievementName.ForScience, "为了科学！" },
        { AchievementName.IllPassThanks, "不了，谢谢" },
        { AchievementName.Pacified, "已安抚" },
        { AchievementName.EscapeArtist, "逃脱大师" },
        { AchievementName.MicrowaveMeal, "微波餐" },
        { AchievementName.DidntEvenFeelThat, "哈！我都没感觉到！" },
        { AchievementName.CrisisAverted, "危机解除" },
        { AchievementName.AccessGranted, "访问已授权" },
        { AchievementName.TurnThemAll, "我的疗法最有效..." },
        { AchievementName.Escape207, "乘着咖啡因的翅膀" },
        { AchievementName.SomethingDoneRight, "想做好事就得亲自动手..." },
        { AchievementName.PropertyOfChaos, "混沌分裂者财产" },
        { AchievementName.ThatWasClose, "真是...险啊。" },
        { AchievementName.Overcurrent, "过载" },
        { AchievementName.ChangeInCommand, "指挥权变更" },
        { AchievementName.BePoliteBeEfficient, "礼貌。高效。" }
    };
}

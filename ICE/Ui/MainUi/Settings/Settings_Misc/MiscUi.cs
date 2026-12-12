using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using ICE.Utilities.ImGuiTools;
using static ICE.ConfigFiles.Config;

namespace ICE.Ui.MainUi.Settings.Settings_Misc;

public static partial class SettingsUi
{
    private const string AutoUseCategory = "自动使用";
    private const string PostMissionCategory = "任务后设置";
    private const string RecordCategory = "记录设置";
    private const string PostCommandsCategory = "任务后命令";
    private const string FunCategory = "开发者收藏";
    private const string NotificationCategory = "停止通知（Notification Master）";

    #region Auto Use

    private static readonly SettingEntry AutoUse_RemoveStellar = new()
    {
        Label = "自动移除贡献之星状态",
        Category = AutoUseCategory,
        Keywords = new[] { "Stellar", "Status", "Remove", "Star Contributor", "Glow", "Buff", "贡献者", "发光", "光效", "增益" },
        Draw = () =>
        {
            var removeStellar = C.RemoveStellarStatus;
            if (ImGui.Checkbox("自动移除贡献之星状态", ref removeStellar))
            {
                C.RemoveStellarStatus = removeStellar;
                C.Save();
            }

            ImGui.SameLine();
            ImGuiEx.IconWithTooltip(FontAwesomeIcon.InfoCircle,
                "自动移除贡献排名靠前时获得的发光效果。\n" +
                "重新进入区域时，该状态会恢复。");
        }
    };

    private static readonly SettingEntry AutoUse_StartOnMoon = new()
    {
        Label = "进入宇宙探索区域时自动启动",
        Category = AutoUseCategory,
        Keywords = new[] { "Auto", "Start", "Enter", "Moon", "Cosmic Exploration", "Zone", "星球", "月球", "自动登录" },
        Draw = () =>
        {
            var startOnMoon = C.StartUponEnterMoon;
            if (ImGui.Checkbox("进入宇宙探索区域时自动启动", ref startOnMoon))
            {
                C.StartUponEnterMoon = startOnMoon;
                C.Save();
            }

            ImGui.SameLine();
            ImGuiEx.IconWithTooltip(FontAwesomeIcon.QuestionCircle,
                "进入宇宙探索区域后，请确保当前职业为采集或制作职业。\n" +
                "角色可以操作时，ICE 会自动启动，效果与点击“开始”相同。\n" +
                "可配合自动登录工具使用。\n" +
                "每次进入区域只触发一次。");
        }
    };

    #endregion

    #region Post Mission Settings

    private static readonly SettingEntry Post_GoldRemover = new()
    {
        Label = "金牌完成后移除任务",
        Category = PostMissionCategory,
        Keywords = new[] { "Remove", "Mission", "Gold", "Completion", "A Rank", "Keep", "保留 A 级及以下任务", "A级", "禁用" },
        Draw = () =>
        {
            var removeGold = C.RemoveAfterGold;
            if (ImGui.Checkbox("金牌完成后移除任务", ref removeGold))
            {
                C.RemoveAfterGold = removeGold;
                C.Save();
            }

            using (ImRaii.Disabled(!removeGold))
            {
                var keepARanks = C.KeepARanks;
                if (ImGui.Checkbox("保留 A 级及以下任务", ref keepARanks))
                {
                    C.KeepARanks = keepARanks;
                    C.Save();
                }
            }
        }
    };

    #endregion

    #region Record Settings

    private static readonly SettingEntry Record_TimeHistory = new()
    {
        Label = "计算平均用时的记录数",
        Category = RecordCategory,
        Keywords = new[] { "Time", "History", "Average", "Records", "Logs", "Limit", "历史", "日志", "上限" },
        Draw = () =>
        {
            var timeHistory = C.TimeHistoryLimit;
            ImGui.SetNextItemWidth(100);
            if (ImGui.InputInt("计算平均用时的记录数", ref timeHistory))
            {
                C.TimeHistoryLimit = timeHistory;
                C.Save();
            }

            ImGui.SameLine();
            ImGui.TextDisabled("?");
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("设为 0 或负数时保留全部记录。\n" +
                                 "例如设为 10 时，每种任务结果各保留最近 10 条记录。");
            }
        }
    };

    #endregion

    #region Post Mission Commands

    private static readonly SettingEntry Post_Commands = new()
    {
        Label = "任务后命令",
        Category = PostCommandsCategory,
        Keywords = new[] { "Post", "Mission", "Commands", "Script", "Delay", "SND", "Macro", "添加新命令", "延迟", "毫秒", "脚本", "宏", "移除" },
        Draw = DrawPostMissionCommands
    };

    private static void DrawPostMissionCommands()
    {
        ImGui.TextWrapped("任务结束后，ICE 会按顺序执行下方的命令。\n" +
                          "每条命令执行完毕后，ICE 会等待指定的毫秒数再继续。\n" +
                          "如需更复杂的操作，可在这里添加运行 SND 脚本的命令。");

        if (ImGui.Button("添加新命令"))
        {
            C.PostMissionCommands.Add(new MissionCommand
            {
                command = "",
                Delay = 0,
            });
            C.Save();
        }

        if (!ImGui.BeginTable("Mission Commands", 3, ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders))
            return;

        ImGui.TableSetupColumn("命令");
        ImGui.TableSetupColumn("延迟（毫秒）");
        ImGui.TableSetupColumn("移除");
        ImGui.TableHeadersRow();

        MissionCommand? toRemove = null;
        var entryCounter = 0;

        foreach (var entry in C.PostMissionCommands)
        {
            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);
            ImGui.SetNextItemWidth(200);

            ImGui.PushID($"{entryCounter}_MissionCommand");

            var command = entry.command;
            if (ImGui.InputText("##Command", ref command))
            {
                entry.command = command;
                C.SaveDebounced();
            }

            ImGui.TableNextColumn();
            ImGui.SetNextItemWidth(100);
            var delay = entry.Delay;
            if (ImGui.InputInt("###Delay", ref delay))
            {
                entry.Delay = delay;
                C.SaveDebounced();
            }

            ImGui.TableNextColumn();
            if (ImGuiEx.IconButton(FontAwesomeIcon.Trash, $"remove{entryCounter}"))
                toRemove = entry;

            ImGui.PopID();
            entryCounter++;
        }

        if (toRemove != null)
        {
            C.PostMissionCommands.Remove(toRemove);
            C.Save();
        }

        ImGui.EndTable();
    }

    #endregion

    #region Dev Favorites

    private static readonly SettingEntry Fun_CrazyTaxi = Toggle(
        "寻路时显示 Crazy Taxi 箭头", FunCategory,
        new[] { "Crazy Taxi", "Arrow", "Navmesh", "Fun", "导航", "彩蛋" },
        () => C.CrazyTaxiArrow,
        v => C.CrazyTaxiArrow = v);

    private static readonly SettingEntry Fun_Placebo = new()
    {
        Label = "提升采集与制作速度",
        Category = FunCategory,
        Keywords = new[] { "Gathering", "Crafting", "Speed", "Placebo", "Fun", "彩蛋", "安慰剂" },
        Draw = () =>
        {
            var placebo = C.PlaceboCheckbox;
            if (ImGui.Checkbox("提升采集与制作速度", ref placebo))
            {
                C.PlaceboCheckbox = placebo;
                C.Save();
            }

            ImGui.SameLine();
            ImGui_Ice.IconWithTooltip(FontAwesomeIcon.QuestionCircle,
                "这个选项其实没有任何效果。\n" +
                "总有人不看说明就勾选，所以我在这里藏了个彩蛋。\n" +
                "谢谢你使用我的插件 <3", false);
        }
    };

    private static readonly SettingEntry Fun_FakeFisher = new()
    {
        Label = "提升捕鱼速度",
        Category = FunCategory,
        Keywords = new[] { "Fishing", "Speed", "Clown", "Glamourer", "Fun", "Joke", "钓鱼", "小丑", "彩蛋", "玩笑" },
        Draw = () =>
        {
            var fakeFishing = C.FakeIncreaseFisher;
            if (ImGui.Checkbox("提升捕鱼速度", ref fakeFishing))
            {
                C.FakeIncreaseFisher = fakeFishing;
                C.SaveDebounced();
            }

            ImGui.SameLine();
            ImGui_Ice.IconWithTooltip(FontAwesomeIcon.QuestionCircle,
                "开启后，Glamourer 每隔约一分钟就会给你戴上小丑头套。\n" +
                "这只是个玩笑，捕鱼速度不会变快。", false);
        }
    };

    #endregion

    #region Notification Master IPC

    private static readonly SettingEntry Notification_Foreground = new()
    {
        Label = "停止时将游戏切换到前台",
        Category = NotificationCategory,
        Keywords = new[] { "Notification", "Master", "Notification Master", "Foreground", "切换窗口", "置前" },
        Draw = () =>
        {
            var v = C.Notification_Foreground;
            if (ImGui.Checkbox("停止时将游戏切换到前台", ref v))
            {
                C.Notification_Foreground = v;
                C.Save();
            }
            if (!P.NotificationIPC.Installed)
            {
                ImGui.SameLine();
                ImGui_Ice.IconWithTooltip(FontAwesomeIcon.ExclamationTriangle, "需要安装 Notification Master 插件。", false);
            }
        }
    };

    private static readonly SettingEntry Notification_Toast = new()
    {
        Label = "停止时发送桌面通知",
        Category = NotificationCategory,
        Keywords = new[] { "Notification", "Master", "Notification Master", "Toast", "Notification", "弹窗", "消息" },
        Draw = () =>
        {
            var v = C.Notification_Toast;
            if (ImGui.Checkbox("停止时发送桌面通知", ref v))
            {
                C.Notification_Toast = v;
                C.Save();
            }
            if (!P.NotificationIPC.Installed)
            {
                ImGui.SameLine();
                ImGui_Ice.IconWithTooltip(FontAwesomeIcon.ExclamationTriangle, "需要安装 Notification Master 插件。", false);
            }
        }
    };

    private static readonly SettingEntry Notification_Flash = new()
    {
        Label = "停止时让任务栏图标闪烁",
        Category = NotificationCategory,
        Keywords = new[] { "Notification", "Master", "Notification Master", "Flash", "Notification", "闪烁图标" },
        Draw = () =>
        {
            var v = C.Notification_FlashTaskbar;
            if (ImGui.Checkbox("停止时让任务栏图标闪烁", ref v))
            {
                C.Notification_FlashTaskbar = v;
                C.Save();
            }
            if (!P.NotificationIPC.Installed)
            {
                ImGui.SameLine();
                ImGui_Ice.IconWithTooltip(FontAwesomeIcon.ExclamationTriangle, "需要安装 Notification Master 插件。", false);
            }
        }
    };

    #endregion
}

using Dalamud.Interface.Utility;
using ICE.Utilities.Cosmic_Helper;
using ICE.Utilities.ImGuiTools;
using System.Collections.Generic;

namespace ICE.Ui.MainUi.Settings.Settings_Misc;

public static partial class SettingsUi
{
    private const string OverlayCategory = "悬浮窗";

    private static readonly Dictionary<uint, string> OverlayClassNames = new()
    {
        [8] = "刻木匠 (CRP)",
        [9] = "锻铁匠 (BSM)",
        [10] = "铸甲匠 (ARM)",
        [11] = "雕金匠 (GSM)",
        [12] = "制革匠 (LTW)",
        [13] = "裁衣匠 (WVR)",
        [14] = "炼金术士 (ALC)",
        [15] = "烹调师 (CUL)",
        [16] = "采矿工 (MIN)",
        [17] = "园艺工 (BTN)",
        [18] = "捕鱼人 (FSH)",
    };

    private static readonly SettingEntry Overlay_AutoOpen = new()
    {
        Label = "自动打开悬浮窗",
        Category = OverlayCategory,
        Keywords = new[] { "Overlay", "Open", "Auto" },
        Draw = () =>
        {
            var showOverlay = C.ShowOverlay;
            if (ImGui.Checkbox("自动打开悬浮窗", ref showOverlay))
            {
                C.ShowOverlay = showOverlay;
                C.Save();
            }

            ImGui.SameLine();
            if (ImGui.Button("打开悬浮窗") && !P.overlayWindow.IsOpen)
                P.overlayWindow.IsOpen = true;
        }
    };

    private static readonly SettingEntry Overlay_CogsIcon = Toggle(
        "用齿轮图标替换主页图标", OverlayCategory,
        new[] { "Overlay", "Cogs", "Home", "Button", "Icon", "按钮" },
        () => C.Overlay_UseCogsIcon,
        v => C.Overlay_UseCogsIcon = v);

    private static readonly SettingEntry Overlay_ShowSeconds = Toggle(
        "显示秒数", OverlayCategory,
        new[] { "Overlay", "Seconds", "Time", "时间" },
        () => C.ShowSeconds,
        v => C.ShowSeconds = v);

    private static readonly SettingEntry Overlay_ExpBars = new()
    {
        Label = "在悬浮窗显示宇宙工具经验条",
        Category = OverlayCategory,
        Keywords = new[] { "Overlay", "Experience", "Exp", "XP", "Bars", "Maxed", "经验满后隐藏", "满级" },
        Draw = () =>
        {
            var showExp = C.ShowExpBars;
            if (ImGui.Checkbox("在悬浮窗显示宇宙工具经验条", ref showExp))
            {
                C.ShowExpBars = showExp;
                C.Save();
            }

            if (!showExp)
                return;

            ImGui.SameLine();
            var hideWhenMaxed = C.ShowExpBars_HideWhenMaxed;
            if (ImGui.Checkbox("经验满后隐藏", ref hideWhenMaxed))
            {
                C.ShowExpBars_HideWhenMaxed = hideWhenMaxed;
                C.Save();
            }
        }
    };

    private static readonly SettingEntry Overlay_Scores = new()
    {
        Label = "技巧点与熟练点显示",
        Category = OverlayCategory,
        Keywords = new[] { "Overlay", "Score", "Class", "Total", "Mastery", "Current", "显示当前职业技巧点", "显示总技巧点", "显示熟练点", "职业分数", "总分数", "大师分数" },
        Draw = () =>
        {
            var showClassScore = C.ShowCurrentScore;
            if (ImGui.Checkbox("显示当前职业技巧点", ref showClassScore))
            {
                C.ShowCurrentScore = showClassScore;
                C.Save();
            }

            ImGui.SameLine();
            var showTotalScore = C.ShowTotalScore;
            if (ImGui.Checkbox("显示总技巧点", ref showTotalScore))
            {
                C.ShowTotalScore = showTotalScore;
                C.Save();
            }

            ImGui.SameLine();
            var showMasteryScore = C.ShowMasteryScore;
            if (ImGui.Checkbox("显示熟练点", ref showMasteryScore))
            {
                C.ShowMasteryScore = showMasteryScore;
                C.Save();
            }
        }
    };

    private static readonly SettingEntry Overlay_AutoResize = Toggle(
        "自动调整悬浮窗大小", OverlayCategory,
        new[] { "Overlay", "Resize", "Size" },
        () => C.Overlay_AutoResize,
        v => C.Overlay_AutoResize = v);

    private static readonly SettingEntry Overlay_HighlightWeather = Toggle(
        "高亮 EX+ 代币任务所需的天气", OverlayCategory,
        new[] { "Overlay", "Highlight", "Weather", "Token", "EX+", "探索计划票据" },
        () => C.Overlay_HighlightTokenWeather,
        v => C.Overlay_HighlightTokenWeather = v);

    private static readonly SettingEntry Overlay_WeatherSelected = Toggle(
        "悬停在天气图标上时显示已启用的任务", OverlayCategory,
        new[] { "Overlay", "Weather", "Hover", "Missions", "Enabled", "Selected", "已启用任务" },
        () => C.Overlay_WeatherSelected,
        v => C.Overlay_WeatherSelected = v);

    private static readonly SettingEntry Overlay_JobFilter = new()
    {
        Label = "仅显示当前职业的任务",
        Category = OverlayCategory,
        Keywords = new[] { "Overlay", "Filter", "Job", "Class", "Current", "筛选", "过滤" },
        Draw = () =>
        {
            var filterByCurrentJob = C.Overlay_FilterByCurrentJob;
            if (ImGui.Checkbox("仅显示当前职业的任务", ref filterByCurrentJob))
            {
                C.Overlay_FilterByCurrentJob = filterByCurrentJob;
                C.Save();
            }

            if (filterByCurrentJob)
                return;

            var iconSize = 26 * ImGuiHelpers.GlobalScale;
            const float iconSpacing = 4;

            foreach (var (jobId, name) in OverlayClassNames)
            {
                var isSelected = C.Overlay_FilterJobs.Contains(jobId);
                var icon = isSelected
                    ? CosmicHelper.ClassInfoDict.TryGetValue(jobId, out var tex) ? tex.JobIcon.GetWrapOrEmpty() : null
                    : ImGui_Ice.GetGreyscaleJob(jobId);

                if (icon != null && ImGui_Ice.DrawStyledImageButton(icon, new Vector2(iconSize, iconSize), isSelected))
                {
                    if (isSelected)
                        C.Overlay_FilterJobs.Remove(jobId);
                    else
                        C.Overlay_FilterJobs.Add(jobId);
                    C.Save();
                }

                if (ImGui.IsItemHovered())
                    ImGui.SetTooltip(name);

                ImGui.SameLine(0, iconSpacing);
            }
            ImGui.NewLine();
        }
    };

    private static readonly SettingEntry Overlay_HudClipping = Toggle(
        "禁用 HUD 裁剪", OverlayCategory,
        new[] { "Overlay", "HUD", "Clipping", "Native", "UI", "游戏界面", "遮挡" },
        () => C.DisableHudClipping,
        v => C.DisableHudClipping = v,
        "启用后，悬浮窗将显示在游戏原生界面上方。");
}

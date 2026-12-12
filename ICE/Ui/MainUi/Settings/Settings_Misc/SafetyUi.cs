using System;
using System.Collections.Generic;
using System.Text;

namespace ICE.Ui.MainUi.Settings.Settings_Misc;

public static partial class SettingsUi
{
    private const string SafetyCategory = "安全设置";

    private static readonly SettingEntry Safety_MissionDelay = new()
    {
        Label = "增加任务菜单延迟",
        Category = SafetyCategory,
        Keywords = new[] { "Delay", "Mission", "Menu", "Grab", "Safety", "Animation Lock", "ms", "放弃任务", "接取任务", "动画锁", "毫秒" },
        Draw = () =>
        {
            var enabled = C.DelayGrabMission;
            if (ImGui.Checkbox("增加任务菜单延迟", ref enabled))
            {
                C.DelayGrabMission = enabled;
                C.Save();
            }

            ImGuiEx.HelpMarker(
                "放弃任务后，稍等片刻再接取下一个任务。\n" +
                "建议先试 250 毫秒。\n" +
                "如果上一个动作尚未结束，可适当延长等待时间。");

            if (!enabled)
                return;

            ImGui.SameLine();
            ImGui.SetNextItemWidth(150);
            var amount = C.DelayIncrease;
            if (ImGui.SliderInt("毫秒###Mission", ref amount, 0, 1000))
            {
                C.DelayIncrease = amount;
                C.SaveDebounced();
            }
        }
    };

    private static readonly SettingEntry Safety_CraftDelay = new()
    {
        Label = "增加制作菜单延迟",
        Category = SafetyCategory,
        Keywords = new[] { "Delay", "Craft", "Crafting", "Menu", "Turnin", "Safety", "Animation Lock", "ms", "Artisan", "动画锁", "毫秒" },
        Draw = () =>
        {
            var enabled = C.DelayCraft;
            if (ImGui.Checkbox("增加制作菜单延迟", ref enabled))
            {
                C.DelayCraft = enabled;
                C.Save();
            }

            ImGuiEx.HelpMarker(
                "让 Artisan 在开始制作前稍等片刻。\n" +
                "建议先试 2500 毫秒。\n" +
                "如果上一个动作尚未结束，可适当延长等待时间。");

            if (!enabled)
                return;

            ImGui.SameLine();
            ImGui.SetNextItemWidth(150);
            var amount = C.DelayCraftIncrease;
            if (ImGui.SliderInt("毫秒###Crafting", ref amount, 500, 5000))
            {
                C.DelayCraftIncrease = amount;
                C.SaveDebounced();
            }
        }
    };

    private static readonly SettingEntry Safety_RelicDelay = new()
    {
        Label = "宇宙工具交付后延迟（毫秒）",
        Category = SafetyCategory,
        Keywords = new[] { "Delay", "Relic", "Turnin", "Post", "Safety", "ms" },
        Draw = () =>
        {
            var delay = C.DelayPostRelic;
            ImGui.SetNextItemWidth(150);
            if (ImGui.SliderInt("宇宙工具交付后延迟（毫秒）", ref delay, 0, 5000))
            {
                C.DelayPostRelic = delay;
                C.SaveDebounced();
            }
        }
    };

    private static readonly SettingEntry Safety_GatherDelay = Toggle(
        "增加采集延迟", SafetyCategory,
        new[] { "Delay", "Gather", "Gathering", "Safety" },
        () => C.Delay_Gather,
        v => C.Delay_Gather = v);

    private static readonly SettingEntry Safety_CloseReward = Toggle(
        "自动关闭奖励弹窗", SafetyCategory,
        new[] { "Reward", "Popup", "Close", "Hide", "Window", "Auto", "窗口" },
        () => C.HideRewardWindow,
        v => C.HideRewardWindow = v);
}
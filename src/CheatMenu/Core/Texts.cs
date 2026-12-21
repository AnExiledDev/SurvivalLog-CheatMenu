using ExiledToolkit.Kit;

namespace CheatMenu.Core;

/// <summary>
/// The lines the plugin writes itself, in English and Chinese: the labels in the menu's live lists, the toasts and the
/// reward screen's button. The panel's own lines are in <see cref="MenuTexts"/>.
/// </summary>
public static class Texts
{
    // The live lists. A name from the game's tables is used when it has one; these fill in when it does not.
    public static readonly Phrase UnnamedBuff = new("Unnamed buff", "未命名状态");
    public static readonly Phrase Good = new("good", "增益");
    public static readonly Phrase Bad = new("bad", "减益");
    public static readonly Phrase Hidden = new("{0}, hidden", "{0}，隐藏");
    public static readonly Phrase EmptyPot = new("Empty pot", "空种植盆");
    public static readonly Phrase PlantNumber = new("Plant {0}", "植物 {0}");
    public static readonly Phrase FurnitureKind = new("Furniture kind {0}", "家具种类 {0}");
    public static readonly Phrase EventNumber = new("Event {0}", "事件 {0}");
    public static readonly Phrase ItemNumber = new("Item {0}", "物品 {0}");
    public static readonly Phrase ConditionSetNumber = new("Condition set {0}", "条件组 {0}");
    public static readonly Phrase CharacterNumber = new("Character {0}", "角色 {0}");
    public static readonly Phrase TextNumber = new("Text {0}", "短信 {0}");
    public static readonly Phrase WaitingOnChoice = new("{0} - waiting on a choice", "{0} - 等待选择");
    public static readonly Phrase Robot = new("Robot", "机器人");
    public static readonly Phrase Tidying = new("tidying", "整理");
    public static readonly Phrase Planting = new("planting", "种植");
    public static readonly Phrase Repair = new("repair", "维修");
    public static readonly Phrase Growing = new("growing", "生长中");
    public static readonly Phrase Ripe = new("ripe", "成熟");
    public static readonly Phrase Withered = new("withered", "枯萎");
    public static readonly Phrase Poor = new("poor", "劣质");
    public static readonly Phrase NotGrowing = new("not growing", "未生长");

    // Finishing a picked event: {0} is the event's name, {1} the seconds the menu waited.
    public static readonly Phrase EventFinished = new("{0} finished.", "{0} 已完成。");
    public static readonly Phrase EventWaitsOnDays = new("{0} is still running after {1} seconds: it waits for days to pass.", "{0} {1} 秒后仍在进行：它要等几天过去才会结束。");
    public static readonly Phrase EventStillRunning = new("{0} is still running after {1} seconds.", "{0} {1} 秒后仍在进行。");

    /// <summary>The loop reward screen's main button, when the menu opened the screen mid-run and the button only closes it.</summary>
    public static readonly Phrase Close = new("Close", "关闭");
}

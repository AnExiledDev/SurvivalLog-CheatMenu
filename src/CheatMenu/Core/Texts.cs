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

    // What a cheat says when it ran, or why it did not, in the menu's language. The page puts the row's name in front.
    public static readonly Phrase LoadSaveFirst = new("load a save first", "请先载入存档");
    public static readonly Phrase NotOurCheat = new("not one of this mod's cheats", "不是本模组的作弊功能");
    public static readonly Phrase Done = new("done", "完成");
    public static readonly Phrase NoSurvivor = new("no survivor", "没有幸存者");
    public static readonly Phrase PickContact = new("pick a contact", "请选择一个联系人");
    public static readonly Phrase PickBuff = new("pick a buff", "请选择一个状态");
    public static readonly Phrase PickTime = new("pick a time", "请选择一个时间");
    public static readonly Phrase PickHour = new("pick an hour from 0 to 23", "请选择 0 到 23 之间的小时");
    public static readonly Phrase PickLoopReward = new("pick a loop reward and a level", "请选择轮回奖励和等级");
    public static readonly Phrase PickAnomaly = new("pick pests, weeds or drought", "请选择虫害、杂草或干旱");
    public static readonly Phrase PickTestCheat = new("pick a test cheat", "请选择一个测试作弊");
    public static readonly Phrase EnterAmount = new("enter an amount", "请输入数值");
    public static readonly Phrase NothingToList = new("nothing to list", "没有可列出的内容");
    public static readonly Counted Allied = new(new("{0} contact allied", "已与 {0} 个联系人结盟"), new("{0} contacts allied", "已与 {0} 个联系人结盟"));

    // Pots. {0} is the pots, {1} the ones ripe now.
    public static readonly Counted NowRipe = new(new("{1} of {0} pot now ripe", "{0} 个种植盆中有 {1} 个已成熟"), new("{1} of {0} pots now ripe", "{0} 个种植盆中有 {1} 个已成熟"));
    public static readonly Phrase PotGone = new("that pot is gone", "那个种植盆已经不在了");
    public static readonly Counted Tended = new(new("{0} pot weeded, cleared of pests, watered and fed", "已为 {0} 个种植盆除草、除虫、浇水和施肥"), new("{0} pots weeded, cleared of pests, watered and fed", "已为 {0} 个种植盆除草、除虫、浇水和施肥"));
    public static readonly Counted PestsOn = new(new("Pests on {0} pot", "{0} 个种植盆出现虫害"), new("Pests on {0} pots", "{0} 个种植盆出现虫害"));
    public static readonly Counted WeedsOn = new(new("Weeds on {0} pot", "{0} 个种植盆长出杂草"), new("Weeds on {0} pots", "{0} 个种植盆长出杂草"));
    public static readonly Counted DroughtOn = new(new("Drought on {0} pot", "{0} 个种植盆出现干旱"), new("Drought on {0} pots", "{0} 个种植盆出现干旱"));
    public static readonly Phrase NoPotToHit = new("no pot to hit", "没有可作用的种植盆");

    public static readonly Phrase FreeBuildOn = new("free build on", "自由建造已开启");
    public static readonly Phrase FreeBuildOff = new("free build off", "自由建造已关闭");

    // Exposure. {0} is the exposure now, {1} the most there can be.
    public static readonly Phrase ExposureRefused = new("the game refused: no run under way, or exposure is locked", "游戏拒绝了：没有进行中的探索，或暴露值已锁定");
    public static readonly Phrase ExposureNow = new("exposure {0} of {1}", "暴露值 {0} / {1}");

    // Events.
    public static readonly Counted ChoicesPicked = new(new("{0} event had a choice picked", "已为 {0} 个事件选择选项"), new("{0} events had a choice picked", "已为 {0} 个事件选择选项"));
    public static readonly Counted EventsEnded = new(new("{0} event ended with its result", "{0} 个事件已按结果结束"), new("{0} events ended with their result", "{0} 个事件已按结果结束"));
    public static readonly Counted EventTimersReset = new(new("{0} event had its auto-play timer reset", "已重置 {0} 个事件的自动计时"), new("{0} events had their auto-play timer reset", "已重置 {0} 个事件的自动计时"));
    public static readonly Phrase NoEvents = new("no events are running", "没有进行中的事件");
    public static readonly Phrase NoChoiceWaiting = new("no event is waiting on a choice", "没有等待选择的事件");
    public static readonly Phrase EventGone = new("that event is no longer running", "那个事件已经结束了");
    // {0} is how many events, {1} the name of the one when there is one.
    public static readonly Counted Finishing = new(new("finishing {1}", "正在完成 {1}"), new("finishing {0} events", "正在完成 {0} 个事件"));

    public static readonly Phrase LoanCleared = new("loan shark settled, and revenge, stalking and gnawing cleared", "高利贷已结清，报复、跟踪和啃咬也已清除");
    public static readonly Counted DebuffsRemoved = new(new("{0} debuff removed", "已移除 {0} 个负面状态"), new("{0} debuffs removed", "已移除 {0} 个负面状态"));
    public static readonly Phrase BuffRemoved = new("buff {0} removed", "已移除状态 {0}");

    // The companion and rescue snapshot: one "label: value" line each.
    public static readonly Phrase NeighborUnlocked = new("Neighbor unlocked", "邻居已解锁");
    public static readonly Phrase NeighborProgress = new("Neighbor progress", "邻居进度");
    public static readonly Phrase NeighborRescued = new("Neighbor rescued", "邻居已获救");
    public static readonly Phrase NeighborCrisis = new("Neighbor crisis", "邻居危机");
    public static readonly Phrase NeighborCrisisNeeds = new("Neighbor crisis needs", "邻居危机所需");
    public static readonly Phrase NeighborActiveRescue = new("Neighbor active rescue", "邻居当前救援");
    public static readonly Phrase CompanionUnlocked = new("Companion unlocked", "同行者已解锁");
    public static readonly Phrase CompanionAffinity = new("Companion affinity", "同行者好感");
    public static readonly Phrase CompanionTier = new("Companion survival tier", "同行者生存等级");
    public static readonly Phrase CompanionTierClock = new("Companion tier clock (s)", "同行者等级计时（秒）");
    public static readonly Phrase CompanionWish = new("Companion wish", "同行者愿望");
    public static readonly Phrase CompanionStruggle = new("Companion struggle", "同行者挣扎");
    public static readonly Phrase CompanionSends = new("Companion sends", "同行者赠送");
    public static readonly Phrase CompanionNeglectClock = new("Companion neglect clock (s)", "同行者冷落计时（秒）");
    // {0} is the wish, {1} whether it waits to be revealed.
    public static readonly Phrase WishShown = new("{0} (reveal pending: {1})", "{0}（待揭晓：{1}）");
    // {0} is the state, {1} how many times, {2} the deadline in seconds.
    public static readonly Phrase StruggleShown = new("{0} x{1}, deadline {2}s", "{0} x{1}，截止 {2} 秒");
    // {0} is the days in a row, {1} the last day.
    public static readonly Counted SendsShown = new(new("{0} day in a row, last day {1}", "连续 {0} 天，最后一天 {1}"), new("{0} days in a row, last day {1}", "连续 {0} 天，最后一天 {1}"));
    public static readonly Phrase NoCompanionLine = new("no companion or rescue line in this save", "这个存档里没有同行者或救援线");

    public static readonly Phrase NoItems = new("no items loaded", "没有载入物品");
    public static readonly Counted Freshened = new(new("{0} food stack as fresh as new (an open bag may show the old freshness until it is reopened)", "{0} 组食物已恢复全新（打开着的背包可能要重新打开才显示新的新鲜度）"), new("{0} food stacks as fresh as new (an open bag may show the old freshness until it is reopened)", "{0} 组食物已恢复全新（打开着的背包可能要重新打开才显示新的新鲜度）"));

    // Recipes. {0} is the cooking recipes newly unlocked, {1} the blueprints (the whole table, never one).
    public static readonly Phrase TablesNotLoaded = new("the game tables are not loaded", "游戏数据表还没有载入");
    public static readonly Counted RecipesUnlocked = new(new("{0} cooking recipe newly unlocked, and {1} blueprints unlocked at the workbench", "新解锁 {0} 个烹饪配方，工作台解锁了 {1} 张图纸"), new("{0} cooking recipes newly unlocked, and {1} blueprints unlocked at the workbench", "新解锁 {0} 个烹饪配方，工作台解锁了 {1} 张图纸"));
    public static readonly Phrase BlueprintsOnly = new("no survivor, so no cooking recipes. {0} blueprints unlocked at the workbench", "没有幸存者，所以没有烹饪配方。工作台解锁了 {0} 张图纸");

    // {0} is the hours skipped, {1} the time of day reached.
    public static readonly Counted SkippedTo = new(new("{0} hour on, to {1}", "过了 {0} 小时，到 {1}"), new("{0} hours on, to {1}", "过了 {0} 小时，到 {1}"));
    // {0} is the furniture with durability, {1} the pieces repaired.
    public static readonly Counted Repaired = new(new("{1} of {0} piece with durability repaired to full", "{0} 件有耐久的家具中，{1} 件已修满"), new("{1} of {0} pieces with durability repaired to full", "{0} 件有耐久的家具中，{1} 件已修满"));
    public static readonly Phrase NoContainerHolds = new("no container here holds anything", "这里没有装着东西的容器");
    public static readonly Counted Unsearched = new(new("{0} container marked unsearched again (what is inside stays the same)", "{0} 个容器重新标记为未搜索（里面的东西不变）"), new("{0} containers marked unsearched again (what is inside stays the same)", "{0} 个容器重新标记为未搜索（里面的东西不变）"));

    // Traps. {0} is the armed traps waiting, {1} the ones that caught something.
    public static readonly Phrase NoTraps = new("no traps in this save", "这个存档里没有陷阱");
    public static readonly Phrase NoArmedTrap = new("no armed trap is waiting for a catch (a trap needs bait to be armed)", "没有等待捕获的陷阱（陷阱要放了诱饵才算布置好）");
    public static readonly Counted TrapsCaught = new(new("{1} of {0} armed trap caught something", "{0} 个布置好的陷阱中，{1} 个捕到了东西"), new("{1} of {0} armed traps caught something", "{0} 个布置好的陷阱中，{1} 个捕到了东西"));

    public static readonly Phrase BasketNotAway = new("the basket is not away", "篮子没有出门");
    public static readonly Phrase BasketComing = new("the basket is on its way back", "篮子正在回来的路上");

    // The test toast. Its words go to the game, so they follow the game's language.
    public static readonly Phrase TestToast = new("Cheat Menu test toast", "作弊菜单测试提示");
    public static readonly Phrase SentAsShortText = new("sent as the game's short text", "已作为游戏的短提示发送");
    public static readonly Phrase ToastNotShown = new("Exiled's Toolkit did not show it", "Exiled's Toolkit 没有显示它");
    public static readonly Phrase SentThroughToolkit = new("sent through Exiled's Toolkit", "已通过 Exiled's Toolkit 发送");

    // Loop rewards. {0} is the reward's name unless a line says otherwise.
    public static readonly Phrase NotLoopReward = new("not a loop reward", "不是轮回奖励");
    public static readonly Phrase PointsRefused = new("the game would not change the Planning Points", "游戏没有改变信念点");
    public static readonly Phrase CloseNotHooked = new("the screen's close could not be hooked, and closing it would end the run", "无法接管这个界面的关闭，关闭它会结束本局");
    public static readonly Phrase RewardScreenOpen = new("loop reward screen open", "轮回奖励界面已打开");
    // {0} is the level asked for, {1} the levels the reward has.
    public static readonly Phrase NoSuchLevel = new("no level {0}; this reward has levels {1}", "没有 {0} 级；这个奖励的等级有：{1}");
    public static readonly Phrase NotOwned = new("not owned", "尚未拥有");
    // {0} is the points it costs, {1} the points the survivor has.
    public static readonly Counted NeedsPoints = new(new("needs {0} Planning Point, you have {1}", "需要 {0} 信念点，你只有 {1}"), new("needs {0} Planning Points, you have {1}", "需要 {0} 信念点，你只有 {1}"));
    // {0} is the reward's name, {1} the level.
    public static readonly Phrase RewardStays = new("{0} stays level {1}, its effect is on now", "{0} 保持 {1} 级，效果现已生效");
    public static readonly Phrase RewardRemoved = new("{0} removed", "已移除 {0}");
    public static readonly Phrase RewardLevel = new("{0} now level {1}", "{0} 现在是 {1} 级");
    // {0} is the Planning Points, {1} the reward's name, {2} the level.
    public static readonly Counted RewardRemovedRefund = new(new("{1} removed, {0} Planning Point given back", "已移除 {1}，返还 {0} 信念点"), new("{1} removed, {0} Planning Points given back", "已移除 {1}，返还 {0} 信念点"));
    public static readonly Counted RewardLevelSpent = new(new("{1} now level {2}, {0} Planning Point spent", "{1} 现在是 {2} 级，花费 {0} 信念点"), new("{1} now level {2}, {0} Planning Points spent", "{1} 现在是 {2} 级，花费 {0} 信念点"));
    public static readonly Counted RewardLevelRefund = new(new("{1} now level {2}, {0} Planning Point given back", "{1} 现在是 {2} 级，返还 {0} 信念点"), new("{1} now level {2}, {0} Planning Points given back", "{1} 现在是 {2} 级，返还 {0} 信念点"));

    // Other mods' test cheats.
    public static readonly Phrase ModNotLoaded = new("that mod is not loaded", "那个模组没有载入");
    public static readonly Phrase NoSuchTestCheat = new("that mod has no such test cheat", "那个模组没有这个测试作弊");

    // A GM message typed in the console that the game cannot take.
    public static readonly Phrase NotJsonObject = new("not a JSON object", "不是 JSON 对象");
    public static readonly Phrase NoMsgHead = new("no msgHead", "没有 msgHead");
    public static readonly Phrase BadJson = new("bad JSON: {0}", "JSON 有误：{0}");

    // The mod health page. {0} is the plugin's name, {1} its version.
    public static readonly Phrase PluginOk = new("{0} {1}: ok", "{0} {1}：正常");
    public static readonly Phrase PluginNotLoaded = new("{0} {1}: did not load", "{0} {1}：没有载入");
    // {0} is the errors, {1} the plugin's name, {2} its version, {3} the last error.
    public static readonly Counted PluginErrors = new(new("{1} {2}: {0} error: {3}", "{1} {2}：{0} 个错误：{3}"), new("{1} {2}: {0} errors, last: {3}", "{1} {2}：{0} 个错误，最后一个：{3}"));
    public static readonly Counted PluginNotLoadedErrors = new(new("{1} {2}: did not load, {0} error: {3}", "{1} {2}：没有载入，{0} 个错误：{3}"), new("{1} {2}: did not load, {0} errors, last: {3}", "{1} {2}：没有载入，{0} 个错误，最后一个：{3}"));
    public static readonly Phrase OurMods = new("Our mods ({0})", "我们的模组（{0}）");
    public static readonly Phrase OtherPlugins = new("Other plugins ({0})", "其他插件（{0}）");
    public static readonly Phrase AllHealthy = new("All plugins loaded with no errors logged.", "所有插件都已载入，没有记录到错误。");
    public static readonly Counted NeedALook = new(new("{0} plugin needs a look.", "有 {0} 个插件需要检查。"), new("{0} plugins need a look.", "有 {0} 个插件需要检查。"));
}

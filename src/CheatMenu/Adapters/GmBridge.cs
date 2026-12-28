using System;
using System.Collections.Generic;
using CheatMenu.Core;
using GameCore.HotUpdate;
using ExiledToolkit.Game;
using GameCore.HotUpdate.Battle.Logic;

namespace CheatMenu.Adapters;

/// <summary>
/// The game's GM handler. The game ships it whole but never makes one outside the developers' builds, where it
/// talks to a GM web page over a socket. The mod makes its own, hands it the same JSON messages that page sent, and
/// catches what it would send back (readouts and results) before it reaches the missing socket. The game's
/// instance, if a build ever makes one, is left alone.
/// </summary>
internal sealed class GmBridge
{
    private static GmBridge? _active;
    private static Action<string> _log = _ => { };
    private static PatchKit? _hooks;

    private static readonly List<string> NoneSent = new();

    private readonly List<string> _sent = new();
    private readonly RepeatedReadouts _repeats = new();
    private readonly SurvivorPick _pick = new();
    private WebGm? _gm;
    private bool _hasReportedTickFailure;
    private bool _hasReportedTrimFailure;

    public GmBridge(Action<string> log)
    {
        _log = log;
        _active = this;
    }

    public static bool IsInGame => BaseSingleton<BattleLogicWorld>.IsInstanceCreated;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;
        Patch(hooks, "OnSend", nameof(CatchSend));
        Patch(hooks, "OnSendDedup", nameof(CatchSendDedup));

        // AgentManager.StartBattle (0x32d0360) runs at every start of play: a load, a trip out, the way home, a home
        // visit. Its first 14 bytes have no relative jump or call.
        hooks.Patch(typeof(GmBridge), typeof(AgentManager), nameof(AgentManager.StartBattle), new[] { typeof(GameSaveData), typeof(GameMode) },
            postfix: nameof(AfterStart), done: "listening for play starting",
            consequence: "after a trip, god mode and the stat rows keep changing a survivor that is gone");
    }

    /// <summary>Runs one GM message now. Returns null when the game took it, or why it did not.</summary>
    public string? Run(string json, bool isChinese)
    {
        if (!IsInGame) return Texts.LoadSaveFirst.Pick(isChinese);

        try
        {
            var gm = Handler();
            gm.ProcessMessage(json);

            if (!gm.IsConnected) TrimLog(gm);

            return null;
        }
        catch (Exception ex)
        {
            _log("GM message failed: " + json + " -> " + ex);

            return ex.GetType().Name + ": " + ex.Message;
        }
    }

    /// <summary>
    /// Runs one GM message on the player's survivor, whoever is picked on the panel. The handler changes the picked
    /// character, or the survivor when nobody is picked, so the pick is put away for this one message.
    /// </summary>
    public string? RunOnSurvivor(string json, bool isChinese)
    {
        if (_gm is not { } gm) return Run(json, isChinese);

        var picked = gm._CurSendId_k__BackingField;
        gm._CurSendId_k__BackingField = -1;

        try
        {
            return Run(json, isChinese);
        }
        finally
        {
            gm._CurSendId_k__BackingField = picked;
        }
    }

    /// <summary>
    /// While on, the handler sends its live readouts (characters, the selected agent's attributes, the UI stack) every
    /// couple of seconds, as it does for its own page.
    /// </summary>
    public void Live(bool isOn)
    {
        if (isOn) _repeats.Clear();
        // Turning off never needs a save: a handler left connected keeps building readouts nobody reads.
        if (!isOn)
        {
            if (_gm != null) _gm.IsConnected = false;

            return;
        }

        if (!IsInGame) return;

        var gm = Handler();
        TrimLog(gm);
        gm.IsConnected = true;
    }

    /// <summary>The handler's own per-frame work: its queue, the debug overlays it draws, its chapter skip.</summary>
    public void Tick(float deltaTime, float unscaledDeltaTime, int saveId)
    {
        if (_gm == null || !IsInGame) return;

        try
        {
            if (_pick.ShouldClear(saveId)) ClearPick(_gm);

            _gm.OnUpdateAction(deltaTime, unscaledDeltaTime);
        }
        catch (Exception ex)
        {
            if (!_hasReportedTickFailure) _log("GM handler update failed (reported once): " + ex);

            _hasReportedTickFailure = true;
        }
    }

    /// <summary>What the handler sent since the last call, each one JSON as its page would have read it.</summary>
    public IReadOnlyList<string> TakeSent()
    {
        // Most frames send nothing; those cost no list.
        if (_sent.Count == 0) return NoneSent;

        var sent = new List<string>(_sent);
        _sent.Clear();

        return sent;
    }

    /// <summary>
    /// The handler picks the survivor to send readouts for once, when nothing is picked, and keeps that id. The game
    /// clears the pick on every trip with ResetBattleSession, but only on its own handler, which shipping builds never
    /// make. So the mod clears its handler's pick the same way at every start of play and every save change.
    /// </summary>
    private void ClearPick(WebGm gm)
    {
        var picked = gm._CurSendId_k__BackingField;
        gm.ResetBattleSession();

        if (picked != -1) _log("new map: the GM handler's picked survivor " + picked + " was cleared");
    }

    /// <summary>
    /// Drops the oldest lines from the handler's log so the panel never gets more than it shows. SendLogList reads a
    /// kind for each line, so the lines go first: if the kinds fail to trim, that list is only longer, never shorter.
    /// </summary>
    private void TrimLog(WebGm gm)
    {
        try
        {
            var lines = gm.logList;
            var kinds = gm.logTypeList;

            if (lines == null || kinds == null) return;

            var dropped = GmLogCap.LinesToDrop(lines.Count);

            if (dropped > 0) lines.RemoveRange(0, dropped);

            var droppedKinds = GmLogCap.LinesToDrop(kinds.Count);

            if (droppedKinds > 0) kinds.RemoveRange(0, droppedKinds);
        }
        catch (Exception ex)
        {
            if (!_hasReportedTrimFailure) _log("trimming the GM handler's log failed (reported once): " + ex);

            _hasReportedTrimFailure = true;
        }
    }

    private static void AfterStart() => _active?._pick.MapStarted();

    private WebGm Handler()
    {
        if (_gm != null) return _gm;

        _gm = new WebGm();
        _log("made the game's GM handler");

        return _gm;
    }

    private static void Patch(PatchKit hooks, string method, string prefix) =>
        hooks.Patch(typeof(GmBridge), typeof(WebGm), method, prefix: prefix, done: "catching GM " + method, consequence: "the panel will not see the game's GM readouts");

    private static bool CatchSend(WebGm __instance, BaseMsg msg) => !Take(__instance, msg);

    private static bool CatchSendDedup(WebGm __instance, BaseMsg msg) => !Take(__instance, msg);

    /// <summary>True when the message was ours and is kept; never throws into the game.</summary>
    private static bool Take(WebGm instance, BaseMsg msg)
    {
        try
        {
            var bridge = _active;

            if (bridge?._gm == null || instance.Pointer != bridge._gm.Pointer) return false;

            if (GmReadouts.IsUnused(msg.msgHead)) return true;

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(msg);

            if (bridge._repeats.IsNew(msg.msgHead, json)) bridge._sent.Add(json);

            return true;
        }
        catch (Exception ex)
        {
            _hooks?.Fail("reading a GM readout", ex);

            // Ours or not, the original would only fail on the missing socket.
            return _active?._gm != null && instance.Pointer == _active._gm.Pointer;
        }
    }
}

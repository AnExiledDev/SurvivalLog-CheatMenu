namespace CheatMenu.Core;

/// <summary>
/// Says when the GM handler's picked survivor has to be cleared. The handler keeps the id of the survivor it sends
/// readouts for and changes stats on. Every start of play gives every survivor a new id: a load, a trip out, the way
/// home and a home visit. A trip stays in the same save, so the save count alone misses it, and the handler would keep
/// changing a survivor that is gone.
/// </summary>
public sealed class SurvivorPick
{
    private int _saveId = -1;
    private bool _hasNewMap;

    /// <summary>Call when play starts on a map.</summary>
    public void MapStarted() => _hasNewMap = true;

    /// <summary>Call every frame with the save count. True once after a new map or another save.</summary>
    public bool ShouldClear(int saveId)
    {
        var isOtherSave = _saveId != -1 && saveId != _saveId;
        var isNewMap = _hasNewMap;

        _saveId = saveId;
        _hasNewMap = false;

        return isOtherSave || isNewMap;
    }
}

/// <summary>
/// The GM handler keeps every line it logs until the panel is open to show them, then sends them all in one message.
/// With the panel shut the list only grows. The panel shows the last 120 lines, so the rest are dropped first.
/// </summary>
public static class GmLogCap
{
    public const int Kept = 120;

    public static int LinesToDrop(int count) => count > Kept ? count - Kept : 0;
}

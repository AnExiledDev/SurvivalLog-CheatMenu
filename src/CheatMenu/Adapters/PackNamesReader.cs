using System;
using System.Collections.Generic;
using CheatMenu.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate;

namespace CheatMenu.Adapters;

/// <summary>
/// Reads the translation pack's names for the page (<see cref="PackNames"/>). The whole pack is read once, when the
/// menu first opens with it, and again only when the player picks another pack or the page was loaded afresh.
/// </summary>
internal sealed class PackNamesReader
{
    private readonly Func<HashSet<string>> _wanted;
    private readonly Action<string> _log;
    private IntPtr? _sent;
    private IntPtr _read;
    private string _script = PackNames.None;

    public PackNamesReader(Func<HashSet<string>> wanted, Action<string> log)
    {
        _wanted = wanted;
        _log = log;
    }

    /// <summary>The page lost its names, or the call that carried them did not leave.</summary>
    public void Forget() => _sent = null;

    /// <summary>The names, when the page lacks them or holds another pack's; otherwise an empty string.</summary>
    public string Take()
    {
        IntPtr? reading = null;

        try
        {
            var config = GameSingleton.Existing<ConfigManager>();
            var cache = config?.customCache;
            var english = cache?.EnglishLanguageMap;

            // Only a pack that is switched on counts. A Chinese one shows the menu in Chinese, which has its own names.
            var on = english != null && cache!.LanguageType == LanguageType.Community && !GameLanguage.IsChinese();
            var pack = !on ? null : config!.ActiveCommunityPack?.Texts;
            var pointer = pack?.Pointer ?? IntPtr.Zero;

            if (_sent == pointer) return "";

            reading = pointer;

            if (pack == null) _script = PackNames.None;
            else if (_read != pointer) _script = PackNames.Script(_wanted(), Lines(english!, pack));

            _read = pointer;
            _sent = pointer;

            return _script;
        }
        catch (Exception e)
        {
            _log("could not read the translation pack's names, so they stay in English: " + e.Message);

            if (reading == null) return "";

            // Not read again until the pack changes, and the page drops the last pack's names.
            _script = PackNames.None;
            _read = reading.Value;
            _sent = reading;

            return _script;
        }
    }

    private static IEnumerable<(string English, string Pack)> Lines(Il2CppSystem.Collections.Generic.Dictionary<string, string> english, Il2CppSystem.Collections.Generic.Dictionary<string, string> pack)
    {
        foreach (var line in pack)
        {
            if (line.Key is { } key && line.Value is { } text && english.TryGetValue(key, out var en) && en != null) yield return (en, text);
        }
    }
}

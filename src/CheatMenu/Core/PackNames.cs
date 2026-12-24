using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using ExiledToolkit.Web;

namespace CheatMenu.Core;

/// <summary>
/// The names of the game's items, buffs, rewards and so on as the player's translation pack writes them. The menu's
/// tables (items.js, gamedata.js, pickers.js) hold only English and Chinese, so this finds the pack's text for each
/// English name they hold and hands the page the pairs.
/// </summary>
public static class PackNames
{
    /// <summary>The files with the game's names in them.</summary>
    public static readonly string[] Files = { "items.js", "gamedata.js", "pickers.js" };

    /// <summary>Where the page keeps the names.</summary>
    public const string Target = "window.__slcheatmenuNames";

    /// <summary>What the page is sent when no pack is in use.</summary>
    public const string None = Target + "={};";

    // The longest name tools/cheatmenu-pickers.py writes before it cuts it short.
    private const int LongestName = 60;

    private static readonly Regex Quoted = new("\"((?:[^\"\\\\\\n]|\\\\.)*)\"", RegexOptions.CultureInvariant);
    private static readonly Regex Tags = new("<[^>]*>|\\{[^}]*\\}", RegexOptions.CultureInvariant);
    private static readonly char[] Space = { ' ', '\t', '\r', '\n', '\u00a0' };

    /// <summary>Every line in double quotes in the page's tables: the English names, and some that never match.</summary>
    public static HashSet<string> Wanted(IEnumerable<string> scripts)
    {
        var wanted = new HashSet<string>(StringComparer.Ordinal);

        foreach (var script in scripts)
        {
            foreach (Match match in Quoted.Matches(script)) wanted.Add(Unescape(match.Groups[1].Value));
        }

        wanted.Remove("");

        return wanted;
    }

    /// <summary>
    /// The script that gives the page its names. The first of two lines with the same English wins, and a line the pack
    /// leaves in English is left out.
    /// </summary>
    /// <param name="wanted">The English the page has (<see cref="Wanted"/>).</param>
    /// <param name="lines">The game's English next to the pack's text for the same line.</param>
    public static string Script(ISet<string> wanted, IEnumerable<(string English, string Pack)> lines)
    {
        var names = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var (english, pack) in lines)
        {
            if (string.IsNullOrWhiteSpace(english) || string.IsNullOrWhiteSpace(pack) || pack == english) continue;

            // A description is kept as the game has it; a name is cleaned up first, and cut when it is long.
            if (wanted.Contains(english)) names.TryAdd(english, pack);

            var clean = Clean(english);
            var key = wanted.Contains(clean) ? clean : Cut(clean.Replace('\u00b7', '-'));

            if (key.Length > 0 && wanted.Contains(key) && Clean(pack) is { Length: > 0 } text) names.TryAdd(key, text);
        }

        if (names.Count == 0) return None;

        var script = new StringBuilder(Target).Append("={");

        script.Append(string.Join(",", names.Select(name => JsText.Literal(name.Key) + ":" + JsText.Literal(name.Value))));

        return script.Append("};").ToString();
    }

    /// <summary>The game's text without its color tags, value slots, line breaks and zero-width spaces, as the tools that write the tables clean it.</summary>
    public static string Clean(string text)
    {
        if (text.IndexOf('<') >= 0 || text.IndexOf('{') >= 0) text = Tags.Replace(text, "");

        text = text.Replace("\\n", " ").Replace("\u200b", "").Replace("\u200c", "").Replace("\u200d", "").Replace("\u2060", "").Replace("\ufeff", "");

        return string.Join(" ", text.Split(Space, StringSplitOptions.RemoveEmptyEntries));
    }

    private static string Cut(string name) =>
        name.Length <= LongestName ? name : name.Substring(0, LongestName - 3).TrimEnd(' ', ',', '.', ';', ':') + "...";

    private static string Unescape(string text) => text.IndexOf('\\') < 0 ? text : text.Replace("\\n", "\n").Replace("\\\"", "\"").Replace("\\/", "/").Replace("\\\\", "\\");
}

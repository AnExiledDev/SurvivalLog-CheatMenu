using System.Linq;
using CheatMenu.Core;
using Xunit;

namespace CheatMenu.Tests;

public class PackNamesTests
{
    private static string Script(params (string English, string Pack)[] lines) =>
        PackNames.Script(PackNames.Wanted(new[] { "x = [[1,\"Hamburger\",\"Say \\\"hi\\\"\"],[2,\"First line.\\nSecond line.\"],[3,\"" + LongCut + "\"]];" }), lines);

    private const string LongCut = "aaaaaaaaaa bbbbbbbbbb cccccccccc dddddddddd eeeeeeeeee ff...";

    [Fact]
    public void Only_names_the_page_has_are_sent()
    {
        Assert.Equal("window.__slcheatmenuNames={\"Hamburger\":\"Burger-RU\"};", Script(("Hamburger", "Burger-RU"), ("Not on the page", "Nope")));
    }

    [Fact]
    public void Tags_and_hidden_spaces_do_not_stop_a_match()
    {
        Assert.Equal("window.__slcheatmenuNames={\"Hamburger\":\"Burger-RU\"};", Script(("<color=#fff>Ham\u200bburger</color> {0}", "<b>Burger-RU</b> {0}")));
    }

    [Fact]
    public void A_name_the_table_cut_short_still_matches()
    {
        Assert.Contains("Long-RU", Script(("aaaaaaaaaa bbbbbbbbbb cccccccccc dddddddddd eeeeeeeeee ffgggggggg", "Long-RU")));
    }

    [Fact]
    public void A_description_with_line_breaks_keeps_them()
    {
        Assert.Contains("One.\\u000aTwo.", Script(("First line.\nSecond line.", "One.\nTwo.")));
    }

    [Fact]
    public void The_first_line_wins_and_an_untranslated_one_is_skipped()
    {
        Assert.Equal("window.__slcheatmenuNames={\"Hamburger\":\"A\"};", Script(("Hamburger", "Hamburger"), ("Hamburger", "A"), ("Hamburger", "B")));
        Assert.Equal(PackNames.None, Script(("Hamburger", "Hamburger")));
    }

    [Fact]
    public void The_shipped_tables_give_the_item_names()
    {
        var wanted = PackNames.Wanted(PackNames.Files.Select(LogicTests.Web));

        Assert.Contains("Hamburger", wanted);
        Assert.Contains("Encumbered", wanted);
    }
}

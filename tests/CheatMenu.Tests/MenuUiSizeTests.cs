using System.Globalization;
using System.Text.RegularExpressions;
using CheatMenu.Core;
using Jint;
using Xunit;

namespace CheatMenu.Tests;

/// <summary>
/// The menu follows Exiled's Toolkit's UI size: the shipped bundle hands the Toolkit its window, run in Jint on a fake
/// game page (PageFake.js) with the Toolkit's own page API (api.js), which the game may run before or after the menu.
/// The stage under the window fills the screen at any size, so handing it over would never let the window be fitted;
/// the window itself is what is zoomed and what must fit.
/// </summary>
public class MenuUiSizeTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_window_is_handed_over_once_and_fitted_to_the_screen_whichever_script_runs_first(bool isToolkitFirst)
    {
        var page = new Page(isToolkitFirst);

        if (!isToolkitFirst) page.LoadToolkit();

        Assert.Equal(1, page.Number("handed.length"));
        Assert.Equal(1, page.Number("handed.filter(function (h) { return h.options.mod === 'CheatMenu'; }).length"));
        Assert.True(page.Bool("handed[0].el === menuRoot().querySelector('#cm')"));
        Assert.True(page.Bool("!handed[0].options || handed[0].options.fit !== false"));
    }

    [Fact]
    public void Before_the_Toolkit_s_UI_size_script_loads_the_window_waits_for_it()
    {
        var page = new Page(before: "delete window.ExiledUi");

        Assert.Equal(1, page.Number("window.__exiledUiWait.length"));
        Assert.True(page.Bool("window.__exiledUiWait[0][0] === menuRoot().querySelector('#cm')"));
        Assert.Equal("CheatMenu", page.Text("window.__exiledUiWait[0][1].mod"));
    }

    /// <summary>
    /// The plugin closes the menu when the page says it is ready, and every message goes through the Toolkit's bridge,
    /// so the page says it once the Toolkit's page API is there, and only once.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_page_says_it_is_ready_once_the_Toolkit_is_there(bool isToolkitFirst)
    {
        var page = new Page(isToolkitFirst);
        var ready = "posted.filter(function (m) { return m === '" + PageCommand.Prefix + "ready'; }).length";

        if (!isToolkitFirst)
        {
            Assert.Equal(0, page.Number("posted.length"));
            page.LoadToolkit();
        }

        Assert.Equal(1, page.Number(ready));
    }

    /// <summary>The game's Chinese font goes in the page once, so the menu's Chinese text uses it.</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_game_s_font_is_put_in_the_page_once(bool isToolkitFirst)
    {
        var page = new Page(isToolkitFirst);

        if (!isToolkitFirst) page.LoadToolkit();

        Assert.Equal(1, page.Number("headStyles('slcheatmenu-fonts').length"));
        Assert.True(page.Bool("headStyles('slcheatmenu-fonts')[0].textContent.indexOf('file:///D:/Game/WebUI/Res/GameResult/SourceHanSansSC-Regular-2.otf') >= 0"));
    }

    /// <summary>
    /// Zoom scales a window's pixel offsets but not its percentages, so a window placed by pixels drifts off center as
    /// it grows. Its left and top must be 50% less half its size to stay centered on the 1920x1080 stage at any zoom.
    /// </summary>
    [Fact]
    public void The_window_is_centered_on_the_stage_by_half_its_size_so_a_zoom_keeps_it_centered()
    {
        var rule = Regex.Match(LogicTests.Web("menu.css"), @"(?m)^#cm \{(?<body>[^}]*)\}").Groups["body"].Value;

        double Px(string property) => double.Parse(Regex.Match(rule, $@"(?<![-\w]){property}: (?<n>\d+(\.\d+)?)px").Groups["n"].Value, CultureInfo.InvariantCulture);

        double HalfOff(string property)
        {
            var calc = Regex.Match(rule, $@"(?<![-\w]){property}: calc\(50% - (?<n>\d+(\.\d+)?)px\)");

            Assert.True(calc.Success, $"#cm {property} is not calc(50% - Npx)");

            return double.Parse(calc.Groups["n"].Value, CultureInfo.InvariantCulture);
        }

        Assert.Equal(Px("width") / 2, HalfOff("left"));
        Assert.Equal(Px("height") / 2, HalfOff("top"));
    }

    /// <summary>
    /// The game gives keys to the web UI only while it is told a text box is in use; without that the search box
    /// cannot be typed in. A focused text box asks for the keyboard and gives it back on leaving; a button does not.
    /// </summary>
    [Fact]
    public void A_text_box_asks_for_the_keyboard_while_it_has_focus_and_a_button_does_not()
    {
        var page = new Page();
        var focus = "posted.filter(function (m) { return m.indexOf('|focus|') >= 0; }).join(',')";

        page.Run("posted.length = 0; var box = document.createElement('input'); menuHost().fire('focusin', box)");
        Assert.Equal(PageCommand.Prefix + "focus|1", page.Text(focus));

        page.Run("menuHost().fire('focusout', box)");
        Assert.Equal(PageCommand.Prefix + "focus|1," + PageCommand.Prefix + "focus|0", page.Text(focus));

        page.Run("posted.length = 0; var b = document.createElement('button'); var tick = document.createElement('input'); tick.type = 'checkbox'; menuHost().fire('focusin', b); menuHost().fire('focusin', tick)");
        Assert.Equal("", page.Text(focus));
    }

    /// <summary>
    /// The shipped bundle on PageFake.js, after the Toolkit's page API when <paramref name="isToolkitFirst"/> (else call
    /// <see cref="LoadToolkit"/>); <paramref name="before"/> runs after the fake page.
    /// </summary>
    private sealed class Page
    {
        private readonly Engine _engine = new();

        public Page(bool isToolkitFirst = true, string? before = null)
        {
            _engine.Execute(Resource("CheatMenu.Tests.PageFake.js"));
            if (before != null) _engine.Execute(before);
            if (isToolkitFirst) LoadToolkit();
            // As WebPage sends it: the words, then the Toolkit's text.js ahead of the bundle.
            _engine.Execute(MenuTexts.Words.ScriptForBoth());
            _engine.Execute(Resource("ExiledToolkit.text.js"));
            _engine.Execute(PageBundle.Join(LogicTests.Web));
        }

        public void LoadToolkit() => _engine.Execute(Resource("ExiledToolkit.api.js"));

        public int Number(string expression) => (int)_engine.Evaluate($"Number({expression})").AsNumber();

        public void Run(string script) => _engine.Execute(script);

        public string Text(string expression) => _engine.Evaluate($"String({expression})").AsString();

        public bool Bool(string expression) => _engine.Evaluate($"!!({expression})").AsBoolean();

        private static string Resource(string name)
        {
            using var stream = typeof(MenuUiSizeTests).Assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException(name + " is not embedded in the test assembly");
            using var reader = new StreamReader(stream);

            return reader.ReadToEnd();
        }
    }
}

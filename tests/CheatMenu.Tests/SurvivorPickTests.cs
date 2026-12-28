using CheatMenu.Core;
using Xunit;

namespace CheatMenu.Tests;

public class SurvivorPickTests
{
    /// <summary>
    /// A trip gives every survivor a new id but stays in the same save. If the pick were kept, god mode and the stat
    /// rows would change a survivor that no longer exists, and every try would add a line to the handler's log.
    /// </summary>
    [Fact]
    public void A_trip_in_the_same_save_clears_the_pick()
    {
        var pick = new SurvivorPick();
        pick.ShouldClear(1);
        pick.ShouldClear(1);

        pick.MapStarted();

        Assert.True(pick.ShouldClear(1));
    }

    [Fact]
    public void Loading_another_save_clears_the_pick_even_without_a_map_start()
    {
        var pick = new SurvivorPick();
        pick.ShouldClear(1);

        Assert.True(pick.ShouldClear(2));
    }

    [Fact]
    public void The_pick_is_cleared_once_then_kept_while_playing_on()
    {
        var pick = new SurvivorPick();
        pick.ShouldClear(1);
        pick.MapStarted();
        pick.ShouldClear(1);

        Assert.False(pick.ShouldClear(1));
        Assert.False(pick.ShouldClear(1));
    }

    [Fact]
    public void The_first_frame_seen_clears_nothing()
    {
        var pick = new SurvivorPick();

        Assert.False(pick.ShouldClear(3));
    }
}

public class GmLogCapTests
{
    /// <summary>With the panel shut the handler's log only grows, and it goes to the page in one message.</summary>
    [Theory]
    [InlineData(0, 0)]
    [InlineData(120, 0)]
    [InlineData(121, 1)]
    [InlineData(5000, 4880)]
    public void Only_the_lines_the_panel_can_show_are_kept(int count, int dropped)
    {
        Assert.Equal(dropped, GmLogCap.LinesToDrop(count));
    }
}

using CheatMenu.Core;
using Xunit;

namespace CheatMenu.Tests;

public class CookFuelTests
{
    [Fact]
    public void The_cheat_keeps_what_the_burning_slot_had_already_burned()
    {
        // A 10 unit slot 60% burned (needed 6, counted 0). The cook goes on to need 8 while the cheat is on.
        var consumed = CookFuel.Consumed(needed: 8f, consumed: 0f, burnedSoFar: 6f);

        // The game burns needed minus consumed from the slot: still 6, so the slot is neither refilled nor burned more.
        Assert.Equal(6f, 8f - consumed);
    }

    [Fact]
    public void The_count_never_goes_down()
    {
        Assert.Equal(5f, CookFuel.Consumed(needed: 4f, consumed: 5f, burnedSoFar: 0f));
    }
}

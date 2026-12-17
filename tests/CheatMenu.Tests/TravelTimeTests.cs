using CheatMenu.Core;
using Xunit;

namespace CheatMenu.Tests;

public class TravelTimeTests
{
    [Fact]
    public void Instant_travel_makes_a_trip_on_foot_take_no_time()
    {
        // On foot the game ignores the travel attribute and keeps the full time (1).
        Assert.Equal(0f, TravelTime.Coeff(gameCoeff: 1f, reduceRatio: 1f));
    }

    [Fact]
    public void Without_the_cheat_the_game_keeps_its_own_travel_time()
    {
        Assert.Equal(1f, TravelTime.Coeff(gameCoeff: 1f, reduceRatio: 0f));
        Assert.Equal(0.6f, TravelTime.Coeff(gameCoeff: 0.6f, reduceRatio: 0f));
    }

    [Fact]
    public void A_talent_that_only_shortens_vehicle_trips_does_not_change_walking()
    {
        Assert.Equal(1f, TravelTime.Coeff(gameCoeff: 1f, reduceRatio: 0.2f));
    }
}

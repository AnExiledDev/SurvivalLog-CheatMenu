namespace CheatMenu.Core;

/// <summary>
/// Instant travel sets the survivor's vehicle travel attribute to 1. The game only reads that attribute when the
/// survivor owns a vehicle, so a trip on foot still took its full time.
/// </summary>
public static class TravelTime
{
    /// <summary>The game's time multiplier for a trip, or 0 while Instant travel is on.</summary>
    public static float Coeff(float gameCoeff, float reduceRatio) => reduceRatio >= 1f ? 0f : gameCoeff;
}

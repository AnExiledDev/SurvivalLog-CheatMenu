namespace CheatMenu.Core;

/// <summary>
/// The stove burns fuel by how far the cook has got. Each update it burns the gap between how much fuel the cook so
/// far needs and ConsumedFuelCapacity, and that gap is also how much of the first fuel slot is already burned. While
/// No fuel use is on, the count follows the cook but keeps that gap, so turning the cheat off neither burns the
/// skipped fuel in one go nor refills the slot that was burning.
/// </summary>
public static class CookFuel
{
    /// <summary>ConsumedFuelCapacity for a skipped burn. burnedSoFar is the first slot's burn progress times its size.</summary>
    public static float Consumed(float needed, float consumed, float burnedSoFar)
    {
        var kept = needed - burnedSoFar;

        return kept > consumed ? kept : consumed;
    }
}

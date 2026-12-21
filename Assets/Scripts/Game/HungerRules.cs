using UnityEngine;

/// <summary>
/// The rules of hunger, with no Unity objects, so they can be tested. The design: "hunger, when the food is under a quarter:
/// the fall of the hope with time is doubled". Hunger never kills.
/// </summary>
public static class HungerRules
{
    public const float Full = 100f;

    // The design: under a quarter.
    private const float HungryUnder = 25f;

    // The design: doubled.
    private const float HopeDrainWhenHungry = 2f;
    private const float NormalHopeDrain = 1f;

    public static bool IsHungry(float food)
    {
        return food < HungryUnder;
    }

    /// <summary>How many times faster time takes the hope away.</summary>
    public static float HopeDrainTimes(float food)
    {
        return IsHungry(food) ? HopeDrainWhenHungry : NormalHopeDrain;
    }

    /// <summary>The food that is left after some seconds. It never goes below zero.</summary>
    public static float After(float food, float lostPerMinute, float seconds)
    {
        return Mathf.Max(0f, food - lostPerMinute * seconds / Waves.SecondsPerMinute);
    }
}

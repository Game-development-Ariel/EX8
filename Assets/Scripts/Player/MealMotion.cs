using UnityEngine;

/// <summary>
/// The movement of a meal in the hero's hand, with no Unity objects, so it can be tested: the hand goes up to the mouth,
/// stays there for the mouthfuls, and goes down. All the times are parts of the whole meal, from 0 to 1.
/// </summary>
public static class MealMotion
{
    // The part of the meal in which the hand goes up, and the same part at the end in which it goes down.
    private const float HandMoves = 0.18f;

    // How far the food moves toward the mouth at every mouthful, in meters.
    private const float PushLength = 0.02f;

    // The size of the food after the last mouthful, as a part of its first size.
    private const float SmallestSize = 0.45f;

    /// <summary>How close the hand is to the mouth: 0 is down, 1 is at the mouth.</summary>
    public static float Raised(float partOfMeal)
    {
        float up = partOfMeal / HandMoves;
        float down = (1f - partOfMeal) / HandMoves;
        return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(up, down)));
    }

    /// <summary>How many of the mouthfuls were already taken. They come one after another while the hand is at the mouth.</summary>
    public static int Mouthfuls(float partOfMeal, int count)
    {
        float atTheMouth = (partOfMeal - HandMoves) / (1f - HandMoves - HandMoves);
        return Mathf.Clamp(Mathf.FloorToInt(atTheMouth * (count + 1)), 0, count);
    }

    /// <summary>One soft push toward the mouth for every mouthful, in meters.</summary>
    public static float Push(float partOfMeal, int count)
    {
        return Raised(partOfMeal) * PushLength * Mathf.Abs(Mathf.Sin(partOfMeal * (count + 1) * Mathf.PI));
    }

    /// <summary>How big the food still is, from 1 before the first mouthful to its smallest size after the last.</summary>
    public static float SizeLeft(int mouthfuls, int count)
    {
        return Mathf.Lerp(1f, SmallestSize, (float)mouthfuls / count);
    }
}

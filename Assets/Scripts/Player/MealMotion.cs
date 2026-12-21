using UnityEngine;

/// <summary>
/// The movement of a meal in the hero's hand, with no Unity objects, so it can be tested: the hand goes up to the mouth,
/// stays there for the mouthfuls, and goes down. All the times are parts of the whole meal, from 0 to 1.
/// </summary>
public static class MealMotion
{
    // The part of the meal in which the hand goes up, and the same part at the end in which it goes down.
    private const float HandMoves = 0.18f;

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

    /// <summary>How big the food in his hand still is, from 1 before the first mouthful to smallest after the last.</summary>
    public static float SizeLeft(int mouthfuls, int count, float smallest)
    {
        return Mathf.Lerp(1f, smallest, (float)mouthfuls / count);
    }
}

using UnityEngine;

/// <summary>A range of two numbers is written in the Inspector as a Vector2: the smallest and the biggest. This picks a number in it.</summary>
public static class RandomRange
{
    /// <summary>A random number between the two.</summary>
    public static float Random(this Vector2 range)
    {
        return UnityEngine.Random.Range(range.x, range.y);
    }
}

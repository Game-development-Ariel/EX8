using UnityEngine;

/// <summary>The rule of what a guard wants to do next, with no Unity objects, so it can be tested.</summary>
public static class GuardChoice
{
    // Something he did just now is still worth this part, so nothing is ever impossible.
    private const float LeastWish = 0.1f;

    // At the biggest worry, going to look is worth this many times more on top of what it is worth.
    private const float WorryLooksAround = 2f;

    /// <summary>
    /// How much he wants an activity now: what he likes, more when he has not done it for long, less when it is far.
    /// A worried guard doesn't rest, and wants to go and look. luck is a random number, so he can't be fully known.
    /// </summary>
    public static float Wish(float liking, bool isRest, float worry, float secondsSince, float secondsToMiss, float distance, float farDistance, float luck)
    {
        float mood = isRest ? 1f - worry : 1f + WorryLooksAround * worry;
        float missed = LeastWish + Mathf.Clamp01(secondsSince / secondsToMiss);
        return mood * liking * missed / (1f + distance / farDistance) * luck;
    }
}

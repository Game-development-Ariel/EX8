using UnityEngine;

/// <summary>
/// The rules of the hero's heart: fear rises fast and calms down slowly, and it makes every beat come sooner, louder and a little higher.
/// It has no Unity objects, so it can be tested.
/// </summary>
public static class HeartRules
{
    // How fast the fear follows the danger, per second.
    private const float RisesPerSecond = 3f;
    private const float CalmsPerSecond = 0.4f;

    private const float SecondsInMinute = 60f;
    private const float SlowBeatsPerMinute = 56f;
    private const float FastBeatsPerMinute = 148f;

    // Under this much fear he doesn't hear his heart.
    private const float HeardFrom = 0.15f;
    private const float LoudestVolume = 0.5f;
    private const float FearWithNoVolume = 0.1f;
    private const float HigherWithFear = 0.25f;

    // In a chase the drums of the music are the heart, so it is silent until this part of the chase is left.
    private const float DrumsUntil = 0.5f;

    public static float NextFear(float fear, float danger, float seconds)
    {
        return Mathf.MoveTowards(fear, danger, (danger > fear ? RisesPerSecond : CalmsPerSecond) * seconds);
    }

    public static bool IsHeard(HeardMoment moment, float fear, float chase)
    {
        return fear > HeardFrom && chase <= DrumsUntil && !moment.IsBeaten && !moment.HasVerse;
    }

    public static float SecondsToNextBeat(float fear)
    {
        return SecondsInMinute / Mathf.Lerp(SlowBeatsPerMinute, FastBeatsPerMinute, fear);
    }

    public static float Volume(float fear)
    {
        return Mathf.Max(0f, LoudestVolume * (fear - FearWithNoVolume));
    }

    public static float Pitch(float fear)
    {
        return 1f + HigherWithFear * fear;
    }
}

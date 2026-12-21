/// <summary>
/// The rhythm of the hero's hands while he moves stones: when a stroke hits, and what is heard after it.
/// It has no Unity objects, so it can be tested.
/// </summary>
public static class StrokeRhythm
{
    /// <summary>What is heard a moment after a stroke. Never two things together.</summary>
    public enum After
    {
        Nothing,
        Fall,
        Breath,
    }

    /// <summary>
    /// True when a stroke hits between two moments. hitPart is the part of a stroke's time that passes before it hits.
    /// The rhythm is counted from the game's time and not from the first stroke, so the hands and the sound can share it.
    /// </summary>
    public static bool Hits(float timeBefore, float timeNow, float secondsPerStroke, float hitPart)
    {
        float before = Part(timeBefore, secondsPerStroke);
        float now = Part(timeNow, secondsPerStroke);
        return before < hitPart && now >= hitPart;
    }

    /// <summary>His breath once in some strokes, and earth that falls once in some others. strokeNumber starts from 1.</summary>
    public static After WhatFollows(int strokeNumber, int strokesPerBreath, int strokesPerFall)
    {
        if (strokeNumber % strokesPerBreath == 0)
        {
            return After.Breath;
        }
        return strokeNumber % strokesPerFall == 0 ? After.Fall : After.Nothing;
    }

    private static float Part(float time, float secondsPerStroke)
    {
        return time % secondsPerStroke / secondsPerStroke;
    }
}

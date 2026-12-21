using UnityEngine;

/// <summary>
/// One stroke of the spade, with no Unity objects, so it can be tested: he pulls back slowly, strikes fast, and pulls out with the earth.
/// A part is where he is in the stroke, from 0 to 1.
/// </summary>
public static class SpadeStroke
{
    private const float Seconds = 0.86f;
    // The part of the stroke in which he stops pulling back, and the part in which the spade is in.
    private const float BackUntil = 0.35f;
    private const float InAt = 0.5f;
    private const float PullsBack = 0.5f;
    // He turns the spade a little while he pulls it out, in radians.
    private const float MostTwist = 0.25f;

    /// <summary>Where in a stroke he is at this moment.</summary>
    public static float PartAt(float time)
    {
        return Mathf.Repeat(time, Seconds) / Seconds;
    }

    /// <summary>How far the spade is: 1 is in the earth, 0 is in its place, and below 0 is pulled back.</summary>
    public static float Strike(float part)
    {
        if (part < BackUntil)
        {
            return -PullsBack * part / BackUntil;
        }
        return part < InAt
            ? Mathf.Lerp(-PullsBack, 1f, Mathf.InverseLerp(BackUntil, InAt, part))
            : Mathf.InverseLerp(1f, InAt, part);
    }

    /// <summary>How much the spade is turned around itself, in radians: only on the way out.</summary>
    public static float Twist(float part)
    {
        return part > InAt ? MostTwist * Waves.Sine(part - InAt) : 0f;
    }

    /// <summary>True when the spade hit between the last frame and this one.</summary>
    public static bool Landed(float partBefore, float part)
    {
        return part >= InAt && partBefore < InAt;
    }
}

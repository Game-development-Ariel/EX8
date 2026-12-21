using UnityEngine;

/// <summary>
/// The math of the guard's eyes, apart from Unity's objects so it can be tested: is a place inside the flashlight's cone,
/// and how the exposure fills while the hero is seen and empties when he is not.
/// </summary>
public static class GuardSight
{
    // A light's spot angle is the full width of its cone, so half of it is allowed to each side of the middle.
    private const float SidesOfTheCone = 2f;

    /// <summary>True when the place is within the range of the light and inside its cone. Walls are checked elsewhere.</summary>
    public static bool InCone(Vector3 lightForward, Vector3 toPlace, float range, float spotAngle)
    {
        if (toPlace.magnitude > range)
        {
            return false; // Too far.
        }
        return Vector3.Angle(lightForward, toPlace) <= spotAngle / SidesOfTheCone;
    }

    /// <summary>
    /// The exposure after one frame. While seen it fills, in secondsNear right in front of the guard and in secondsFar at the far end
    /// of the light (farPart says where the hero is between them, 0 to 1). While not seen it empties in secondsToForget. It stays between 0 and 1.
    /// </summary>
    public static float NextExposure(float exposure, bool seen, float farPart, float secondsNear, float secondsFar, float secondsToForget, float deltaTime)
    {
        if (seen)
        {
            exposure += deltaTime / Mathf.Lerp(secondsNear, secondsFar, farPart);
        }
        else
        {
            exposure -= deltaTime / secondsToForget;
        }
        return Mathf.Clamp01(exposure);
    }

    /// <summary>True for someone close to the guard who is in front of him or beside him, and not behind his back.</summary>
    public static bool Feels(Vector3 forward, Vector3 toPlace, float distance)
    {
        return toPlace.magnitude <= distance && Vector3.Dot(forward, toPlace) >= 0f;
    }

    /// <summary>The way a direction faces, in degrees around the up axis: 0 is north, 90 is east.</summary>
    public static float FacingOf(Vector3 direction)
    {
        return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
    }
}

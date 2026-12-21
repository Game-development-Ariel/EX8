using UnityEngine;

/// <summary>
/// How a sound gets weaker with distance: full until the near distance, and after it weaker and weaker without an end.
/// The volume is counted here and not by the AudioSource, so it is the same in the editor and in the browser.
/// </summary>
public static class SoundFalloff
{
    /// <summary>The part of the volume that is left, from 0 to 1. Distances are in meters, and a bigger rate falls faster.</summary>
    public static float At(float distance, float near, float rate)
    {
        return near / (near + rate * (Mathf.Max(distance, near) - near));
    }
}

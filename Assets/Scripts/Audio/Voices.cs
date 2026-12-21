using UnityEngine;

/// <summary>A few AudioSources that take turns, so a sound that starts doesn't cut the end of the one before it.</summary>
public class Voices : MonoBehaviour
{
    [Tooltip("The sources that take turns")]
    [SerializeField] private AudioSource[] sources = new AudioSource[0];

    private int last;

    /// <summary>A source that is free now, or the one that was used longest ago when all are busy.</summary>
    public AudioSource Next()
    {
        for (int i = 1; i <= sources.Length; i++)
        {
            // % wraps around: after the last source comes the first.
            int index = (last + i) % sources.Length;
            if (!sources[index].isPlaying)
            {
                last = index;
                return sources[index];
            }
        }
        last = (last + 1) % sources.Length;
        return sources[last];
    }
}

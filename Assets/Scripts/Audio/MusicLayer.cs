using System;
using UnityEngine;

/// <summary>
/// One layer of the music. It plays in a loop all the time, and only its volume changes. A layer can have a second copy of the same music
/// that sounds as if it comes from behind a wall: the browser can't do that while the game runs, so the two copies play together
/// and the volume moves from one to the other.
/// </summary>
[Serializable]
public class MusicLayer
{
    [SerializeField] private AudioSource open;

    [Tooltip("The same music, muffled. Can be empty")]
    [SerializeField] private AudioSource muffled;

    [Tooltip("About how many seconds the layer needs to become loud or quiet")]
    [SerializeField] private float fadeSeconds = 2f;

    private float volume;

    /// <summary>True when the recordings can start right now. In a browser they load for a moment after the scene started.</summary>
    public bool IsLoaded => IsReady(open) && (muffled == null || IsReady(muffled));

    /// <summary>Asks for the recordings, so all the layers can start together.</summary>
    public void Load()
    {
        open.clip.LoadAudioData();
        if (muffled != null)
        {
            muffled.clip.LoadAudioData();
        }
    }

    /// <summary>Starts the loop at an exact moment of the sound system's clock, still silent.</summary>
    public void StartAt(double moment)
    {
        Start(open, moment);
        if (muffled != null)
        {
            Start(muffled, moment);
        }
    }

    /// <summary>Moves toward the wanted volume. muffledPart: 0 is open, and 1 is behind a wall.</summary>
    public void Follow(float wanted, float muffledPart, float seconds)
    {
        Follow(wanted, muffledPart, fadeSeconds, seconds);
    }

    /// <summary>The same, in another number of seconds than its own.</summary>
    public void Follow(float wanted, float muffledPart, float inSeconds, float seconds)
    {
        volume = MusicMix.Follow(volume, wanted, inSeconds, seconds);
        if (muffled == null)
        {
            open.volume = volume;
            return;
        }
        open.volume = volume * (1f - muffledPart);
        muffled.volume = volume * muffledPart;
    }

    private static bool IsReady(AudioSource source)
    {
        return source.clip.loadState != AudioDataLoadState.Loading && source.clip.loadState != AudioDataLoadState.Unloaded;
    }

    private static void Start(AudioSource source, double moment)
    {
        source.volume = 0f;
        source.PlayScheduled(moment);
    }
}

using System;
using UnityEngine;

/// <summary>
/// A few recordings of the same kind of sound (a scrape, a knock, a breath), played so that no two sound the same:
/// each time another recording is picked, a little higher or lower.
/// </summary>
[Serializable]
public class SoundSet
{
    [Tooltip("The recordings. One is picked each time, and never the same one twice in a row")]
    [SerializeField] private AudioClip[] clips = new AudioClip[0];

    [Tooltip("How loud the sound is played, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.5f;

    [Tooltip("How much lower and higher than recorded the sound can be played. 0.06 is six percent each way")]
    [Range(0f, 0.5f)]
    [SerializeField] private float pitchChange;

    private int last = -1;

    /// <summary>
    /// Plays one of the recordings on the source, after a delay in seconds. It replaces what the source was playing.
    /// volumePart is how much of the volume is left (a step far away), and pitch makes it higher (above 1) or lower.
    /// </summary>
    public void Play(AudioSource source, float delay = 0f, float volumePart = 1f, float pitch = 1f)
    {
        if (clips.Length == 0)
        {
            return; // No recordings were given: this sound is silent.
        }
        int index = UnityEngine.Random.Range(0, clips.Length);
        if (index == last)
        {
            // % wraps around: the one after the last is the first.
            index = (index + 1) % clips.Length;
        }
        last = index;
        Play(clips[index], source, delay, volumePart, pitch);
    }

    /// <summary>Plays the recording with this number and not a random one, for a sound that has an order. After the last comes the first.</summary>
    public void PlayNumber(int number, AudioSource source)
    {
        if (clips.Length > 0)
        {
            Play(clips[number % clips.Length], source, 0f, 1f, 1f);
        }
    }

    private void Play(AudioClip clip, AudioSource source, float delay, float volumePart, float pitch)
    {
        source.clip = clip;
        source.pitch = pitch * (1f + UnityEngine.Random.Range(-pitchChange, pitchChange));
        source.volume = volume * volumePart;
        source.PlayDelayed(delay);
    }
}

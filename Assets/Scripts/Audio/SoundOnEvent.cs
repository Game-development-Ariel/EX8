using UnityEngine;

/// <summary>Plays one sound when an event is raised. For example the water sound when the bottle is taken.</summary>
[RequireComponent(typeof(AudioSource))]
public class SoundOnEvent : MonoBehaviour
{
    [SerializeField] private GameEvent gameEvent;
    [SerializeField] private AudioClip clip;

    [Tooltip("The volume of the sound, from 0 (silent) to 1 (full)")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.6f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        gameEvent.Subscribe(Play);
    }

    private void OnDisable()
    {
        gameEvent.Unsubscribe(Play);
    }

    private void Play()
    {
        source.PlayOneShot(clip, volume);
    }
}

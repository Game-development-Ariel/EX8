using UnityEngine;

/// <summary>The quiet hum of a security camera. It is heard only close to it, and it stops with the power, in a prayer and in a chase.</summary>
[RequireComponent(typeof(AudioSource))]
public class CameraHum : MonoBehaviour
{
    [SerializeField] private HeroEars ears;

    [Tooltip("Where the hero hears from: his head")]
    [SerializeField] private Transform listener;

    [Tooltip("Up to this distance, in meters, the hum is at its loudest")]
    [SerializeField] private float near = 1.2f;

    [Tooltip("How fast it gets weaker after that")]
    [SerializeField] private float falloffRate = 1.6f;

    [Tooltip("About how many seconds the hum needs to start and to stop")]
    [SerializeField] private float fadeSeconds = 0.5f;

    private AudioSource source;
    private float volume;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.volume = 0f;
        source.Play();
    }

    private void Update()
    {
        volume = MusicMix.Follow(volume, MusicMix.CameraHum(ears.Now, ears.Chase), fadeSeconds, Time.unscaledDeltaTime);
        source.volume = volume * SoundFalloff.At(Vector3.Distance(transform.position, listener.position), near, falloffRate);
    }
}

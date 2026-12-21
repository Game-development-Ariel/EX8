using UnityEngine;

/// <summary>The hero's heartbeat. It is silent when he is safe, and gets louder and faster as the danger grows.</summary>
[RequireComponent(typeof(AudioSource))]
public class Heartbeat : MonoBehaviour
{
    [SerializeField] private DangerMeter danger;

    [Tooltip("The volume of the heartbeat at full danger, from 0 (silent) to 1 (full)")]
    [Range(0f, 1f)]
    [SerializeField] private float loudestVolume = 0.9f;

    [Tooltip("How much faster the heart beats at full danger. 1.4 means 40% faster")]
    [SerializeField] private float fastestPitch = 1.4f;

    [Tooltip("How fast the volume follows the danger, per second. The heart calms down slowly")]
    [SerializeField] private float riseSpeed = 3f;
    [SerializeField] private float calmSpeed = 0.4f;

    private AudioSource source;
    private float level;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.volume = 0f;
    }

    private void Update()
    {
        float speed = danger.Danger > level ? riseSpeed : calmSpeed;
        level = Mathf.MoveTowards(level, danger.Danger, speed * Time.deltaTime);
        source.volume = level * loudestVolume;
        source.pitch = Mathf.Lerp(1f, fastestPitch, level);

        // The loop plays only while there is something to hear.
        if (level > 0f && !source.isPlaying)
        {
            source.Play();
        }
        else if (level <= 0f && source.isPlaying)
        {
            source.Stop();
        }
    }
}

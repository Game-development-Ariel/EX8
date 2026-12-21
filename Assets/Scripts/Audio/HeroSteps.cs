using UnityEngine;

/// <summary>
/// Plays a soft step sound every time the hero's foot lands (see HeadBob). In a level where he can crawl,
/// his hands on the earth have a sound of their own.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class HeroSteps : MonoBehaviour
{
    [SerializeField] private HeadBob headBob;

    [Tooltip("One of these is picked at random for every step")]
    [SerializeField] private AudioClip[] steps;

    [Tooltip("The volume of a step, from 0 (silent) to 1 (full)")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.3f;

    [Tooltip("The same for a hand on the ground while he crawls. Empty where nobody crawls")]
    [SerializeField] private AudioClip[] crawls = new AudioClip[0];

    [Tooltip("The volume of a hand on the ground, from 0 (silent) to 1 (full)")]
    [Range(0f, 1f)]
    [SerializeField] private float crawlVolume = 0.07f;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        headBob.StepLanded += PlayStep;
    }

    private void OnDisable()
    {
        headBob.StepLanded -= PlayStep;
    }

    private void PlayStep()
    {
        if (headBob.IsLow && crawls.Length > 0)
        {
            PlayOneOf(crawls, crawlVolume);
        }
        else
        {
            PlayOneOf(steps, volume);
        }
    }

    private void PlayOneOf(AudioClip[] clips, float loudness)
    {
        if (clips.Length == 0)
        {
            return; // No sounds were given: the steps are silent.
        }
        source.PlayOneShot(clips[Random.Range(0, clips.Length)], loudness);
    }
}

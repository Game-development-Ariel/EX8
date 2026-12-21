using UnityEngine;

/// <summary>Plays a soft step sound every time the hero's foot lands (see HeadBob).</summary>
[RequireComponent(typeof(AudioSource))]
public class HeroSteps : MonoBehaviour
{
    [SerializeField] private HeadBob headBob;

    [Tooltip("One of these is picked at random for every step")]
    [SerializeField] private AudioClip[] steps;

    [Tooltip("The volume of a step, from 0 (silent) to 1 (full)")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.3f;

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
        if (steps.Length == 0)
        {
            return; // No step sounds were given: the steps are silent.
        }
        source.PlayOneShot(steps[Random.Range(0, steps.Length)], volume);
    }
}

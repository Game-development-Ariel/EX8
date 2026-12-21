using UnityEngine;

/// <summary>
/// Plays a step sound every few moments while the object moves. On the guard the sound is 3D,
/// so the player hears where he is and how far: "listen before you move".
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class WalkingSteps : MonoBehaviour
{
    [Tooltip("One of these is picked at random for every step")]
    [SerializeField] private AudioClip[] steps;

    [Tooltip("Seconds from one step to the next while walking")]
    [SerializeField] private float secondsBetweenSteps = 0.6f;

    [Tooltip("The volume of a step, from 0 (silent) to 1 (full)")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.8f;

    private AudioSource source;
    private Vector3 lastPosition;
    private float secondsToNextStep;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        lastPosition = transform.position;
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f)
        {
            return;
        }
        float speed = (transform.position - lastPosition).magnitude / Time.deltaTime;
        lastPosition = transform.position;
        if (speed < FirstPersonMovement.MinSpeedToWalk)
        {
            return;
        }

        secondsToNextStep -= Time.deltaTime;
        if (secondsToNextStep <= 0f)
        {
            secondsToNextStep = secondsBetweenSteps;
            source.PlayOneShot(steps[Random.Range(0, steps.Length)], volume);
        }
    }
}

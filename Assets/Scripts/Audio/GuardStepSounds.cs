using UnityEngine;

/// <summary>
/// The boots of a guard in a level. There is one sound for every step he really makes, from the place he is in, weaker with distance.
/// When a wall stands between him and the hero only the low part of the sound comes through (a second recording of every step).
/// Running is louder and a little higher.
/// </summary>
public class GuardStepSounds : MonoBehaviour
{
    [Tooltip("The guard who thinks. Empty for a guard on a fixed route, who never runs")]
    [SerializeField] private GuardBrain brain;

    [Tooltip("Where the hero hears from: his head")]
    [SerializeField] private Transform listener;

    [Tooltip("What stops a sound: the walls")]
    [SerializeField] private LayerMask walls;

    [SerializeField] private Voices voices;

    [Header("The recordings")]
    [SerializeField] private SoundSet steps = new SoundSet();

    [Tooltip("The same steps, as they are heard through a wall")]
    [SerializeField] private SoundSet stepsBehindWall = new SoundSet();

    [Header("Walking and running")]
    [Tooltip("How many meters are between one step and the next")]
    [SerializeField] private float stepLength = 0.924f;

    [Range(0f, 1f)]
    [SerializeField] private float walkingVolume = 0.6f;

    [Range(0f, 1f)]
    [SerializeField] private float runningVolume = 0.8f;

    [Tooltip("How much higher a running step sounds. 1.1 is ten percent")]
    [SerializeField] private float runningPitch = 1.1f;

    [Tooltip("When he was sent somewhere, from this speed he runs, in meters per second")]
    [SerializeField] private float runsFrom = 2.35f;

    [Header("Distance, in meters")]
    [Tooltip("From farther than this nothing is heard")]
    [SerializeField] private float heardWithin = 20f;

    [Tooltip("Up to this distance the steps are at their loudest")]
    [SerializeField] private float near = 2f;

    [Tooltip("How fast they get weaker after that")]
    [SerializeField] private float falloffRate = 1.25f;

    [Tooltip("The height at which the sound passes over low things, like boxes")]
    [SerializeField] private float passesAtHeight = 1.5f;

    private Vector3 lastPlace;
    private float sinceLastStep;

    private void Awake()
    {
        lastPlace = transform.position;
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f)
        {
            return;
        }
        float walked = Vector3.Distance(transform.position, lastPlace);
        lastPlace = transform.position;
        sinceLastStep += walked;
        if (sinceLastStep >= stepLength)
        {
            sinceLastStep %= stepLength;
            Step(walked / Time.deltaTime);
        }
    }

    private void Step(float speed)
    {
        Vector3 toListener = listener.position - transform.position;
        float distance = toListener.magnitude;
        toListener.y = 0f;
        if (toListener.magnitude >= heardWithin)
        {
            return;
        }
        bool runs = brain != null && (brain.IsChasing || (brain.HasErrand && speed >= runsFrom));
        float volume = (runs ? runningVolume : walkingVolume) * SoundFalloff.At(distance, near, falloffRate);
        Vector3 boots = transform.position + Vector3.up * passesAtHeight;
        bool wallBetween = Physics.Linecast(boots, listener.position, walls);
        (wallBetween ? stepsBehindWall : steps).Play(voices.Next(), 0f, volume, runs ? runningPitch : 1f);
    }
}

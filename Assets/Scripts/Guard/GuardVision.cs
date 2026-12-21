using UnityEngine;

/// <summary>
/// The guard's eyes. He sees the hero when any part of the hero's body (head, chest or knees) is close enough,
/// inside the cone of the flashlight, and no wall is between them. The rule of the game is "light is being seen",
/// so the cone is the same as the flashlight's light, and the guard sees only as far as the light is still bright.
/// He doesn't catch at once: while he sees the hero the "exposure" fills up, faster when the hero is close,
/// and it empties when the hero gets out of the light. A full exposure catches the hero: it raises PlayerCaught.
/// </summary>
public class GuardVision : MonoBehaviour
{
    [Tooltip("The hero's head (the camera). The guard looks for it, and for the parts of the body below it")]
    [SerializeField] private Transform target;

    [Tooltip("The parts of the body the guard looks for, in meters below the head: the head itself, the chest and the knees. "
        + "The hero is seen when any of them is in the light")]
    [SerializeField] private float[] bodyPartsBelowHead = { 0f, 0.35f, 1.05f };

    [Tooltip("The flashlight. The eyes take their range and their angle from it, so what is lit is what is seen")]
    [SerializeField] private Light flashlight;

    [Tooltip("The layers that hide the hero: walls and the door")]
    [SerializeField] private LayerMask walls;

    [Tooltip("The part of the flashlight's reach the guard sees in, from 0 to 1. The far end of a light is too dim to see anyone in")]
    [Range(0f, 1f)]
    [SerializeField] private float sightPartOfRange = 0.7f;

    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Where the reason of a catch is written, for the player. Empty in the tutorial")]
    [SerializeField] private LastCatch lastCatch;

    [Tooltip("The reason, in the hero's words")]
    [SerializeField] private string reason = "a guard saw me";

    [Tooltip("Closer than this to the guard, in meters, he feels the hero in front of him or beside him, also outside the light. 0 turns it off")]
    [SerializeField] private float feelsWithinMeters;

    [Tooltip("The places where he does not feel the hero. Empty when he feels nobody")]
    [SerializeField] private HidingPlaces hidingPlaces;
    [SerializeField] private GameEvent heroAwake;

    [Tooltip("Where the hero is as he should be: on his mattress, or anywhere in his cell. There he is not caught. Empty in the tutorial")]
    [SerializeField] private HeroPlace safePlace;

    [Tooltip("Seconds in the light, at the far end of the flashlight, until the guard is sure he sees the hero")]
    [SerializeField] private float secondsToNoticeFar = 0.5f;

    [Tooltip("The same, right in front of the guard. Between the two the time changes with the distance")]
    [SerializeField] private float secondsToNoticeNear = 0.1f;

    [Tooltip("Seconds out of the light until the guard stops looking for what he thought he saw")]
    [SerializeField] private float secondsToForget = 0.7f;

    [Tooltip("Seconds after a catch in which the guard sees nothing, so the hero is taken to his cell and is not caught twice")]
    [SerializeField] private float secondsBlindAfterCatch = 3f;

    [Tooltip("True when being sure is a catch. False for a guard who thinks, and for a camera that calls him: they read Exposure")]
    [SerializeField] private bool catchesByItself = true;

    private float secondsLeftBlind;

    protected Transform Target => target;
    protected LayerMask Walls => walls;
    protected float FeelsWithin => feelsWithinMeters;
    protected HidingPlaces HidingPlaces => hidingPlaces;

    /// <summary>True when the hero is in his sight, but in a place where he can't be noticed.</summary>
    protected virtual bool IsHidden => false;

    /// <summary>True in a frame in which he sees or feels the hero, also when the hero is where he should be.</summary>
    public bool SeesHero { get; private set; }

    /// <summary>True when a place is in his light, and nothing stands between them.</summary>
    public virtual bool SeesPlace(Vector3 place)
    {
        return isActiveAndEnabled && CanSee(place, flashlight.range * sightPartOfRange);
    }

    /// <summary>How sure the guard is that he sees the hero, from 0 (nothing) to 1 (caught).</summary>
    public float Exposure { get; protected set; }

    // Until the hero wakes up the guard sees nothing: the opening film is still playing.
    private bool heroIsAwake;

    private void OnEnable()
    {
        heroAwake.Subscribe(StartLooking);
        playerCaught.Subscribe(LookAway);
    }

    private void OnDisable()
    {
        heroAwake.Unsubscribe(StartLooking);
        playerCaught.Unsubscribe(LookAway);
        // Eyes that are turned off (a camera with no power) forget what they started to see.
        Exposure = 0f;
        SeesHero = false;
    }

    private void StartLooking()
    {
        heroIsAwake = true;
    }

    // Whoever caught him, all the eyes see nothing for a moment: one mistake is one catch.
    private void LookAway()
    {
        Exposure = 0f;
        secondsLeftBlind = secondsBlindAfterCatch;
    }

    private void Update()
    {
        if (secondsLeftBlind > 0f)
        {
            secondsLeftBlind -= Time.deltaTime;
            SeesHero = false;
            return;
        }
        // Until the hero is awake nothing is seen, and farPart only counts while he is seen.
        bool isSafe = safePlace != null && safePlace.HeroIsThere;
        SeesHero = FindsHero(out float farPart);
        bool seen = SeesHero && heroIsAwake && !isSafe && !IsHidden;
        Exposure = GuardSight.NextExposure(Exposure, seen, farPart, secondsToNoticeNear, secondsToNoticeFar, secondsToForget, Time.deltaTime);

        if (Exposure >= 1f && catchesByItself)
        {
            if (lastCatch != null)
            {
                lastCatch.Remember(reason);
            }
            playerCaught.Raise();
        }
    }

    /// <summary>
    /// True when he sees or feels the hero in this frame. farPart is how far the hero is: 0 is next to him, and 1 is the far end of his sight.
    /// </summary>
    protected virtual bool FindsHero(out float farPart)
    {
        return ClosestSeenPart(out farPart) || Feels(out farPart);
    }

    /// <summary>
    /// True when the guard sees any part of the hero's body. farPart says where the closest seen part is,
    /// from 0 (next to the guard) to 1 (the far end of his sight): the closer it is, the faster he is sure.
    /// </summary>
    private bool ClosestSeenPart(out float farPart)
    {
        float sightRange = flashlight.range * sightPartOfRange;
        float closest = float.MaxValue;
        foreach (float belowHead in bodyPartsBelowHead)
        {
            Vector3 part = target.position + Vector3.down * belowHead;
            if (CanSee(part, sightRange))
            {
                closest = Mathf.Min(closest, Vector3.Distance(flashlight.transform.position, part));
            }
        }
        farPart = closest / sightRange;
        return closest < float.MaxValue;
    }

    /// <summary>
    /// A guard is not a machine that sees only what it lights: he feels someone who stands right next to him.
    /// Not behind his back, not through a wall, and not in a hiding place.
    /// </summary>
    private bool Feels(out float farPart)
    {
        farPart = 0f;
        if (feelsWithinMeters <= 0f)
        {
            return false;
        }
        Vector3 toHero = target.position - transform.position;
        toHero.y = 0f;
        if (!GuardSight.Feels(transform.forward, toHero, feelsWithinMeters)
            || hidingPlaces.Hides(target.position)
            || Physics.Linecast(flashlight.transform.position, target.position, walls))
        {
            return false;
        }
        farPart = toHero.magnitude / feelsWithinMeters;
        return true;
    }

    private bool CanSee(Vector3 position, float sightRange)
    {
        Vector3 eyes = flashlight.transform.position;
        if (!GuardSight.InCone(flashlight.transform.forward, position - eyes, sightRange, flashlight.spotAngle))
        {
            return false;
        }
        // Linecast is true when something on the wall layers is on the straight line between the two points.
        return !Physics.Linecast(eyes, position, walls);
    }
}

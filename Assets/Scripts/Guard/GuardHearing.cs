using System;
using UnityEngine;

/// <summary>
/// The guards' ears at the hero's tunnel. Behind the cloth nobody sees him, but a guard who walks close to the mouth
/// of the tunnel hears the spoon and sees the light of the lamp through the cloth. Then his suspicion fills,
/// and when it is full he comes to look: the hero is caught.
/// Before that the hero gets his warning: StepsCameClose is raised when a guard starts to walk toward the tunnel.
/// What he must do is stop digging, put the light out, and wait in the dark until the steps go away.
/// </summary>
public class GuardHearing : MonoBehaviour
{
    [Tooltip("The guards of the level")]
    [SerializeField] private Transform[] guards;

    [SerializeField] private DigTunnel tunnel;
    [SerializeField] private DigSite digSite;
    [SerializeField] private Lamp lamp;

    [Tooltip("Closer than this to the mouth of the tunnel, in meters, a guard hears the digging and sees the lamp")]
    [SerializeField] private float hearingDistance = 3f;

    [Tooltip("Closer than this, in meters, a guard who walks toward the tunnel is a warning: the hero hears his steps")]
    [SerializeField] private float warningDistance = 6.5f;

    [Tooltip("Seconds of light or noise, with a guard close, until he comes to look. This is the hero's time to stop")]
    [SerializeField] private float secondsToNotice = 2f;

    [Tooltip("Seconds of dark and quiet until a guard forgets what he thought he heard")]
    [SerializeField] private float secondsToForget = 2f;

    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Where the reason of a catch is written, for the player. Empty in the tutorial")]
    [SerializeField] private LastCatch lastCatch;

    [Tooltip("The reason, in the hero's words")]
    [SerializeField] private string reason = "a guard noticed me at the tunnel";

    private float[] distances;
    private bool[] isComing;
    private bool[] wasWarned;
    private bool waitsForQuiet;

    /// <summary>How sure the closest guard is that someone is in the tunnel, from 0 (nothing) to 1 (he comes to look).</summary>
    public float Suspicion { get; private set; }

    /// <summary>True while a guard is close enough to the tunnel to hear and to see the light.</summary>
    public bool GuardIsClose { get; private set; }

    /// <summary>True while a guard walks toward the tunnel, inside the warning distance.</summary>
    public bool StepsAreComing { get; private set; }

    /// <summary>Raised when a guard starts to come closer while the hero is in the tunnel: the warning.</summary>
    public event Action StepsCameClose;

    /// <summary>Raised when the steps he was warned of are gone, and he is still in the tunnel: he can work again.</summary>
    public event Action StepsWentAway;

    /// <summary>Raised when the hero is caught by this rule. The flag is true when it was only the light, with no noise.</summary>
    public event Action<bool> GaveHimAway;

    private void Awake()
    {
        distances = new float[guards.Length];
        isComing = new bool[guards.Length];
        wasWarned = new bool[guards.Length];
        for (int i = 0; i < guards.Length; i++)
        {
            distances[i] = DistanceToMouth(guards[i]);
        }
    }

    private void OnDisable()
    {
        Suspicion = 0f;
    }

    private void Update()
    {
        // While the game is paused nobody walks, so nothing changes.
        if (Time.deltaTime <= 0f)
        {
            return;
        }
        bool isInside = tunnel.HeroIsInside;
        bool anyClose = false;
        bool anyComing = false;
        for (int i = 0; i < guards.Length; i++)
        {
            float distance = DistanceToMouth(guards[i]);
            isComing[i] = HearingRules.IsComing(distances[i], distance, warningDistance, isComing[i]);
            distances[i] = distance;
            anyClose |= distance <= hearingDistance;
            anyComing |= isComing[i];
            // One warning for every time a guard comes: when he starts to come, or when the hero walks in while he is coming.
            if (isComing[i] && isInside && !wasWarned[i])
            {
                wasWarned[i] = true;
                waitsForQuiet = true;
                StepsCameClose?.Invoke();
            }
            if (!isComing[i])
            {
                wasWarned[i] = false;
            }
        }
        GuardIsClose = anyClose;
        StepsAreComing = anyComing;
        if (waitsForQuiet && !anyClose && !anyComing)
        {
            waitsForQuiet = false;
            if (isInside)
            {
                StepsWentAway?.Invoke();
            }
        }

        bool lightOnly = lamp.IsLit && !digSite.IsNoisy;
        bool isNoticed = anyClose && HearingRules.GivesHimAway(isInside, lamp.IsLit, digSite.IsNoisy);
        Suspicion = HearingRules.NextSuspicion(Suspicion, isNoticed, secondsToNotice, secondsToForget, Time.deltaTime);
        if (Suspicion >= 1f)
        {
            Suspicion = 0f;
            if (lastCatch != null)
            {
                lastCatch.Remember(reason);
            }
            playerCaught.Raise();
            // After the catch, so these words are the ones that stay on the screen.
            GaveHimAway?.Invoke(lightOnly);
        }
    }

    private float DistanceToMouth(Transform guard)
    {
        Vector3 away = guard.position - tunnel.Mouth;
        away.y = 0f;
        return away.magnitude;
    }
}

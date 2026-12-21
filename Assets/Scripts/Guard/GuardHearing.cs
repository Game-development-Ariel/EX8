using System;
using UnityEngine;

/// <summary>
/// The guards' ears at the hero's tunnel. Behind the cloth nobody sees him, but a guard who walks close to the mouth
/// of the tunnel hears the spoon and sees the light of the lamp through the cloth. Then his suspicion fills,
/// and when it is full he comes to look (TunnelWatch).
/// Before that the hero gets his warning: StepsCameClose is raised when a guard starts to walk toward the tunnel.
/// What he must do is stop digging, put the light out, and wait in the dark until the steps go away.
/// </summary>
public class GuardHearing : MonoBehaviour
{
    [Tooltip("The guards of the level")]
    [SerializeField] private GuardBrain[] guards;

    [SerializeField] private DigTunnel tunnel;
    [SerializeField] private DigSite digSite;
    [SerializeField] private Lamp lamp;

    [Tooltip("Closer than this to the mouth of the tunnel, in meters, a guard hears the digging and sees the lamp")]
    [SerializeField] private float hearingDistance = 5f;

    [Tooltip("Closer than this, in meters, a guard who walks toward the tunnel is a warning: the hero hears his steps")]
    [SerializeField] private float warningDistance = 6.5f;

    [Tooltip("Seconds of light or noise, with a guard close, until he comes to look. This is the hero's time to stop")]
    [SerializeField] private float secondsToNotice = 2f;

    [Tooltip("Seconds of dark and quiet until a guard forgets what he thought he heard")]
    [SerializeField] private float secondsToForget = 2f;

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

    /// <summary>Raised when a guard is sure that he heard or saw something: this guard comes to look.</summary>
    public event Action<GuardBrain> Heard;

    /// <summary>True in a moment when the light or the noise gives him away to whoever is close.</summary>
    public bool GivesHimAway => HearingRules.GivesHimAway(tunnel.HeroIsInside, lamp.IsLit, digSite.IsNoisy);

    /// <summary>Where the sound and the light come out.</summary>
    public Vector3 Mouth => tunnel.Mouth;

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
        GuardBrain closest = null;
        bool anyComing = false;
        for (int i = 0; i < guards.Length; i++)
        {
            float distance = DistanceToMouth(guards[i]);
            isComing[i] = HearingRules.IsComing(distances[i], distance, warningDistance, isComing[i]);
            distances[i] = distance;
            // Somebody who sits or sleeps hears nothing.
            if (distance <= hearingDistance && !guards[i].IsResting && (closest == null || distance < DistanceToMouth(closest)))
            {
                closest = guards[i];
            }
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
        GuardIsClose = closest != null;
        StepsAreComing = anyComing;
        if (waitsForQuiet && !GuardIsClose && !anyComing)
        {
            waitsForQuiet = false;
            if (isInside)
            {
                StepsWentAway?.Invoke();
            }
        }

        bool isNoticed = GuardIsClose && GivesHimAway;
        Suspicion = HearingRules.NextSuspicion(Suspicion, isNoticed, secondsToNotice, secondsToForget, Time.deltaTime);
        if (Suspicion >= 1f)
        {
            Suspicion = 0f;
            Heard?.Invoke(closest);
        }
    }

    private float DistanceToMouth(GuardBrain guard)
    {
        Vector3 away = guard.transform.position - tunnel.Mouth;
        away.y = 0f;
        return away.magnitude;
    }
}

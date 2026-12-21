using UnityEngine;

/// <summary>
/// How much danger the hero is in right now, from 0 (safe) to 1 (caught). There are two numbers, because the player asks two questions.
/// Danger is what his heart feels: also a guard who is close and saw nothing yet, and somebody who is on his way to the cell.
/// Seen is only what a guard sees right now, and the edges of the screen show it.
/// </summary>
public class DangerMeter : MonoBehaviour
{
    [Tooltip("The eyes of the guards and of the cameras")]
    [SerializeField] private GuardVision[] guards;

    [Tooltip("The guards' ears at the tunnel he digs. Empty in a scene with no digging")]
    [SerializeField] private GuardHearing hearing;

    [Tooltip("What the guards hear of the stones he moves in his cell. Empty in a level without a shaft")]
    [SerializeField] private WallWatch wallWatch;

    [Tooltip("What they do about noise. Empty where there are no guards who think")]
    [SerializeField] private NoiseAlarm noiseAlarm;

    [Tooltip("The guards who think for themselves. Empty in the tutorial, where only the eyes count")]
    [SerializeField] private GuardTeam team;

    [Header("What the heart feels, with guards who think")]
    [Tooltip("From this distance, in meters, he feels that a guard is close")]
    [SerializeField] private float feelsWithin = 12f;

    [Tooltip("Above 1 the feeling is weak far away, and grows fast when the guard comes close")]
    [SerializeField] private float closenessPower = 1.15f;

    [Tooltip("The part of the feeling that is left when a wall stands between them")]
    [Range(0f, 1f)]
    [SerializeField] private float partBehindWall = 0.7f;

    [Tooltip("How much the worry of a close guard counts, from 0 to 1")]
    [Range(0f, 1f)]
    [SerializeField] private float partOfWorry = 0.55f;

    [Tooltip("The danger while somebody runs to search the cell, or to a noise he heard")]
    [Range(0f, 1f)]
    [SerializeField] private float dangerWhenSearched = 0.85f;

    [Tooltip("The danger while a guard goes to look into the cell")]
    [Range(0f, 1f)]
    [SerializeField] private float dangerWhenChecked = 0.4f;

    /// <summary>What his heart feels.</summary>
    public float Danger { get; private set; }

    /// <summary>How sure a guard is that he sees him now. 1 during a chase.</summary>
    public float Seen { get; private set; }

    private void Update()
    {
        float eyes = 0f;
        foreach (GuardVision guard in guards)
        {
            eyes = Mathf.Max(eyes, guard.Exposure);
        }
        Seen = team != null ? SeenByTeam() : eyes;
        float danger = Mathf.Max(eyes, Seen);
        if (hearing != null)
        {
            danger = Mathf.Max(danger, hearing.Suspicion);
        }
        if (wallWatch != null)
        {
            danger = Mathf.Max(danger, wallWatch.Suspicion);
        }
        if (team != null)
        {
            danger = Mathf.Max(danger, FeltFromTeam());
        }
        Danger = danger;
    }

    private float SeenByTeam()
    {
        float seen = 0f;
        foreach (GuardBrain guard in team.Guards)
        {
            seen = Mathf.Max(seen, guard.IsChasing ? 1f : guard.Eyes.Exposure);
        }
        return seen;
    }

    private float FeltFromTeam()
    {
        float felt = team.IsLookingForHim || noiseAlarm.IsSomebodyRunning ? dangerWhenSearched : team.IsCheckingTheCell ? dangerWhenChecked : 0f;
        foreach (GuardBrain guard in team.Guards)
        {
            float distance = Vector3.Distance(guard.transform.position, team.HeroPlace);
            // Somebody who is asleep is not a danger until he wakes up.
            if (guard.IsAsleep || distance >= feelsWithin)
            {
                continue;
            }
            float close = Mathf.Pow(1f - distance / feelsWithin, closenessPower) * (team.NothingBetween(guard) ? 1f : partBehindWall);
            felt = Mathf.Max(felt, close, guard.Worry * partOfWorry);
        }
        return felt;
    }
}

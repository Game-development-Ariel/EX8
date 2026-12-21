using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The legs and the neck of a guard who thinks. He walks along a way like a person: he starts slowly, he slows down in a turn,
/// and his head turns first and his body follows. His flashlight goes with his head, so the player sees where he is about to go.
/// Where to walk is decided elsewhere (GuardBrain and its states). GuardBrain also says how much time passes, so a guard
/// can live some minutes at once before the day begins.
/// </summary>
public class GuardMotor : MonoBehaviour
{
    // Closer than this to a place, in meters, it counts as reached.
    private const float ReachedDistance = 0.06f;

    [Tooltip("What turns with his head: the neck and the flashlight")]
    [SerializeField] private Transform[] turnsWithHead = new Transform[0];

    [Tooltip("How fast his body turns to the way he walks: the part of the turn he does in a second")]
    [SerializeField] private float turnRate = 3.4f;

    [Header("His head")]
    [Tooltip("Before a turn his head goes this much ahead of his body, as a part of the turn")]
    [SerializeField] private float headLeads = 1.1f;

    [Tooltip("The farthest his head goes ahead of his body, in degrees")]
    [SerializeField] private float farthestLead = 57.3f;

    [Tooltip("How fast his head goes ahead: the part of the way it does in a second")]
    [SerializeField] private float leadRate = 7f;

    [Tooltip("How fast his head comes back from being ahead, the same way")]
    [SerializeField] private float leadReturnRate = 2f;

    [Tooltip("How fast his head comes back when he stops looking to the side, the same way")]
    [SerializeField] private float lookReturnRate = 3f;

    [Header("His speed")]
    [Tooltip("How fast he reaches the speed he wants: the part of the change he does in a second")]
    [SerializeField] private float speedUpRate = 2.5f;

    [Tooltip("He never walks slower than this, in meters per second, before a turn slows him down")]
    [SerializeField] private float slowestSpeed = 0.2f;

    [Tooltip("In the sharpest turn he keeps this part of his speed")]
    [Range(0f, 1f)]
    [SerializeField] private float speedInTurn = 0.15f;

    private readonly List<Vector3> way = new List<Vector3>();
    private Quaternion[] straightAhead;
    private float speed;
    private float look;
    private float lead;

    /// <summary>True while he still has somewhere to go.</summary>
    public bool HasWay => way.Count > 0;

    /// <summary>True when he walked in the last moment.</summary>
    public bool IsWalking { get; private set; }

    /// <summary>How far his head is turned from his body, in degrees. To the right is more than 0.</summary>
    public float HeadTurn => look + lead;

    /// <summary>The direction he looks in, along the floor.</summary>
    public Vector3 LooksAlong => Quaternion.Euler(0f, HeadTurn, 0f) * transform.forward;

    private void Awake()
    {
        straightAhead = new Quaternion[turnsWithHead.Length];
        for (int i = 0; i < turnsWithHead.Length; i++)
        {
            straightAhead[i] = turnsWithHead[i].localRotation;
        }
    }

    public void SetWay(List<Vector3> places)
    {
        way.Clear();
        way.AddRange(places);
    }

    public void Stop()
    {
        way.Clear();
    }

    /// <summary>A new moment begins: his head goes back toward the middle, until somebody turns it again.</summary>
    public void Relax(float seconds)
    {
        look = Mathf.Lerp(look, 0f, lookReturnRate * seconds);
        lead = Mathf.Lerp(lead, 0f, leadReturnRate * seconds);
        if (!IsWalking)
        {
            speed = 0f;
        }
        IsWalking = false;
    }

    /// <summary>Turns his head this many degrees to the side.</summary>
    public void Look(float degrees)
    {
        look = degrees;
    }

    /// <summary>Walks along his way at this speed. Returns true when he is at its end.</summary>
    public bool Walk(float wantedSpeed, float seconds)
    {
        if (!HasWay)
        {
            return true;
        }
        Vector3 toNext = way[0] - transform.position;
        toNext.y = 0f;
        float distance = toNext.magnitude;
        float turn = Vector3.SignedAngle(transform.forward, toNext, Vector3.up);
        lead = Mathf.Lerp(lead, Mathf.Clamp(turn * headLeads, -farthestLead, farthestLead), leadRate * seconds);
        transform.Rotate(0f, turn * Mathf.Min(1f, turnRate * seconds), 0f);

        speed = Mathf.Lerp(speed, wantedSpeed, speedUpRate * seconds);
        float straightPart = Mathf.Max(speedInTurn, Mathf.Cos(turn * Mathf.Deg2Rad));
        float step = Mathf.Min(distance, Mathf.Max(slowestSpeed, speed) * straightPart * seconds);
        transform.position += toNext.normalized * step;
        IsWalking = true;
        if (distance - step < ReachedDistance)
        {
            way.RemoveAt(0);
        }
        return !HasWay;
    }

    /// <summary>Turns his body a little more to face this way, in degrees around the up axis. rate is the part of the turn he does in a second.</summary>
    public void TurnBody(float facing, float rate, float seconds)
    {
        float turn = Mathf.DeltaAngle(transform.eulerAngles.y, facing);
        transform.Rotate(0f, turn * Mathf.Min(1f, rate * seconds), 0f);
    }

    // After whoever told him where to look in this frame.
    private void LateUpdate()
    {
        for (int i = 0; i < turnsWithHead.Length; i++)
        {
            turnsWithHead[i].localRotation = Quaternion.Euler(0f, HeadTurn, 0f) * straightAhead[i];
        }
    }
}

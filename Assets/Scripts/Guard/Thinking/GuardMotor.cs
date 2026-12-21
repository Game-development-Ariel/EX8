using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The legs and the neck of a guard who thinks. He walks along a way like a person: he starts slowly, he slows down in a turn,
/// and his head turns first and his body follows. His flashlight goes with his head, so the player sees where he is about to go.
/// Where to walk is decided elsewhere (GuardBrain and its states).
/// </summary>
public class GuardMotor : MonoBehaviour
{
    // Closer than this to a place, in meters, it counts as reached.
    private const float ReachedDistance = 0.06f;

    [Tooltip("What turns with his head: the head itself and the flashlight")]
    [SerializeField] private Transform[] turnsWithHead = new Transform[0];

    [Tooltip("How fast his body turns to the way he walks: the part of the turn he does in a second")]
    [SerializeField] private float turnRate = 3.4f;

    [Tooltip("How fast his head turns, the same way")]
    [SerializeField] private float headTurnRate = 7f;

    [Tooltip("The farthest his head turns from his body, in degrees")]
    [SerializeField] private float farthestLook = 70f;

    [Tooltip("How fast he reaches the speed he wants: the part of the change he does in a second")]
    [SerializeField] private float speedUpRate = 2.5f;

    [Tooltip("In the sharpest turn he keeps this part of his speed")]
    [Range(0f, 1f)]
    [SerializeField] private float speedInTurn = 0.15f;

    private readonly List<Vector3> way = new List<Vector3>();
    private Quaternion[] straightAhead;
    private float speed;
    private float look;
    private float wantedLook;

    /// <summary>True while he still has somewhere to go.</summary>
    public bool HasWay => way.Count > 0;

    /// <summary>True in a frame in which he walked.</summary>
    public bool IsWalking { get; private set; }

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

    /// <summary>Turns his head this many degrees to the side in this frame. In a frame when nobody asks, it goes back to the middle.</summary>
    public void Look(float degrees)
    {
        wantedLook = degrees;
    }

    /// <summary>Walks one frame along his way, at this speed. Returns true when he is at its end.</summary>
    public bool Walk(float wantedSpeed)
    {
        if (!HasWay)
        {
            return true;
        }
        Vector3 toNext = way[0] - transform.position;
        toNext.y = 0f;
        float distance = toNext.magnitude;
        if (distance > ReachedDistance)
        {
            float turn = Vector3.SignedAngle(transform.forward, toNext, Vector3.up);
            TurnBody(toNext);
            wantedLook += turn;
            speed = Mathf.Lerp(speed, wantedSpeed, speedUpRate * Time.deltaTime);
            float straightPart = Mathf.Max(speedInTurn, Mathf.Cos(turn * Mathf.Deg2Rad));
            transform.position += toNext / distance * Mathf.Min(distance, speed * straightPart * Time.deltaTime);
            IsWalking = true;
        }
        else
        {
            way.RemoveAt(0);
        }
        return !HasWay;
    }

    /// <summary>Turns his body a little more toward this direction.</summary>
    public void TurnBody(Vector3 direction)
    {
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), turnRate * Time.deltaTime);
        }
    }

    // After whoever told him where to walk and to look in this frame.
    private void LateUpdate()
    {
        look = Mathf.Lerp(look, Mathf.Clamp(wantedLook, -farthestLook, farthestLook), headTurnRate * Time.deltaTime);
        wantedLook = 0f;
        for (int i = 0; i < turnsWithHead.Length; i++)
        {
            turnsWithHead[i].localRotation = Quaternion.Euler(0f, look, 0f) * straightAhead[i];
        }
        if (!IsWalking)
        {
            speed = 0f;
        }
        IsWalking = false;
    }
}

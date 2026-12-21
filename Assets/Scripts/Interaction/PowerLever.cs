using System;
using UnityEngine;

/// <summary>
/// The switch of the electric room: a lever with a red handle that he pulls down by holding the action key.
/// When he lets go in the middle it jumps back up. When it is all the way down it stays there until a guard lifts it.
/// It stands on a wall, and its forward (+Z) points into the room.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class PowerLever : MonoBehaviour
{
    // The turn of the bar when it is up and when it is down, in radians, from straight up toward the room.
    private const float UpTurn = 0.3f;
    private const float DownTurn = 2.8f;

    // How fast the bar follows the hand: the part of the way that is left which it goes every second.
    private const float FollowSpeed = 18f;

    [Tooltip("The part that turns, around its own X")]
    [SerializeField] private Transform bar;

    [Tooltip("The middle of the red handle. His hand is there while he pulls")]
    [SerializeField] private Transform handle;

    private Interactable pull;
    private float pulled;

    /// <summary>Raised when the lever is all the way down.</summary>
    public event Action PulledDown;

    /// <summary>True from the moment it is down until a guard lifts it.</summary>
    public bool IsDown { get; private set; }

    /// <summary>Where the hand that pulls is.</summary>
    public Vector3 HandlePlace => handle.position;

    /// <summary>How the hand that pulls is turned: its fingers point to the wall.</summary>
    public Quaternion HandTurn => Quaternion.LookRotation(-transform.forward);

    private void Awake()
    {
        pull = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        pull.Used += StayDown;
    }

    private void OnDisable()
    {
        pull.Used -= StayDown;
    }

    /// <summary>A guard repaired the power: the lever is up, and can be pulled again.</summary>
    public void Lift()
    {
        IsDown = false;
        pull.enabled = true;
    }

    private void StayDown()
    {
        IsDown = true;
        pull.enabled = false;
        PulledDown?.Invoke();
    }

    private void Update()
    {
        if (!IsDown && !pull.IsBeingHeld)
        {
            pull.Forget();
        }
        float wanted = IsDown ? 1f : Mathf.SmoothStep(0f, 1f, pull.Progress);
        pulled = Mathf.Lerp(pulled, wanted, FollowSpeed * Time.deltaTime);
        bar.localRotation = Quaternion.Euler(-Mathf.Lerp(UpTurn, DownTurn, pulled) * Mathf.Rad2Deg, 0f, 0f);
    }
}

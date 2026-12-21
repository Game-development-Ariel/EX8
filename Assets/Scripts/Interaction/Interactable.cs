using System;
using UnityEngine;

/// <summary>
/// A thing in the tunnel the hero can use with the action key: food to take, sandbags to move, earth to dig, a place to pray.
/// It only knows how it is used: the words on the screen, how close the hero must be, and how long the key is held.
/// What happens then is not here: other scripts on the same object listen to Used (a Pickup, a task, the dig site).
/// A thing that takes time (digging) keeps the part that was already done when the key is let go, or loses it (a prayer): see WorkMemory.
/// </summary>
public class Interactable : MonoBehaviour
{
    [Tooltip("The words shown next to the key, for example: take the bread")]
    [SerializeField] private string prompt = "use";

    [Tooltip("How close the hero must stand, in meters")]
    [SerializeField] private float reach = 2.2f;

    [Tooltip("Seconds the key is held until the thing is used. 0 means one press is enough")]
    [SerializeField] private float holdSeconds;

    [Tooltip("True for a thing that is used one time only, like a door that stays open")]
    [SerializeField] private bool worksOnce = true;

    [Tooltip("The words shown while the thing is locked, for example: it needs light first")]
    [SerializeField] private string promptWhileLocked = "";

    [Tooltip("True while the thing can't be used yet. The hero still sees the words that say what is missing")]
    [SerializeField] private bool isLocked;

    [Tooltip("Where he stands to use it, in meters from the thing itself. The reach is measured from there")]
    [SerializeField] private Vector3 standOffset;

    [Tooltip("What happens to the part that was already done when he stops")]
    [SerializeField] private WorkMemory memory = WorkMemory.Kept;

    [Tooltip("What his hands do while he works on it")]
    [SerializeField] private HandWork handWork;

    [Tooltip("True when he must turn to it. False for a thing that is used from its place, whatever way he faces")]
    [SerializeField] private bool needsLooking = true;

    /// <summary>
    /// The words on the screen: what the key does, or what is missing while the thing is locked.
    /// The dig site changes what the key does: in the dark the earth says so.
    /// </summary>
    public string Prompt
    {
        get => isLocked ? promptWhileLocked : prompt;
        set => prompt = value;
    }

    /// <summary>True while the thing can't be used yet.</summary>
    public bool IsLocked => isLocked;

    public float Reach => ReachedLike != null ? ReachedLike.Reach : reach;

    /// <summary>The place his feet have to be close to, to use it.</summary>
    public Vector3 StandPlace => ReachedLike != null ? ReachedLike.StandPlace : transform.position + standOffset;

    /// <summary>Another thing from whose place this one is reached now, or null when it has a place of its own.</summary>
    public Interactable ReachedLike { get; set; }

    /// <summary>What happens to the part that was already done when he stops.</summary>
    public WorkMemory Memory
    {
        set => memory = value;
    }

    /// <summary>What his hands do while he works on it.</summary>
    public HandWork HandWork => handWork;

    /// <summary>True when he must turn to it to use it.</summary>
    public bool NeedsLooking => needsLooking;

    /// <summary>Seconds of holding the key. The dig site changes it: digging is slower in the dark.</summary>
    public float HoldSeconds
    {
        get => holdSeconds;
        set => holdSeconds = value;
    }

    /// <summary>The part of the holding that is done, from 0 to 1.</summary>
    public float Progress { get; private set; }

    /// <summary>True in a frame in which the hero holds the key on this thing.</summary>
    public bool IsBeingHeld { get; private set; }

    /// <summary>Raised when the thing is used: after one press, or when the holding is complete.</summary>
    public event Action Used;

    private void OnDisable()
    {
        IsBeingHeld = false;
    }

    /// <summary>The hero holds the key on this thing for one more frame. When the holding is complete the thing is used.</summary>
    public void Hold(float seconds)
    {
        if (isLocked)
        {
            return;
        }
        IsBeingHeld = true;
        // A thing with no holding time is done on the first frame.
        Progress = holdSeconds > 0f ? Mathf.Clamp01(Progress + seconds / holdSeconds) : 1f;
        if (Progress >= 1f)
        {
            Use();
        }
    }

    /// <summary>The hero let go of the key.</summary>
    public void Release()
    {
        if (memory == WorkMemory.LostWhenReleased)
        {
            Progress = 0f;
        }
        IsBeingHeld = false;
    }

    /// <summary>The hero walked away, or can't use his hands any more.</summary>
    public void Leave()
    {
        if (memory == WorkMemory.LostWhenHeLeaves)
        {
            Progress = 0f;
        }
        Release();
    }

    /// <summary>What was done so far is lost: a guard put the stones back.</summary>
    public void Forget()
    {
        Progress = 0f;
        IsBeingHeld = false;
    }

    /// <summary>What was missing is here: from now on the thing can be used.</summary>
    public void Unlock()
    {
        isLocked = false;
    }

    /// <summary>The same, with the words that say what is in the way now.</summary>
    public void Lock(string words)
    {
        promptWhileLocked = words;
        Lock();
    }

    /// <summary>Something is in the way now: the thing can't be used until Unlock. What was done so far is kept.</summary>
    public void Lock()
    {
        isLocked = true;
        IsBeingHeld = false;
    }

    private void Use()
    {
        Progress = 0f;
        IsBeingHeld = false;
        if (worksOnce)
        {
            enabled = false;
        }
        Used?.Invoke();
    }
}

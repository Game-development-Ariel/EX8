using System;
using UnityEngine;

/// <summary>
/// The hero's hope, from 0 to the maximum. It is the "life" of the game: being caught and the passing time lower it,
/// and food, a prayer and every meter he digs raise it.
/// It can have a floor that it never goes below. The frozen days have no floor, and when the first stage starts
/// the floor is raised (to 25 in the design), so the first stage can't be lost.
/// It also has a ceiling: in the later levels his body is weaker, and the hope can't go as high as before.
/// </summary>
public class Hope : MonoBehaviour
{
    // Written before a rise of the hope. A fall already has its minus sign.
    private const string PlusSign = "+";

    [Tooltip("The most hope there can be: a full bar")]
    [SerializeField] private int maximum = 100;

    [Tooltip("The hope when the hero first opens his eyes in the tunnel: 15 in the design")]
    [SerializeField] private int atStart = 15;

    [Tooltip("The hope never goes above this number in this scene. The design: 90 on day 23, 75 on day 140, 60 on the last night")]
    [SerializeField] private int ceiling = 100;

    // The hope never goes below this number. 0 until RaiseFloor is called.
    private int floor;

    public int Current { get; private set; }

    /// <summary>True when the hope can't really go higher in this level: it is full, or one point is missing.</summary>
    public bool IsAtTheTop => Current >= Mathf.Min(maximum, ceiling) - 1;

    /// <summary>The hope as a part of the maximum, from 0 to 1.</summary>
    public float Part => (float)Current / maximum;

    /// <summary>Raised after every change, so the hope bar can follow.</summary>
    public event Action Changed;

    /// <summary>Raised after a change that has a reason to show: how much the hope really changed, and why.</summary>
    public event Action<int, string> ChangedBecause;

    private void Awake()
    {
        Current = Mathf.Min(atStart, ceiling);
    }

    /// <summary>A change of hope as text for the screen: 5 becomes "+5", and -5 stays "-5", which already has its sign.</summary>
    public static string WithSign(int change)
    {
        return (change > 0 ? PlusSign : "") + change;
    }

    public void Add(int amount)
    {
        Set(Current + amount);
    }

    public void Lose(int amount)
    {
        Set(Current - amount);
    }

    /// <summary>Adds hope and tells the HUD why, for example "food".</summary>
    public void Add(int amount, string reason)
    {
        Change(amount, reason);
    }

    /// <summary>Takes hope away and tells the HUD why, for example "caught".</summary>
    public void Lose(int amount, string reason)
    {
        Change(-amount, reason);
    }

    /// <summary>Sets the hope to a number, whatever it was. For the moments of the story that are the same for every player.</summary>
    public void SetTo(int value, string reason)
    {
        Change(value - Current, reason);
    }

    /// <summary>From now on the hope never goes below this number. If it is below it now, it is lifted to it.</summary>
    public void RaiseFloor(int newFloor)
    {
        floor = newFloor;
        Set(Current);
    }

    private void Change(int amount, string reason)
    {
        int before = Current;
        Set(Current + amount);
        // The floor and the ceiling can swallow a change. Then there is nothing to tell.
        if (Current != before)
        {
            ChangedBecause?.Invoke(Current - before, reason);
        }
    }

    private void Set(int value)
    {
        Current = Mathf.Clamp(value, floor, Mathf.Min(maximum, ceiling));
        Changed?.Invoke();
    }
}

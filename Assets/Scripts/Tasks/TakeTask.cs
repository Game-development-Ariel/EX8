using System;
using UnityEngine;

/// <summary>
/// A task that is done while he has the things it asks for. When a guard takes them from him they are back in their places,
/// and the task is open again.
/// </summary>
public class TakeTask : LevelTask
{
    [SerializeField] private Pickup[] things = new Pickup[0];
    [SerializeField] private Carrier carrier;

    [Tooltip("Written between the two numbers of the progress, like the word in \"1 of 2\"")]
    [SerializeField] private string wordBetweenNumbers = " of ";

    [Tooltip("Written while what he took is still in his hands")]
    [SerializeField] private string noteWhileCarrying = "in my hands, to bring to the cell";

    public override bool IsDone => Array.TrueForAll(things, thing => !thing.IsInItsPlace);

    /// <summary>The next thing that still lies in its place.</summary>
    public override Transform Place
    {
        get
        {
            Pickup next = Array.Find(things, thing => thing.IsInItsPlace);
            return next != null ? next.transform : base.Place;
        }
    }

    public override string Progress
    {
        get
        {
            if (Array.Exists(things, carrier.Has))
            {
                return noteWhileCarrying;
            }
            int taken = Array.FindAll(things, thing => !thing.IsInItsPlace).Length;
            return things.Length > 1 ? taken + wordBetweenNumbers + things.Length : "";
        }
    }
}

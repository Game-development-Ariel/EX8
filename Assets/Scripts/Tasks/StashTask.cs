using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A task that is done when the hero has brought things home: enough of every kind it needs is hidden under the mattress.
/// Taking a thing is not enough. He has to get back with it, and a catch on the way sends it back.
/// While he carries things the task needs, the list of tasks says so, so the player knows where to take them.
/// </summary>
public class StashTask : LevelTask
{
    [SerializeField] private Stash stash;

    [Tooltip("The hero's hands, to know what he carries on the way home")]
    [SerializeField] private Carrier carrier;

    [Tooltip("What must be under the mattress, for example 2 cables and 1 bulb")]
    [SerializeField] private List<ItemNeed> needs = new List<ItemNeed>();

    [Tooltip("The things in the tunnel that this task needs. The marker points at the next one that was not taken yet")]
    [SerializeField] private Pickup[] things = new Pickup[0];

    [Tooltip("True when food that he ate on the way counts too. Then the task is done, but without the hope of bringing something home")]
    [SerializeField] private bool eatenCounts;

    public override bool IsDone => Brought() >= Needed();

    public override int HopeWhenDone => stash.Things.Count > 0 ? base.HopeWhenDone : 0;

    [Tooltip("Written between the two numbers of the progress, like the word in \"1 of 2\"")]
    [SerializeField] private string wordBetweenNumbers = " of ";

    [Tooltip("Written after the number of things in his hands, to tell the player where they go")]
    [SerializeField] private string noteWhileCarrying = " in my hands: hide under the mattress";

    [Tooltip("Written between the progress and the note about his hands")]
    [SerializeField] private string beforeTheNote = ",  ";

    public override string Progress
    {
        get
        {
            string progress = Brought() + wordBetweenNumbers + Needed();
            int inHands = InHands();
            if (inHands > 0)
            {
                progress += beforeTheNote + inHands + noteWhileCarrying;
            }
            return progress;
        }
    }

    /// <summary>The next thing that still lies in its place. When all were taken, the place of the task itself.</summary>
    public override Transform Place
    {
        get
        {
            foreach (Pickup thing in things)
            {
                if (thing.IsInItsPlace)
                {
                    return thing.transform;
                }
            }
            return base.Place;
        }
    }

    private int Needed()
    {
        int needed = 0;
        foreach (ItemNeed need in needs)
        {
            needed += need.count;
        }
        return needed;
    }

    /// <summary>How many of the things he carries now are things this task needs.</summary>
    private int InHands()
    {
        int inHands = 0;
        foreach (ItemNeed need in needs)
        {
            inHands += carrier.CountOf(need.kind);
        }
        return inHands;
    }

    /// <summary>How many things of a kind he finished before he brought them home. 0 when that doesn't count.</summary>
    private int EatenOnTheWay(ItemKind kind)
    {
        int eaten = 0;
        foreach (Pickup thing in things)
        {
            eaten += eatenCounts && thing.Kind == kind && thing.IsEaten && !stash.Has(thing) ? 1 : 0;
        }
        return eaten;
    }

    /// <summary>How many of the needed things are home. More than needed of one kind doesn't make up for another kind.</summary>
    private int Brought()
    {
        int brought = 0;
        foreach (ItemNeed need in needs)
        {
            brought += Mathf.Min(stash.Count(need.kind) + EatenOnTheWay(need.kind), need.count);
        }
        return brought;
    }
}

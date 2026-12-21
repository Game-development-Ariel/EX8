using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the hero carried when he was seen. Hiding it at home after that doesn't save it: when he is caught for it,
/// the guards take exactly these things. What was already hidden before stays his.
/// </summary>
public class SeizedThings : MonoBehaviour
{
    [SerializeField] private Carrier carrier;
    [SerializeField] private Stash stash;

    private readonly List<Pickup> marked = new List<Pickup>();

    /// <summary>He was seen now, with what he carries now.</summary>
    public void Mark()
    {
        foreach (Pickup thing in carrier.Things)
        {
            if (!marked.Contains(thing))
            {
                marked.Add(thing);
            }
        }
    }

    /// <summary>He was caught: what was marked and is already hidden goes back to where he found it.</summary>
    public void Take()
    {
        stash.Lose(marked);
        marked.Clear();
    }
}

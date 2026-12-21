using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// What the hero has hidden at home: under his mattress, or in the box in his cell. Here the things are safe:
/// a catch can't take them any more. The tasks count what is here. Under the mattress they are hidden the moment he stands
/// on it with things in his hands. The box waits until he puts them in.
/// </summary>
[RequireComponent(typeof(HeroPlace))]
public class Stash : MonoBehaviour
{
    [SerializeField] private Carrier carrier;

    [Tooltip("True for the mattress: what he carries is hidden the moment he is there. False for the box, which he fills himself")]
    [SerializeField] private bool fillsByItself = true;

    private readonly List<Pickup> hidden = new List<Pickup>();
    private HeroPlace place;

    /// <summary>The things that are hidden here. What he finished eating is not here any more.</summary>
    public IReadOnlyList<Pickup> Things => hidden;

    /// <summary>True when there is something to eat or drink here.</summary>
    public bool HasFood => hidden.Exists(thing => thing.HasFood);

    /// <summary>Raised when something was hidden here, or is not here any more.</summary>
    public event Action Changed;

    /// <summary>Raised with every thing that the guards found here and took.</summary>
    public event Action<Pickup> Taken;

    private void Awake()
    {
        place = GetComponent<HeroPlace>();
    }

    public bool Has(Pickup thing)
    {
        return hidden.Contains(thing);
    }

    public int Count(ItemKind kind)
    {
        int count = 0;
        foreach (Pickup pickup in hidden)
        {
            count += pickup.Kind == kind ? 1 : 0;
        }
        return count;
    }

    private void Update()
    {
        if (fillsByItself && carrier.Count > 0 && place.HeroIsThere)
        {
            PutIn(carrier.GiveEverything());
        }
    }

    /// <summary>Hides these things here. From now on a catch can't take them.</summary>
    public void PutIn(IEnumerable<Pickup> things)
    {
        hidden.AddRange(things);
        Changed?.Invoke();
    }

    /// <summary>He made something new out of these things, so nobody can take them any more.</summary>
    public void UseUp(IReadOnlyCollection<Pickup> things)
    {
        hidden.RemoveAll(things.Contains);
        Changed?.Invoke();
    }

    /// <summary>He finished it, and nothing is left of it.</summary>
    public void Remove(Pickup thing)
    {
        if (hidden.Remove(thing))
        {
            Changed?.Invoke();
        }
    }

    /// <summary>
    /// The guards searched the cell and found these things. Each one that is still here, and that he did not eat,
    /// goes back to its place in the tunnel.
    /// </summary>
    public void Lose(IEnumerable<Pickup> things)
    {
        foreach (Pickup thing in things)
        {
            if (!thing.IsEaten && hidden.Remove(thing))
            {
                thing.PutBack();
                Taken?.Invoke(thing);
            }
        }
        Changed?.Invoke();
    }
}

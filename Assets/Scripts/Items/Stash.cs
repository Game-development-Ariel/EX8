using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the hero has hidden under his mattress. Whenever he stands on the mattress with things in his hands,
/// they move here and are safe: a catch can't take them any more. The tasks count what is here.
/// </summary>
[RequireComponent(typeof(Mattress))]
public class Stash : MonoBehaviour
{
    [SerializeField] private Carrier carrier;

    private readonly List<Pickup> hidden = new List<Pickup>();
    private Mattress mattress;

    /// <summary>The things that are hidden here. He can eat from the food without losing it for the task.</summary>
    public IReadOnlyList<Pickup> Things => hidden;

    /// <summary>Raised when something new is hidden.</summary>
    public event Action Changed;

    private void Awake()
    {
        mattress = GetComponent<Mattress>();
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
        if (carrier.Count > 0 && mattress.HeroIsOnIt)
        {
            hidden.AddRange(carrier.GiveEverything());
            Changed?.Invoke();
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// What the hero carries in his hands right now. He takes things in the tunnel and hides them under his mattress.
/// Being caught on the way costs everything he carries: each thing goes back to where he found it.
/// </summary>
public class Carrier : MonoBehaviour
{
    [SerializeField] private GameEvent playerCaught;

    [Tooltip("Raised every time he takes a thing. The sound listens to it")]
    [SerializeField] private GameEvent itemTaken;

    private readonly List<Pickup> carried = new List<Pickup>();

    /// <summary>How many things he carries right now.</summary>
    public int Count => carried.Count;

    /// <summary>The things he carries right now, in the order he took them.</summary>
    public IReadOnlyList<Pickup> Things => carried;

    /// <summary>How many things of one kind he carries right now.</summary>
    public int CountOf(ItemKind kind)
    {
        int count = 0;
        foreach (Pickup pickup in carried)
        {
            count += pickup.Kind == kind ? 1 : 0;
        }
        return count;
    }

    /// <summary>True while this thing is on him.</summary>
    public bool Has(Pickup pickup)
    {
        return carried.Contains(pickup);
    }

    /// <summary>Raised when what he carries changes, so the HUD can follow.</summary>
    public event Action Changed;

    /// <summary>Raised with every thing that a guard took from him.</summary>
    public event Action<Pickup> Taken;

    private void OnEnable()
    {
        playerCaught.Subscribe(LoseEverything);
    }

    private void OnDisable()
    {
        playerCaught.Unsubscribe(LoseEverything);
    }

    public void Take(Pickup pickup)
    {
        carried.Add(pickup);
        itemTaken.Raise();
        Changed?.Invoke();
    }

    /// <summary>Hands over everything he carries (to the stash under the mattress) and leaves his hands empty.</summary>
    public List<Pickup> GiveEverything()
    {
        var given = new List<Pickup>(carried);
        carried.Clear();
        Changed?.Invoke();
        return given;
    }

    /// <summary>Hands over only the things of one kind, and keeps the rest in his hands.</summary>
    public List<Pickup> Give(ItemKind kind)
    {
        List<Pickup> given = carried.FindAll(pickup => pickup.Kind == kind);
        carried.RemoveAll(pickup => pickup.Kind == kind);
        Changed?.Invoke();
        return given;
    }

    /// <summary>He finished it on the way, and nothing is left of it.</summary>
    public void Remove(Pickup pickup)
    {
        if (carried.Remove(pickup))
        {
            Changed?.Invoke();
        }
    }

    private void LoseEverything()
    {
        foreach (Pickup pickup in carried)
        {
            // Food that he finished in this moment is gone, and nobody can put it back.
            if (!pickup.IsEaten)
            {
                pickup.PutBack();
                Taken?.Invoke(pickup);
            }
        }
        carried.Clear();
        Changed?.Invoke();
    }
}

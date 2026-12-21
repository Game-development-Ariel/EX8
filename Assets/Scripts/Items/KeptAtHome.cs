using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The parts of the lamp don't go in the box. The moment he is in his cell with them they are hidden, and a catch later doesn't take them,
/// unless he was seen with them before that.
/// </summary>
public class KeptAtHome : MonoBehaviour
{
    [SerializeField] private Carrier carrier;
    [SerializeField] private Stash stash;
    [SerializeField] private HomeCell cell;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("The kinds of things that are hidden this way")]
    [SerializeField] private ItemKind[] kinds = { ItemKind.Cable, ItemKind.Bulb };

    [SerializeField] private string thoughtWhenHidden = "I am in the cell. What I brought is under the mattress.";
    [SerializeField] private float thoughtSeconds = 6f;

    private void Update()
    {
        if (!cell.HeroIsInside)
        {
            return;
        }
        var brought = new List<Pickup>();
        foreach (ItemKind kind in kinds)
        {
            if (carrier.CountOf(kind) > 0)
            {
                brought.AddRange(carrier.Give(kind));
            }
        }
        if (brought.Count > 0)
        {
            stash.PutIn(brought);
            thoughts.Show(thoughtWhenHidden, thoughtSeconds);
        }
    }
}

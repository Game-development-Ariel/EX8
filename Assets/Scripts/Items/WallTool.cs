using UnityEngine;

/// <summary>
/// The folding spade and the stones of the wall: without it the stones are locked, and their words say what is missing.
/// He doesn't put it in the box. The moment he is in his cell with it, it is his, and a catch later doesn't take it.
/// </summary>
public class WallTool : MonoBehaviour
{
    [SerializeField] private Interactable stones;
    [SerializeField] private Carrier carrier;
    [SerializeField] private Stash stash;
    [SerializeField] private HomeCell cell;

    [Tooltip("The thing that moves the stones")]
    [SerializeField] private ItemKind tool = ItemKind.Spade;

    private void Update()
    {
        if (cell.HeroIsInside && carrier.CountOf(tool) > 0)
        {
            stash.PutIn(carrier.Give(tool));
        }
        bool hasTool = stash.Count(tool) + carrier.CountOf(tool) > 0;
        if (hasTool && stones.IsLocked)
        {
            stones.Unlock();
        }
        else if (!hasTool && !stones.IsLocked)
        {
            stones.Lock();
        }
    }
}

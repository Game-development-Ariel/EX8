using UnityEngine;

/// <summary>
/// The folding spade, with which he opens the wall. He doesn't put it in the box: the moment he is in his cell with it,
/// it is hidden under the mattress, and a catch later doesn't take it.
/// </summary>
public class WallTool : MonoBehaviour
{
    [SerializeField] private Carrier carrier;
    [SerializeField] private Stash stash;
    [SerializeField] private HomeCell cell;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("The thing that moves the stones")]
    [SerializeField] private ItemKind tool = ItemKind.Spade;

    [Tooltip("His thought when he is home with it")]
    [SerializeField] private string thoughtAtHome = "I reached the cell. What I brought is hidden under the mattress.";

    [Tooltip("Seconds the thought stays on the screen")]
    [SerializeField] private float thoughtSeconds = 5f;

    private void Update()
    {
        if (cell.HeroIsInside && carrier.CountOf(tool) > 0)
        {
            stash.PutIn(carrier.Give(tool));
            thoughts.Show(thoughtAtHome, thoughtSeconds);
        }
    }
}

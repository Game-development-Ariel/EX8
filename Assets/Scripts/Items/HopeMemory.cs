using UnityEngine;

/// <summary>
/// A memory of the family, waiting in a side corner of the tunnel. The hero finds it once, and his hope goes up.
/// It gives whoever leaves the short way a reason to do it.
/// </summary>
[RequireComponent(typeof(Interactable))]
public class HopeMemory : MonoBehaviour
{
    [SerializeField] private Hope hope;
    [SerializeField] private ThoughtLine thoughts;

    [Tooltip("What is hidden after he found it: the page and its glow")]
    [SerializeField] private GameObject shape;

    [Tooltip("The hope a memory gives. 15 in the design")]
    [SerializeField] private int hopeGain = 15;

    [Tooltip("The memory, in his words")]
    [TextArea]
    [SerializeField] private string memory = "";

    [Tooltip("The short reason shown next to the hope bar")]
    [SerializeField] private string reason = "a memory of home";

    [Tooltip("Seconds the memory stays on the screen")]
    [SerializeField] private float memorySeconds = 9f;

    [Tooltip("Raised when it is found. The sound listens to it")]
    [SerializeField] private GameEvent memoryFound;

    private Interactable thing;

    private void Awake()
    {
        thing = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        thing.Used += Find;
    }

    private void OnDisable()
    {
        thing.Used -= Find;
    }

    private void Find()
    {
        shape.SetActive(false);
        thoughts.Show(memory, memorySeconds);
        hope.Add(hopeGain, reason);
        memoryFound.Raise();
    }
}

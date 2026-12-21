using System;
using UnityEngine;

/// <summary>
/// The way out through the wall of the cell. It starts as loose stones. With a tool he moves them (hold the action key),
/// and then the shaft is open. A blanket hides the hole, or the first loose stones, and he hangs it and lifts it himself,
/// from the cell or from inside the shaft. When a guard finds the hole he closes it with stones, and it can be opened again.
/// It only knows the state of the wall. What the guards think about it is in WallWatch.
/// </summary>
public class HiddenWay : MonoBehaviour
{
    private enum State
    {
        Stones,
        Open,
        Sealed,
    }

    [Tooltip("Moving the stones: the action key is held on it")]
    [SerializeField] private Interactable stonesToMove;

    [Tooltip("The blanket: its own key is held on it")]
    [SerializeField] private Interactable blanketToMove;

    [Header("What is seen")]
    [Tooltip("The stones that close the way, with the box that stops the hero")]
    [SerializeField] private GameObject stones;

    [Tooltip("The hole between the stones, seen from the first moment he works on them")]
    [SerializeField] private GameObject firstGap;

    [Tooltip("The blanket when it hides the way, with the box that stops the hero and the guards' eyes")]
    [SerializeField] private GameObject blanket;

    [Tooltip("The blanket when it is pushed aside")]
    [SerializeField] private GameObject blanketAside;

    [Header("How long")]
    [Tooltip("Seconds to hang the blanket")]
    [SerializeField] private float secondsToCover = 1.5f;

    [Tooltip("Seconds to push it aside")]
    [SerializeField] private float secondsToUncover = 0.6f;

    [Tooltip("Seconds to move the stones a guard put back")]
    [SerializeField] private float secondsToReopen = 8f;

    [Header("The words next to the keys")]
    [SerializeField] private string promptToCover = "hide it with the blanket";
    [SerializeField] private string promptToUncover = "push the blanket aside";
    [SerializeField] private string promptToReopen = "clear the stones again";

    [Header("The start of the day")]
    [Tooltip("True on the days after he opened it: the way is open, and the blanket hides it")]
    [SerializeField] private bool startsOpen;

    private State state = State.Stones;

    /// <summary>Raised when the hero opened the way, the first time and after a guard closed it.</summary>
    public event Action Opened;

    public bool IsCovered { get; private set; }

    /// <summary>True when he can crawl in right now.</summary>
    public bool IsOpen => state == State.Open && !IsCovered;

    /// <summary>True while he moves stones. It is heard, and whoever sees it understands.</summary>
    public bool IsBeingWorked => stonesToMove.IsBeingHeld;

    /// <summary>True when a guard who looks at the wall sees that somebody touched it.</summary>
    public bool LeavesSign => !IsCovered && (state == State.Open || HasLooseStones);

    /// <summary>The place a guard has to see to notice the hole: just in front of the wall.</summary>
    public Vector3 SignPlace => blanketToMove.transform.position;

    private bool HasLooseStones => state == State.Stones && stonesToMove.Progress > 0f;

    /// <summary>True when a place is behind the wall, on the shaft's side.</summary>
    public bool IsPastTheWay(Vector3 place)
    {
        // This object faces the cell, so what is behind it is the shaft and the part that fell in.
        return Vector3.Dot(place - transform.position, transform.forward) < 0f;
    }

    private void Awake()
    {
        if (startsOpen)
        {
            state = State.Open;
            IsCovered = true;
            stonesToMove.enabled = false;
        }
    }

    private void OnEnable()
    {
        stonesToMove.Used += Open;
        blanketToMove.Used += MoveBlanket;
    }

    private void OnDisable()
    {
        stonesToMove.Used -= Open;
        blanketToMove.Used -= MoveBlanket;
    }

    private void Start()
    {
        Show();
    }

    private void Update()
    {
        if (IsCovered && IsBeingWorked)
        {
            // He can't move stones through the blanket, so starting again pushes it aside.
            IsCovered = false;
        }
        Show();
    }

    /// <summary>A guard found the hole: he closes it. What was only loosened is put back.</summary>
    public void CloseByGuard()
    {
        if (state == State.Open)
        {
            state = State.Sealed;
            stonesToMove.HoldSeconds = secondsToReopen;
            stonesToMove.Prompt = promptToReopen;
            stonesToMove.enabled = true;
        }
        stonesToMove.Forget();
        IsCovered = false;
        Show();
    }

    /// <summary>A guard lifts the blanket to look behind it.</summary>
    public void LiftBlanket()
    {
        IsCovered = false;
        Show();
    }

    private void Open()
    {
        state = State.Open;
        IsCovered = false;
        Show();
        Opened?.Invoke();
    }

    private void MoveBlanket()
    {
        IsCovered = !IsCovered;
        Show();
    }

    private void Show()
    {
        stones.SetActive(state != State.Open);
        firstGap.SetActive(HasLooseStones);
        blanket.SetActive(IsCovered);
        blanketAside.SetActive(!IsCovered);
        blanketToMove.enabled = state == State.Open || HasLooseStones;
        blanketToMove.Prompt = IsCovered ? promptToUncover : promptToCover;
        blanketToMove.HoldSeconds = IsCovered ? secondsToUncover : secondsToCover;
    }
}

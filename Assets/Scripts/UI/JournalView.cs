using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The hero's journal: an old padded book with all the tasks of the day. It opens and closes with one key, and the game waits while he reads.
/// The task he can do now has an explanation, the ones for later are only written, and a line goes over the ones he did.
/// </summary>
public class JournalView : MonoBehaviour
{
    [SerializeField] private LevelTasks tasks;
    [SerializeField] private LevelRound round;

    [Tooltip("The journal opens only while he is awake and free to move")]
    [SerializeField] private FirstPersonMovement hero;

    [SerializeField] private VerseSight verses;
    [SerializeField] private PauseMenu pause;

    [Tooltip("The book itself. It is hidden while the game runs")]
    [SerializeField] private GameObject book;

    [Tooltip("The lines of the two pages, in their order")]
    [SerializeField] private JournalEntry[] entries = new JournalEntry[0];

    [Header("Words")]
    [Tooltip("Written between how far he got and how to go on")]
    [SerializeField] private string gapAfterProgress = ".  ";
    [SerializeField] private string optionalNote = "  (if I can)";
    [SerializeField] private string wayBack = "Back to the mattress";

    [Tooltip("Opens and closes the journal. J by default")]
    [SerializeField] private InputAction journalAction = new InputAction(type: InputActionType.Button);

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (journalAction.bindings.Count == 0)
        {
            journalAction.AddBinding(DefaultKeys.Journal);
            journalAction.AddBinding(DefaultKeys.PadJournal);
        }
        book.SetActive(false);
    }

    private void OnEnable()
    {
        journalAction.Enable();
    }

    private void OnDisable()
    {
        journalAction.Disable();
        GameTime.Go(this);
    }

    private void Update()
    {
        if (!journalAction.WasPressedThisFrame() || pause.IsOpen)
        {
            return;
        }
        if (IsOpen)
        {
            Close();
        }
        else if (hero.enabled && !verses.IsShowing)
        {
            Open();
        }
    }

    private void Open()
    {
        IsOpen = true;
        book.SetActive(true);
        Fill();
        GameTime.Stop(this);
    }

    private void Close()
    {
        IsOpen = false;
        book.SetActive(false);
        GameTime.Go(this);
    }

    private void Fill()
    {
        int line = 0;
        LevelTask next = tasks.NextTask;
        foreach (LevelTask task in tasks.Tasks)
        {
            bool isNow = !task.IsDone && (task == next || task.IsOptional);
            entries[line++].Show(!task.IsDone && task.IsOptional ? task.Title + optionalNote : task.Title, isNow ? HowTo(task) : "", task.IsDone, isNow);
        }
        if (round.OnlyTheWayBackIsLeft)
        {
            entries[line++].Show(wayBack, "", false, true);
        }
        for (; line < entries.Length; line++)
        {
            entries[line].Hide();
        }
    }

    /// <summary>How far he got, and how to go on.</summary>
    private string HowTo(LevelTask task)
    {
        return task.Progress != "" && task.Hint != "" ? task.Progress + gapAfterProgress + task.Hint : task.Progress + task.Hint;
    }
}

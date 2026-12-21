using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The hero's journal: an old padded book with all the tasks of the day. It opens and closes with one key, and the game waits while he reads.
/// Every task he can do now has an explanation, the ones for later are only written, and a line goes over the ones he did.
/// The same key, Escape or a click closes it. Escape comes from PauseMenu, which would open its window with it.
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

    [SerializeField] private JournalPages pages;

    [Header("Words")]
    [SerializeField] private string optionalNote = "  (if I can)";
    [SerializeField] private string wayBack = "Back to the mattress";

    [Tooltip("Opens and closes the journal. J by default")]
    [SerializeField] private InputAction journalAction = new InputAction(type: InputActionType.Button);

    public bool IsOpen { get; private set; }

    /// <summary>Raised when he opens it.</summary>
    public event Action Opened;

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
        if (pause.IsOpen)
        {
            return;
        }
        bool isKeyPressed = journalAction.WasPressedThisFrame();
        if (IsOpen)
        {
            if (isKeyPressed || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
            {
                Close();
            }
        }
        else if (isKeyPressed && hero.enabled && !verses.IsShowing)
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
        Opened?.Invoke();
    }

    public void Close()
    {
        IsOpen = false;
        book.SetActive(false);
        GameTime.Go(this);
    }

    private void Fill()
    {
        int line = 0;
        foreach (LevelTask task in tasks.Tasks)
        {
            string words = task.Title + task.Note + (task.IsDone ? "" : Counted(task));
            entries[line++].Show(!task.IsDone && task.IsOptional ? words + optionalNote : words, task.IsOpen ? task.Hint : "", task.IsDone, task.IsOpen, task.IsOptional);
        }
        if (round.OnlyTheWayBackIsLeft)
        {
            entries[line++].Show(wayBack, "", false, true, false);
        }
        for (; line < entries.Length; line++)
        {
            entries[line].Hide();
        }
        pages.Lay(entries);
    }

    /// <summary>How much of the task is done, like " (1 of 3)".</summary>
    private static string Counted(LevelTask task)
    {
        return task.Progress != "" ? $" ({task.Progress})" : "";
    }
}

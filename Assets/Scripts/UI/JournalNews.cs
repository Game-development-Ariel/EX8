using UnityEngine;

/// <summary>Says for a few seconds that something in the journal is different now: a task was done or undone, or he carries something else.</summary>
public class JournalNews : MonoBehaviour
{
    [SerializeField] private LevelTasks tasks;
    [SerializeField] private Carrier carrier;
    [SerializeField] private JournalView journal;
    [SerializeField] private ThoughtLine line;

    [SerializeField] private string words = "The journal was updated \u00b7 J";

    [Tooltip("Seconds the line stays on the screen")]
    [SerializeField] private float seconds = 4f;

    private void OnEnable()
    {
        tasks.Changed += Tell;
        carrier.Changed += Tell;
        journal.Opened += line.Clear;
    }

    private void OnDisable()
    {
        tasks.Changed -= Tell;
        carrier.Changed -= Tell;
        journal.Opened -= line.Clear;
    }

    private void Tell()
    {
        line.Show(words, seconds);
    }
}
